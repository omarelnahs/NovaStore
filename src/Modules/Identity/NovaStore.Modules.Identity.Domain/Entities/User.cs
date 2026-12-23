using NovaStore.BuildingBlocks.Exceptions;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.Domain.Entities;

public class User
{
    private readonly List<RefreshToken> _refreshTokens = new();

    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public UserRole Role { get; private set; } = UserRole.Customer;

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens;

    private User()
    {
    }

    public User(
        string email,
        string passwordHash,
        string firstName,
        string lastName,
        UserRole role = UserRole.Customer)
    {
        var now = DateTime.UtcNow;

        Id = Guid.NewGuid();
        SetEmail(email);
        SetPasswordHash(passwordHash);
        SetName(firstName, lastName);
        ChangeRole(role);
        IsActive = true;
        CreatedAtUtc = now;
        UpdatedAtUtc = now;
    }

    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (normalizedEmail.Length > 256)
            throw new ArgumentException("Email cannot exceed 256 characters.", nameof(email));

        var atIndex = normalizedEmail.IndexOf('@');

        if (atIndex <= 0 ||
            atIndex >= normalizedEmail.Length - 1 ||
            normalizedEmail.IndexOf('@', atIndex + 1) >= 0 ||
            normalizedEmail.Contains(' '))
        {
            throw new ArgumentException("Email format is invalid.", nameof(email));
        }

        Email = normalizedEmail;
        UpdateTimestamp();
    }

    public void SetName(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));

        var normalizedFirst = firstName.Trim();
        var normalizedLast = lastName.Trim();

        if (normalizedFirst.Length > 100)
            throw new ArgumentException("First name cannot exceed 100 characters.", nameof(firstName));

        if (normalizedLast.Length > 100)
            throw new ArgumentException("Last name cannot exceed 100 characters.", nameof(lastName));

        FirstName = normalizedFirst;
        LastName = normalizedLast;
        UpdateTimestamp();
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));

        if (passwordHash.Length > 512)
            throw new ArgumentException("Password hash cannot exceed 512 characters.", nameof(passwordHash));

        PasswordHash = passwordHash;
        UpdateTimestamp();
    }

    public void ChangeRole(UserRole role)
    {
        if (!Enum.IsDefined(role))
            throw new ArgumentException("Invalid user role.", nameof(role));

        Role = role;
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public void Deactivate(DateTime utcNow)
    {
        IsActive = false;
        RevokeAllRefreshTokens(utcNow);
        UpdatedAtUtc = utcNow;
    }

    public RefreshToken AddRefreshToken(
        string tokenHash,
        DateTime expiresAtUtc,
        DateTime utcNow)
    {
        var token = new RefreshToken(Id, tokenHash, utcNow, expiresAtUtc);
        _refreshTokens.Add(token);
        UpdatedAtUtc = utcNow;
        return token;
    }

    public void RevokeRefreshToken(
        string tokenHash,
        DateTime utcNow,
        string? replacedByTokenHash = null)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("Token hash is required.", nameof(tokenHash));

        var normalizedHash = tokenHash.Trim();

        var token = _refreshTokens.FirstOrDefault(existing =>
            string.Equals(existing.TokenHash, normalizedHash, StringComparison.Ordinal));

        if (token is null)
            throw new DomainException("Refresh token was not found.");

        if (!token.IsRevoked)
        {
            token.Revoke(utcNow, replacedByTokenHash);
            UpdatedAtUtc = utcNow;
        }
    }

    public int RevokeAllRefreshTokens(DateTime utcNow)
    {
        var revokedCount = 0;

        foreach (var token in _refreshTokens)
        {
            if (!token.IsRevoked)
            {
                token.Revoke(utcNow);
                revokedCount++;
            }
        }

        if (revokedCount > 0)
        {
            UpdatedAtUtc = utcNow;
        }

        return revokedCount;
    }

    private void UpdateTimestamp()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
