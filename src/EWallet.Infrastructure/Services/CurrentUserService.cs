using EWallet.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace EWallet.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    public string UserId => _httpContextAccessor.HttpContext?.User
        .FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public string Email => _httpContextAccessor.HttpContext?.User
        .FindFirstValue(ClaimTypes.Email) ?? string.Empty;

    public string IpAddress => _httpContextAccessor.HttpContext?.Connection
        .RemoteIpAddress?.ToString() ?? string.Empty;
}
