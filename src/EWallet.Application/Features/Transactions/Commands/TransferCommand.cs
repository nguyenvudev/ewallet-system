using EWallet.Application.Common.Interfaces;
using EWallet.Domain.Entities;
using EWallet.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EWallet.Application.Features.Transactions.Commands;

public record TransferCommand(
    string ReceiverAccountNumber,
    decimal Amount,
    string? Description,
    string IdempotencyKey   // Client tạo UUID, gửi kèm mỗi request
) : IRequest<TransferResult>;

public record TransferResult(bool Success, string? ReferenceCode, string Message);

public class TransferValidator : AbstractValidator<TransferCommand>
{
    public TransferValidator()
    {
        RuleFor(x => x.ReceiverAccountNumber).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0).LessThanOrEqualTo(50_000_000)
            .WithMessage("Max transfer per transaction is 50,000,000 VND.");
        RuleFor(x => x.IdempotencyKey).NotEmpty();
    }
}

public class TransferCommandHandler : IRequestHandler<TransferCommand, TransferResult>
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IIdempotencyService _idempotency;
    private readonly IAuditService _audit;

    public TransferCommandHandler(
        IAppDbContext context,
        ICurrentUserService currentUser,
        IIdempotencyService idempotency,
        IAuditService audit)
    {
        _context = context;
        _currentUser = currentUser;
        _idempotency = idempotency;
        _audit = audit;
    }

    public async Task<TransferResult> Handle(TransferCommand request, CancellationToken ct)
    {
        // ✅ STEP 1: Kiểm tra Idempotency — chống double click
        var (alreadyProcessed, cachedResult) = await _idempotency.CheckAsync(request.IdempotencyKey);
        if (alreadyProcessed && cachedResult != null)
            return JsonSerializer.Deserialize<TransferResult>(cachedResult)!;

        // ✅ STEP 2: Lấy ví người gửi
        var senderWallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.UserId == _currentUser.UserId && w.IsActive, ct);
        if (senderWallet == null)
            return new TransferResult(false, null, "Sender wallet not found.");

        // ✅ STEP 3: Lấy ví người nhận
        var receiverWallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.AccountNumber == request.ReceiverAccountNumber && w.IsActive, ct);
        if (receiverWallet == null)
            return new TransferResult(false, null, "Receiver account not found.");

        if (senderWallet.Id == receiverWallet.Id)
            return new TransferResult(false, null, "Cannot transfer to yourself.");

        // ✅ STEP 4: Tạo transaction record
        var transaction = new Transaction
        {
            ReferenceCode = GenerateReferenceCode(),
            IdempotencyKey = request.IdempotencyKey,
            SenderWalletId = senderWallet.Id,
            ReceiverWalletId = receiverWallet.Id,
            Amount = request.Amount,
            Description = request.Description,
            Type = TransactionType.Transfer,
            Status = TransactionStatus.Pending
        };

        _context.Transactions.Add(transaction);

        // ✅ STEP 5: ACID Transaction — trừ/cộng tiền an toàn
        using var dbTransaction = await (_context as Microsoft.EntityFrameworkCore.DbContext)!
            .Database.BeginTransactionAsync(ct);
        try
        {
            var oldSenderBalance = senderWallet.Balance;
            var oldReceiverBalance = receiverWallet.Balance;

            senderWallet.Debit(request.Amount);   // Ném exception nếu không đủ tiền
            receiverWallet.Credit(request.Amount);
            transaction.Status = TransactionStatus.Success;

            await _context.SaveChangesAsync(ct);
            await dbTransaction.CommitAsync(ct);

            // ✅ STEP 6: Ghi Audit Log
            await _audit.LogAsync("TRANSFER", "Transaction", transaction.Id.ToString(),
                oldValues: new { SenderBalance = oldSenderBalance, ReceiverBalance = oldReceiverBalance },
                newValues: new { SenderBalance = senderWallet.Balance, ReceiverBalance = receiverWallet.Balance });

            var result = new TransferResult(true, transaction.ReferenceCode, "Transfer successful.");

            // ✅ STEP 7: Cache kết quả vào Idempotency store
            await _idempotency.SaveResultAsync(request.IdempotencyKey,
                JsonSerializer.Serialize(result), TimeSpan.FromHours(24));

            return result;
        }
        catch (InvalidOperationException ex)
        {
            await dbTransaction.RollbackAsync(ct);
            transaction.Status = TransactionStatus.Failed;
            transaction.FailureReason = ex.Message;
            await _context.SaveChangesAsync(ct);
            return new TransferResult(false, null, ex.Message);
        }
        catch
        {
            await dbTransaction.RollbackAsync(ct);
            return new TransferResult(false, null, "Transfer failed. Please try again.");
        }
    }

    private static string GenerateReferenceCode()
        => $"TXN-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(100000, 999999)}";
}
