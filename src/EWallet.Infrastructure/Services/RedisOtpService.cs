using EWallet.Application.Common.Interfaces;
using StackExchange.Redis;

namespace EWallet.Infrastructure.Services;

public class RedisOtpService : IOtpService
{
    private readonly IDatabase _db;
    private const string Prefix = "otp:";

    public RedisOtpService(IConnectionMultiplexer redis) => _db = redis.GetDatabase();

    public async Task<string> GenerateAsync(string userId, string action)
    {
        var otp = new Random().Next(100000, 999999).ToString();
        await _db.StringSetAsync($"{Prefix}{userId}:{action}", otp, TimeSpan.FromMinutes(5));
        // TODO: gửi OTP qua email/SMS
        return otp;
    }

    public async Task<bool> ValidateAsync(string userId, string action, string otp)
    {
        var key = $"{Prefix}{userId}:{action}";
        var stored = await _db.StringGetAsync(key);
        if (!stored.HasValue || stored.ToString() != otp) return false;
        await _db.KeyDeleteAsync(key); // OTP dùng 1 lần
        return true;
    }
}
