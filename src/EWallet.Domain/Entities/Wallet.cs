using EWallet.Domain.Common;

namespace EWallet.Domain.Entities;

public class Wallet : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty; // VD: EW-20240001
    public decimal Balance { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    // Navigation
    public AppUser User { get; set; } = null!;
    public ICollection<Transaction> SentTransactions { get; set; } = new List<Transaction>();
    public ICollection<Transaction> ReceivedTransactions { get; set; } = new List<Transaction>();

    // Business methods
    public void Debit(decimal amount)
    {
        if (amount <= 0) throw new InvalidOperationException("Amount must be positive.");
        if (Balance < amount) throw new InvalidOperationException("Insufficient balance.");
        Balance -= amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Credit(decimal amount)
    {
        if (amount <= 0) throw new InvalidOperationException("Amount must be positive.");
        Balance += amount;
        UpdatedAt = DateTime.UtcNow;
    }
}
