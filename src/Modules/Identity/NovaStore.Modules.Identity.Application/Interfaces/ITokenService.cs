using System.Security.Claims;
using NovaStore.Modules.Identity.Domain.Entities;

namespace NovaStore.Modules.Identity.Application.Interfaces;

public interface ITokenService
{
    (string AccessToken, DateTime ExpiresAtUtc) GenerateAccessToken(User user);

    (string RawToken, string TokenHash, DateTime ExpiresAtUtc) GenerateRefreshToken();

    string HashRefreshToken(string rawToken);

    Task<ClaimsPrincipal?> ValidateAccessTokenAsync(
        string accessToken,
        CancellationToken cancellationToken = default);
}
