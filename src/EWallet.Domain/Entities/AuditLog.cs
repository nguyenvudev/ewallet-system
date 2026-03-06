namespace EWallet.Domain.Entities;

/// <summary>
/// Bảng audit log - chỉ INSERT, không UPDATE/DELETE
/// Dùng làm bằng chứng giao dịch khi có tranh chấp
/// </summary>
public class AuditLog
{
    public long Id { get; set; } // long để không bao giờ hết
    public string Action { get; set; } = string.Empty;       // TRANSFER, DEPOSIT...
    public string EntityType { get; set; } = string.Empty;   // Transaction, Wallet
    public string EntityId { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string? OldValues { get; set; }  // JSON snapshot trước
    public string? NewValues { get; set; }  // JSON snapshot sau
    public string? IpAddress { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
