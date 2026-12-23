using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Domain.Entities;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.UnitTests.Domain;

public sealed class UserTests
{
    [Fact]
    public void Constructor_NormalizesEmailAndSupportsLocalDomain()
    {
        var user = new User("  Admin@NovaStore.Local  ", "hashed", "  System ", " Admin ", UserRole.Admin);

        Assert.Equal("admin@novastore.local", user.Email);
        Assert.Equal("System", user.FirstName);
        Assert.Equal("Admin", user.LastName);
        Assert.Equal(UserRole.Admin, user.Role);
        Assert.True(user.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user name@example.com")]
    [InlineData("a@b@c.com")]
    public void SetEmail_InvalidFormat_ThrowsArgumentException(string email)
    {
        Assert.Throws<ArgumentException>(() =>
            new User(email, "hashed", "First", "Last"));
    }

    [Fact]
    public void Deactivate_SetsInactiveAndRevokesAllActiveRefreshTokens()
    {
        var now = DateTime.UtcNow;
        var user = new User("user@example.com", "hashed", "First", "Last");
        var t1 = user.AddRefreshToken("HASH-1", now.AddDays(7), now);
        var t2 = user.AddRefreshToken("HASH-2", now.AddDays(7), now);

        user.Deactivate(now.AddMinutes(5));

        Assert.False(user.IsActive);
        Assert.True(t1.IsRevoked);
        Assert.True(t2.IsRevoked);
        Assert.False(t1.IsActive(now.AddMinutes(6)));
    }

    [Fact]
    public void RevokeRefreshToken_UnknownHash_ThrowsDomainException()
    {
        var user = new User("user@example.com", "hashed", "First", "Last");

        Assert.Throws<DomainException>(() =>
            user.RevokeRefreshToken("UNKNOWN", DateTime.UtcNow));
    }

    [Fact]
    public void RefreshToken_RotationAndExpiry_TrackStateCorrectly()
    {
        var now = DateTime.UtcNow;
        var user = new User("user@example.com", "hashed", "First", "Last");
        var token = user.AddRefreshToken("HASH-1", now.AddHours(1), now);

        Assert.True(token.IsActive(now.AddMinutes(30)));
        Assert.False(token.IsActive(now.AddHours(1)));

        user.RevokeRefreshToken("HASH-1", now.AddMinutes(10), replacedByTokenHash: "HASH-2");

        Assert.True(token.IsRevoked);
        Assert.Equal("HASH-2", token.ReplacedByTokenHash);
        Assert.False(token.IsActive(now.AddMinutes(11)));
    }
}
