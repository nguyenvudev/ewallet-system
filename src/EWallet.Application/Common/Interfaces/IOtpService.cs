namespace EWallet.Application.Common.Interfaces;

public interface IOtpService
{
    Task<string> GenerateAsync(string userId, string action);
    Task<bool> ValidateAsync(string userId, string action, string otp);
}
