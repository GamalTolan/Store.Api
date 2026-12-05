using Store.Application.Commons.Interfaces;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Commands.Handlers;

public class RefreshTokenCommandHandler(
    IIdentityService identityService,
    ITokenGenerator tokenGenerator,
    IRefreshTokenService refreshTokenService
    ) : ICommandHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> HandleAsync(RefreshTokenCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
            return Result<AuthResponse>.Failure(IdentityErrors.InvalidRefreshToken);

        var refreshTokenResult = await refreshTokenService.RotateAsync(command.RefreshToken, ct);
        if (refreshTokenResult.IsFailure)
            return Result<AuthResponse>.Failure(refreshTokenResult.Error);
        var refreshToken = refreshTokenResult.Value;
        var userId = refreshToken.UserId;  

        var userResult = await identityService.GetUserByIdAsync(userId, ct);
        if (userResult.IsFailure)
            return Result<AuthResponse>.Failure(userResult.Error);
        var user = userResult.Value;

        var roles = await identityService.GetRoleAsync(user.UserId, ct);

        var accessToken = tokenGenerator.GenerateToken(
            user.UserId,
            user.Email,
            user.DisplayName,
            roles);

        return Result<AuthResponse>.Success(new AuthResponse(
            user.UserId,
            user.Email,
            user.DisplayName,
            accessToken.AccessToken,
            accessToken.ExpireAt,
            refreshToken.Token,
            refreshToken.ExpiresAt));

    }
}