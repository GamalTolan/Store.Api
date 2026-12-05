using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Settings;
using Store.Infrastructure.Caching;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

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

    public async Task SaveCodeAsync(string email, string code, CancellationToken ct = default)
    {
        ValidateSettings();
        var key = BuildKey(email);
        var normalizedCode = code?.Trim() ?? string.Empty;

        if (!HasValidFormat(normalizedCode))
            throw new ArgumentException("Invalid verification code format.", nameof(code));

        await using var distributedLock = await AcquireLockAsync(key, ct);

        var ttl = TimeSpan.FromMinutes(_settings.ExpirationMinutes);
        var entry = new VerificationEntry(normalizedCode, 0, DateTimeOffset.UtcNow.Add(ttl));

        await SetEntryAsync(key, entry, ttl);
    }

    public async Task<bool> ValidateAndConsumeAsync(string email, string code, CancellationToken ct = default)
    {
        ValidateSettings();
        var key = BuildKey(email);

        await using var distributedLock = await AcquireLockAsync(key, ct);

        var entry = await GetEntryAsync(key);
        if (entry is null)
            return false;

        var remaining = entry.ExpiresAtUtc - DateTimeOffset.UtcNow;

        if (remaining <= TimeSpan.Zero || entry.FailedAttempts >= _settings.MaxFailedAttempts)
        {
            await _database.KeyDeleteAsync(key);
            return false;
        }

        if (IsValidCode(entry.Code, code))
        {
            await _database.KeyDeleteAsync(key); // one-time use
            return true;
        }

        var updated = entry with { FailedAttempts = entry.FailedAttempts + 1 };

        if (updated.FailedAttempts >= _settings.MaxFailedAttempts)
            await _database.KeyDeleteAsync(key);
        else
            await SetEntryAsync(key, updated, remaining);

        return false;
    }

    public async Task RemoveCodeAsync(string email, CancellationToken ct = default)
    {
        var key = BuildKey(email);

        await using var distributedLock = await AcquireLockAsync(key, ct);
        await _database.KeyDeleteAsync(key);
    }

    #region Helper Methods
    private async Task SetEntryAsync(string key, VerificationEntry entry, TimeSpan ttl)
    {
        var saved = await _database.StringSetAsync(key, JsonSerializer.Serialize(entry), ttl);

        if (!saved)
            throw new InvalidOperationException("Could not save the verification code.");
    }

    private async Task<VerificationEntry?> GetEntryAsync(string key)
    {
        var value = await _database.StringGetAsync(key);

        return value.IsNullOrEmpty
            ? null
            : JsonSerializer.Deserialize<VerificationEntry>(value.ToString());
    }

    private bool HasValidFormat(string code) =>
        code.Length == _settings.CodeLength && code.All(c => c is >= '0' and <= '9');

    private bool IsValidCode(string storedCode, string providedCode)
    {
        var normalized = providedCode?.Trim() ?? string.Empty;

        return HasValidFormat(normalized) &&
               CryptographicOperations.FixedTimeEquals(
                   Encoding.UTF8.GetBytes(storedCode),
                   Encoding.UTF8.GetBytes(normalized));
    }

    private static string BuildKey(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        return $"{KeyPrefix}{email.Trim().ToUpperInvariant()}";
    }

    private void ValidateSettings()
    {
        if (_settings.CodeLength <= 0 ||
            _settings.ExpirationMinutes <= 0 ||
            _settings.MaxFailedAttempts <= 0)
        {
            throw new InvalidOperationException("EmailVerification settings must be greater than zero.");
        }
    }

    private async Task<RedisLock> AcquireLockAsync(string key, CancellationToken ct)
    {
        var lockKey = $"{LockPrefix}{key}";
        var token = Guid.NewGuid().ToString("N");
        var startedAt = DateTimeOffset.UtcNow;

        while (DateTimeOffset.UtcNow - startedAt < TimeSpan.FromSeconds(10))
        {
            ct.ThrowIfCancellationRequested();

            if (await _database.StringSetAsync(lockKey, token, TimeSpan.FromSeconds(60), when: When.NotExists))
                return new RedisLock(_database, lockKey, token);

            await Task.Delay(50, ct);
        }

        throw new TimeoutException("Could not acquire the email verification distributed lock.");
    }

    private sealed record VerificationEntry(string Code, int FailedAttempts, DateTimeOffset ExpiresAtUtc);

    private sealed class RedisLock(IDatabase database, string key, string token) : IAsyncDisposable
    {
        private const string ReleaseScript = """
            if redis.call('GET', KEYS[1]) == ARGV[1] then
                return redis.call('DEL', KEYS[1])
            end
            return 0
            """;

        public async ValueTask DisposeAsync() =>
            await database.ScriptEvaluateAsync(
                ReleaseScript,
                new RedisKey[] { key },
                new RedisValue[] { token });
    }
    #endregion

}
