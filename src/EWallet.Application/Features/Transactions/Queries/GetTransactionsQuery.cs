using EWallet.Application.Common.Interfaces;
using EWallet.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EWallet.Application.Features.Transactions.Queries;

public record GetTransactionsQuery(
    DateTime? From, DateTime? To,
    TransactionType? Type, TransactionStatus? Status,
    int Page = 1, int PageSize = 20
) : IRequest<TransactionListResult>;

public record TransactionDto(
    Guid Id, string ReferenceCode, decimal Amount,
    string Type, string Status, string? Description,
    string? SenderAccount, string? ReceiverAccount, DateTime CreatedAt);

public record TransactionListResult(List<TransactionDto> Items, int TotalCount, decimal TotalAmount);

public class GetTransactionsQueryHandler : IRequestHandler<GetTransactionsQuery, TransactionListResult>
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetTransactionsQueryHandler(IAppDbContext context, ICurrentUserService currentUser)
    { _context = context; _currentUser = currentUser; }

    public async Task<TransactionListResult> Handle(GetTransactionsQuery request, CancellationToken ct)
    {
        var myWallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.UserId == _currentUser.UserId, ct);
        if (myWallet == null) return new TransactionListResult(new List<TransactionDto>(), 0, 0);

        var query = _context.Transactions
            .Include(t => t.SenderWallet)
            .Include(t => t.ReceiverWallet)
            .Where(t => t.SenderWalletId == myWallet.Id || t.ReceiverWalletId == myWallet.Id);

        if (request.From.HasValue) query = query.Where(t => t.CreatedAt >= request.From);
        if (request.To.HasValue) query = query.Where(t => t.CreatedAt <= request.To);
        if (request.Type.HasValue) query = query.Where(t => t.Type == request.Type);
        if (request.Status.HasValue) query = query.Where(t => t.Status == request.Status);

        var total = await query.CountAsync(ct);
        var totalAmount = await query.Where(t => t.Status == TransactionStatus.Success)
            .SumAsync(t => t.Amount, ct);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TransactionDto(
                t.Id, t.ReferenceCode, t.Amount,
                t.Type.ToString(), t.Status.ToString(),
                t.Description,
                t.SenderWallet != null ? t.SenderWallet.AccountNumber : null,
                t.ReceiverWallet != null ? t.ReceiverWallet.AccountNumber : null,
                t.CreatedAt))
            .ToListAsync(ct);

        return new TransactionListResult(items, total, totalAmount);
    }
}
