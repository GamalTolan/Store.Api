namespace Store.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public const int MaxTokenHashLength = 64;
    public Guid UserId { get; private set; }
    public string HashedToken { get; private set; } = null!;
    public DateTime Expiration { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public string? ReplacedByHashedToken { get; private set; }
    public bool IsExpired => DateTime.UtcNow >= Expiration;
    public bool IsRevoked => RevokedAtUtc is not null;
    public bool IsActive => !IsRevoked && !IsExpired;

    private RefreshToken()
    {

    }
    public static RefreshToken Create(Guid id, Guid userId, string hashedToken, DateTime expiration)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(hashedToken))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(hashedToken));
        if (expiration <= DateTime.UtcNow)
            throw new ArgumentException("Expiration must be a future date.", nameof(expiration));
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));
        return new RefreshToken
        {
            Id = id,
            UserId = userId,
            HashedToken = hashedToken,
            Expiration = expiration
        };
    }

    public void Revoke(string? replacedByHashedToken = null)
    {
        if (IsRevoked)
            return;
        RevokedAtUtc = DateTime.UtcNow;
        ReplacedByHashedToken = replacedByHashedToken;
        UpdatedAt = DateTime.UtcNow;
    }



}
