using System.Security.Claims;
using NovaStore.Modules.Identity.Domain.Entities;
using NovaStore.Modules.Identity.Domain.Enums;
using NovaStore.Modules.Identity.Infrastructure.Security;

namespace NovaStore.Modules.Identity.UnitTests.Infrastructure;

public sealed class SecurityTests
{
    private static JwtOptions CreateJwtOptions() => new()
    {
        Issuer = "NovaStore.Tests",
        Audience = "NovaStore.Tests.Client",
        SigningKey = "super-secret-unit-test-signing-key-with-plenty-of-length-123456!",
        AccessTokenMinutes = 30,
        RefreshTokenDays = 7
    };

    [Fact]
    public void Pbkdf2PasswordHasher_HashVerifyAndUniqueSalts()
    {
        var hasher = new Pbkdf2PasswordHasher();

        var hash1 = hasher.HashPassword("Passw0rd123");
        var hash2 = hasher.HashPassword("Passw0rd123");

        Assert.NotEqual(hash1, hash2);
        Assert.True(hasher.VerifyPassword("Passw0rd123", hash1));
        Assert.True(hasher.VerifyPassword("Passw0rd123", hash2));
        Assert.False(hasher.VerifyPassword("WrongPassword1", hash1));
        Assert.False(hasher.VerifyPassword("Passw0rd123", "malformed-hash"));
    }

    [Fact]
    public async Task JwtTokenService_GeneratesAndValidatesClaimsAndRejectsTamperedToken()
    {
        var service = new JwtTokenService(CreateJwtOptions());
        var user = new User("admin@novastore.local", "hashed", "Sys", "Admin", UserRole.Admin);

        var (accessToken, expiresAtUtc) = service.GenerateAccessToken(user);

        Assert.False(string.IsNullOrWhiteSpace(accessToken));
        Assert.True(expiresAtUtc > DateTime.UtcNow);

        var principal = await service.ValidateAccessTokenAsync(accessToken);

        Assert.NotNull(principal);
        Assert.Equal(user.Id.ToString(), principal!.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        Assert.Equal(user.Email, principal.FindFirst(ClaimTypes.Email)?.Value);
        Assert.Equal("Admin", principal.FindFirst(ClaimTypes.Role)?.Value);

        var tampered = accessToken[..^2] + (accessToken.EndsWith("AA", StringComparison.Ordinal) ? "BB" : "AA");
        Assert.Null(await service.ValidateAccessTokenAsync(tampered));
    }

    [Fact]
    public void JwtTokenService_RefreshTokenHashIsDeterministic()
    {
        var service = new JwtTokenService(CreateJwtOptions());

        var (raw, hash, expiresAt) = service.GenerateRefreshToken();

        Assert.False(string.IsNullOrWhiteSpace(raw));
        Assert.Equal(hash, service.HashRefreshToken(raw));
        Assert.True(expiresAt > DateTime.UtcNow.AddDays(6));
    }
}
