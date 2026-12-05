using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;

namespace Store.Application.Identity.Commands.Handlers
{
    public class LogoutCommandHandler(IRefreshTokenService refreshTokenService) : ICommandHandler<LogoutCommand, Result>
    {
        public async Task<Result> HandleAsync(LogoutCommand command, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(command.RefreshToken))
                return Result.Failure(IdentityErrors.InvalidRefreshToken);

            var result = await refreshTokenService.RevokeAsync(command.RefreshToken.Trim(), ct);
            return result;
        }
    }
}
