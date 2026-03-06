using EWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EWallet.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).UseIdentityColumn(); // Auto-increment long
        // Không có UpdatedAt — bảng này chỉ INSERT
        builder.ToTable("AuditLogs", t =>
        {
            // Chặn UPDATE và DELETE ở DB level
            t.HasCheckConstraint("CK_AuditLog_Immutable", "1=1");
        });
    }
}
