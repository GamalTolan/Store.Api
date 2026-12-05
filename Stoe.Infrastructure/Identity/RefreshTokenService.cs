using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Models;
using Store.Application.Commons.Settings;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace Store.Infrastructure.Identity;

public class RefreshTokenService(IOptions<JwtSettings> settings, StoreIdentityDbContext dbContext)
    : IRefreshTokenService
{
    private readonly JwtSettings _settings = settings.Value;
    public async Task<RefreshTokenIssueResult> IssueAsync(Guid userId, CancellationToken ct = default)
    {
        var (planToken, entity) = CreateTokenEntity(userId);
         dbContext.RefreshTokens.Add(entity);
        await dbContext.SaveChangesAsync(ct);
        return new RefreshTokenIssueResult(userId, planToken, entity.Expiration);
    }

    public async Task<Result> RevokeAsync(string refreshToken, CancellationToken ct = default)
    {
        var hashedToken = HashToken(refreshToken);
        var exist = await dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.HashedToken == hashedToken);
        if(exist is null)
            return Result.Failure(IdentityErrors.InvalidRefreshToken);
        if(exist.IsRevoked)
            return Result.Failure(IdentityErrors.InvalidRefreshToken);
        if (!exist.IsRevoked)
        {
            exist.Revoke();
            await dbContext.SaveChangesAsync(ct);
        }

        return Result.Success();
    }

    public async Task<Result<RefreshTokenIssueResult>> RotateAsync(string refreshToken, CancellationToken ct = default)
    {
        var tokenHash = HashToken(refreshToken);
        var existing = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(x => x.HashedToken == tokenHash, ct);

        if (existing is null)
            return Result<RefreshTokenIssueResult>.Failure(IdentityErrors.InvalidRefreshToken);

        // Reuse of a revoked token usually means theft — revoke the whole family.
        if (existing.IsRevoked)
        {
            await RevokeAllActiveForUserAsync(existing.UserId, ct);
            return Result<RefreshTokenIssueResult>.Failure(IdentityErrors.InvalidRefreshToken);
        }

        if (existing.IsExpired)
            return Result<RefreshTokenIssueResult>.Failure(IdentityErrors.RefreshTokenExpired);

        var (plainToken, replacement) = CreateTokenEntity(existing.UserId);
        existing.Revoke(replacement.HashedToken);
        dbContext.RefreshTokens.Add(replacement);
        await dbContext.SaveChangesAsync(ct);

        return Result<RefreshTokenIssueResult>.Success(
            new RefreshTokenIssueResult(existing.UserId, plainToken, replacement.Expiration));
    }
    #region Helpers
    private (string PlainToken, RefreshToken Entity) CreateTokenEntity(Guid userId)
    {
        var plainToken = GenerateSecureToken();
        var expiresAt = DateTime.UtcNow.AddDays(_settings.RefreshTokenExpirationDayes);
        var entity = RefreshToken.Create(
            Guid.NewGuid(),
            userId,
            HashToken(plainToken),
            expiresAt);

        return (plainToken, entity);
    }

    private static string GenerateSecureToken()
    {
        Span<byte> bytes = stackalloc byte[64];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
    private async Task RevokeAllActiveForUserAsync(Guid userId, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var active = await dbContext.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAtUtc == null && t.Expiration > now)
            .ToListAsync(ct);

        foreach (var token in active)
            token.Revoke();

        if (active.Count > 0)
            await dbContext.SaveChangesAsync(ct);
    }
    #endregion
}
