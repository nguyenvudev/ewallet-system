using EWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EWallet.Infrastructure.Persistence.Configurations;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Balance).HasPrecision(18, 2);
        builder.Property(w => w.AccountNumber).IsRequired().HasMaxLength(20);
        builder.HasIndex(w => w.AccountNumber).IsUnique();
        builder.HasOne(w => w.User).WithOne(u => u.Wallet)
            .HasForeignKey<Wallet>(w => w.UserId);
    }
}
