using EWallet.Application.Common.Interfaces;
using StackExchange.Redis;

namespace EWallet.Infrastructure.Services;

public class RedisIdempotencyService : IIdempotencyService
{
    private readonly IDatabase _db;
    private const string Prefix = "idempotency:";

    public RedisIdempotencyService(IConnectionMultiplexer redis) => _db = redis.GetDatabase();

    public async Task<(bool AlreadyProcessed, string? CachedResult)> CheckAsync(string key)
    {
        var value = await _db.StringGetAsync($"{Prefix}{key}");
        return value.HasValue ? (true, value.ToString()) : (false, null);
    }

    public async Task SaveResultAsync(string key, string result, TimeSpan? expiry = null)
        => await _db.StringSetAsync($"{Prefix}{key}", result, expiry ?? TimeSpan.FromHours(24));
}
