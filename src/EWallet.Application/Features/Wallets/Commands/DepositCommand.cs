using EWallet.Application.Common.Interfaces;
using EWallet.Domain.Entities;
using EWallet.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EWallet.Application.Features.Wallets.Commands;

public record DepositCommand(decimal Amount, string? Description) : IRequest<DepositResult>;
public record DepositResult(bool Success, decimal NewBalance, string Message);

public class DepositValidator : AbstractValidator<DepositCommand>
{
    public DepositValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).LessThanOrEqualTo(100_000_000);
    }
}

public class DepositCommandHandler : IRequestHandler<DepositCommand, DepositResult>
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;

    public DepositCommandHandler(IAppDbContext context, ICurrentUserService currentUser, IAuditService audit)
    { _context = context; _currentUser = currentUser; _audit = audit; }

    public async Task<DepositResult> Handle(DepositCommand request, CancellationToken ct)
    {
        var wallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.UserId == _currentUser.UserId, ct);
        if (wallet == null) return new DepositResult(false, 0, "Wallet not found.");

        var oldBalance = wallet.Balance;
        wallet.Credit(request.Amount);

        var transaction = new Transaction
        {
            ReferenceCode = $"DEP-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(100000, 999999)}",
            IdempotencyKey = Guid.NewGuid().ToString(),
            ReceiverWalletId = wallet.Id,
            Amount = request.Amount,
            Description = request.Description ?? "Deposit",
            Type = TransactionType.Deposit,
            Status = TransactionStatus.Success
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(ct);

        await _audit.LogAsync("DEPOSIT", "Wallet", wallet.Id.ToString(),
            oldValues: new { Balance = oldBalance },
            newValues: new { Balance = wallet.Balance });

        return new DepositResult(true, wallet.Balance, "Deposit successful.");
    }
}
