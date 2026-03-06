using EWallet.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EWallet.Application.Features.Wallets.Queries;

public record GetWalletQuery : IRequest<WalletDto?>;
public record WalletDto(Guid Id, string AccountNumber, decimal Balance, bool IsActive, string OwnerName);

public class GetWalletQueryHandler : IRequestHandler<GetWalletQuery, WalletDto?>
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetWalletQueryHandler(IAppDbContext context, ICurrentUserService currentUser)
    { _context = context; _currentUser = currentUser; }

    public async Task<WalletDto?> Handle(GetWalletQuery request, CancellationToken ct)
        => await _context.Wallets
            .Include(w => w.User)
            .Where(w => w.UserId == _currentUser.UserId)
            .Select(w => new WalletDto(w.Id, w.AccountNumber, w.Balance, w.IsActive, w.User.FullName))
            .FirstOrDefaultAsync(ct);
}
