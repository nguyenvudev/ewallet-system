using EWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EWallet.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.Fee).HasPrecision(18, 2);
        builder.HasIndex(t => t.IdempotencyKey).IsUnique();
        builder.HasIndex(t => t.ReferenceCode).IsUnique();

        builder.HasOne(t => t.SenderWallet).WithMany(w => w.SentTransactions)
            .HasForeignKey(t => t.SenderWalletId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.ReceiverWallet).WithMany(w => w.ReceivedTransactions)
            .HasForeignKey(t => t.ReceiverWalletId).OnDelete(DeleteBehavior.Restrict);
    }
}
