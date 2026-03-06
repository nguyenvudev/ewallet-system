namespace EWallet.Application.Common.Interfaces;

public interface IIdempotencyService
{
    /// <summary>Kiểm tra key đã xử lý chưa. Nếu rồi trả về kết quả cũ.</summary>
    Task<(bool AlreadyProcessed, string? CachedResult)> CheckAsync(string key);
    Task SaveResultAsync(string key, string result, TimeSpan? expiry = null);
}
