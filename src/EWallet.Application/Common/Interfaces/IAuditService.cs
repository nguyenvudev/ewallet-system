namespace EWallet.Application.Common.Interfaces;

public interface IAuditService
{
    Task LogAsync(string action, string entityType, string entityId,
        object? oldValues = null, object? newValues = null);
}
