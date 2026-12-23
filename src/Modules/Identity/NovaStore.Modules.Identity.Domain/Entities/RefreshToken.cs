namespace NovaStore.Modules.Identity.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public string? ReplacedByTokenHash { get; private set; }

    public bool IsRevoked => RevokedAtUtc.HasValue;

    private RefreshToken()
    {
    }

    internal RefreshToken(
        Guid userId,
        string tokenHash,
        DateTime createdAtUtc,
        DateTime expiresAtUtc)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("Token hash is required.", nameof(tokenHash));

        var normalizedHash = tokenHash.Trim();

        if (normalizedHash.Length > 128)
            throw new ArgumentException("Token hash cannot exceed 128 characters.", nameof(tokenHash));

        if (expiresAtUtc <= createdAtUtc)
            throw new ArgumentException("Expiration time must be in the future.", nameof(expiresAtUtc));

        Id = Guid.NewGuid();
        UserId = userId;
        TokenHash = normalizedHash;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    public bool IsExpired(DateTime utcNow) => ExpiresAtUtc <= utcNow;

    public bool IsActive(DateTime utcNow) => !IsRevoked && !IsExpired(utcNow);

    internal void Revoke(DateTime utcNow, string? replacedByTokenHash = null)
    {
        if (IsRevoked)
            return;

        var normalizedReplacement = string.IsNullOrWhiteSpace(replacedByTokenHash)
            ? null
            : replacedByTokenHash.Trim();

        if (normalizedReplacement?.Length > 128)
            throw new ArgumentException(
                "Replacement token hash cannot exceed 128 characters.",
                nameof(replacedByTokenHash));

        RevokedAtUtc = utcNow;
        ReplacedByTokenHash = normalizedReplacement;
    }
}
