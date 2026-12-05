using Store.Application.Commons.Interfaces;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Commands.Handlers
{
    public class LoginCommandHandler(
        IIdentityService identityService,
        ITokenGenerator tokenGenerator,
        IRefreshTokenService refreshTokenService
        ) : ICommandHandler<LoginCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> HandleAsync(LoginCommand command, CancellationToken ct = default)
        {
            var validateResult = await identityService.ValidateCredentialAsync(command.Email, command.Password, ct);
            if (validateResult.IsFailure)
            {
                return Result<AuthResponse>.Failure(
                    validateResult.Error.Code == IdentityErrors.EmailNotConfirmed.Code
                        ? IdentityErrors.EmailNotConfirmed
                        : IdentityErrors.InvalidCredentials);
            }
            var user = validateResult.Value;
            var rolesResult = await identityService.GetRoleAsync(user.UserId, ct);
            var accessToken = tokenGenerator.GenerateToken(user.UserId,user.Email,user.DisplayName,rolesResult);
            var refreshToken = await refreshTokenService.IssueAsync(user.UserId, ct);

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
}
