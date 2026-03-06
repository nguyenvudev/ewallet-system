using EWallet.Domain.Common;
using EWallet.Domain.Enums;

namespace EWallet.Domain.Entities;

public class Transaction : BaseEntity
{
    public string ReferenceCode { get; set; } = string.Empty; // TXN-YYYYMMDD-XXXXXX
    public string IdempotencyKey { get; set; } = string.Empty; // Chống duplicate

    public Guid? SenderWalletId { get; set; }
    public Wallet? SenderWallet { get; set; }

    public Guid? ReceiverWalletId { get; set; }
    public Wallet? ReceiverWallet { get; set; }

    public decimal Amount { get; set; }
    public decimal Fee { get; set; } = 0;
    public string? Description { get; set; }

    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public string? FailureReason { get; set; }
}
