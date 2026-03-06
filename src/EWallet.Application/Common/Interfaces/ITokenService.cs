using EWallet.Domain.Entities;

namespace EWallet.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(AppUser user, IList<string> roles);
    string GenerateRefreshToken();
}
