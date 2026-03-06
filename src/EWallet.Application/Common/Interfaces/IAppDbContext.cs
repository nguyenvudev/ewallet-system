using EWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EWallet.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Wallet> Wallets { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<AuditLog> AuditLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
