using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Settings;
using Store.Infrastructure.Caching;
using System.Security.Cryptography;
using System.Text;

namespace Store.Infrastructure.Identity.Email;

public sealed class HybridEmailVerificationCodeStore(
    HybridCache cache,
    IConnectionMultiplexer redis,
    IOptions<EmailVerificationSettings> settings)
    : IEmailVerificationCodeStore
{
    private const string KeyPrefix = "email-verification:";
    private const string LockPrefix = "email-verification-lock:";

    private readonly EmailVerificationSettings _settings = settings.Value;
    private readonly IDatabase _database = redis.GetDatabase();

    public async Task SaveCodeAsync(string email, string code, CancellationToken cancellationToken = default)
    {
        ValidateSettings();

        var key = BuildKey(email);

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Verification code cannot be empty.", nameof(code));

        var normalizedCode = code.Trim();

        if (normalizedCode.Length != _settings.CodeLength ||
            normalizedCode.Any(c => c is < '0' or > '9'))
        {
            throw new ArgumentException("Invalid verification code format.", nameof(code));
        }

        await using var distributedLock =
            await AcquireLockAsync(key, cancellationToken);

        // Expiration starts when the OTP is generated.
        var expiresAtUtc = DateTimeOffset.UtcNow
            .AddMinutes(_settings.ExpirationMinutes);

        var entry = new VerificationEntry(
            Code: normalizedCode,
            FailedAttempts: 0,
            ExpiresAtUtc: expiresAtUtc);

        await cache.SetAsync(
            key,
            entry,
            CreateCacheOptions(TimeSpan.FromMinutes(_settings.ExpirationMinutes)),
            cancellationToken: cancellationToken);
    }

    public async Task<bool> ValidateAndConsumeAsync(
        string email,
        string code,
        CancellationToken cancellationToken = default)
    {
        ValidateSettings();

        var key = BuildKey(email);

        await using var distributedLock =
            await AcquireLockAsync(key, cancellationToken);

        var entry = await cache.TryGetAsync<VerificationEntry>(key, cancellationToken);

        if (entry is null)
            return false;

        var now = DateTimeOffset.UtcNow;

        // Do not allow an expired code, even if it still exists in cache.
        if (entry.ExpiresAtUtc <= now)
        {
            await cache.RemoveAsync(key, cancellationToken);
            return false;
        }

        // Remove the code if the maximum number of attempts was reached.
        if (entry.FailedAttempts >= _settings.MaxFailedAttempts)
        {
            await cache.RemoveAsync(key, cancellationToken);
            return false;
        }

        if (IsValidCode(entry.Code, code))
        {
            // OTP is one-time use.
            await cache.RemoveAsync(key, cancellationToken);
            return true;
        }

        // Wrong code: increase failed attempts.
        var updatedEntry = entry with
        {
            FailedAttempts = entry.FailedAttempts + 1
        };

        if (updatedEntry.FailedAttempts >= _settings.MaxFailedAttempts)
        {
            await cache.RemoveAsync(key, cancellationToken);
            return false;
        }

        // Preserve the original expiration instead of resetting it.
        var remainingTime = updatedEntry.ExpiresAtUtc - DateTimeOffset.UtcNow;

        if (remainingTime <= TimeSpan.Zero)
        {
            await cache.RemoveAsync(key, cancellationToken);
            return false;
        }

        await cache.SetAsync(
            key,
            updatedEntry,
            CreateCacheOptions(remainingTime),
            cancellationToken: cancellationToken);

        return false;
    }

    public async Task RemoveCodeAsync(string email, CancellationToken cancellationToken = default)
    {
        var key = BuildKey(email);

        await using var distributedLock =
            await AcquireLockAsync(key, cancellationToken);

        await cache.RemoveAsync(key, cancellationToken);
    }

    #region Helper Methods
    private bool IsValidCode(string storedCode, string providedCode)
    {
        if (string.IsNullOrWhiteSpace(providedCode))
            return false;

        var normalizedCode = providedCode.Trim();

        if (normalizedCode.Length != _settings.CodeLength)
            return false;

        if (normalizedCode.Any(c => c is < '0' or > '9'))
            return false;

        var storedBytes = Encoding.UTF8.GetBytes(storedCode);
        var providedBytes = Encoding.UTF8.GetBytes(normalizedCode);

        return CryptographicOperations.FixedTimeEquals(
            storedBytes,
            providedBytes);
    }

    private static string BuildKey(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        return $"{KeyPrefix}{email.Trim().ToUpperInvariant()}";
    }

    private static HybridCacheEntryOptions CreateCacheOptions(
        TimeSpan expiration)
    {
        return new HybridCacheEntryOptions
        {
            Expiration = expiration,

            // Avoid keeping OTP entries in the local in-memory cache.
            LocalCacheExpiration = TimeSpan.Zero
        };
    }

    private void ValidateSettings()
    {
        if (_settings.CodeLength <= 0)
            throw new InvalidOperationException(
                "EmailVerification:CodeLength must be greater than zero.");

        if (_settings.ExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "EmailVerification:ExpirationMinutes must be greater than zero.");

        if (_settings.MaxFailedAttempts <= 0)
            throw new InvalidOperationException(
                "EmailVerification:MaxFailedAttempts must be greater than zero.");
    }

    private async Task<RedisLock> AcquireLockAsync(
        string key,
        CancellationToken cancellationToken)
    {
        var lockKey = $"{LockPrefix}{key}";
        var token = Guid.NewGuid().ToString("N");

        var acquisitionTimeout = TimeSpan.FromSeconds(10);
        var lockExpiration = TimeSpan.FromSeconds(60);

        var startedAt = DateTimeOffset.UtcNow;

        while (DateTimeOffset.UtcNow - startedAt < acquisitionTimeout)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var acquired = await _database.StringSetAsync(
                lockKey,
                token,
                lockExpiration,
                when: When.NotExists);

            if (acquired)
                return new RedisLock(_database, lockKey, token);

            await Task.Delay(
                TimeSpan.FromMilliseconds(50),
                cancellationToken);
        }

        throw new TimeoutException(
            "Could not acquire the email verification distributed lock.");
    }

    private sealed record VerificationEntry(
        string Code,
        int FailedAttempts,
        DateTimeOffset ExpiresAtUtc);

    private sealed class RedisLock(
        IDatabase database,
        string key,
        string token) : IAsyncDisposable
    {
        // Release the lock only if it is still owned by this request.
        private const string ReleaseScript = """
            if redis.call('GET', KEYS[1]) == ARGV[1] then
                return redis.call('DEL', KEYS[1])
            end

            return 0
            """;

        public async ValueTask DisposeAsync()
        {
            await database.ScriptEvaluateAsync(
                ReleaseScript,
                new RedisKey[] { key },
                new RedisValue[] { token });
        }
    }
    #endregion
}
