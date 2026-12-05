using Store.Application.Commons.Interfaces;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;

namespace Store.Application.Identity.Commands.Handlers
{
    public class UpdateProfileCommandHandler(ICurrentUserService currentUser, IIdentityService identityService) : ICommandHandler<UpdateProfileCommand, Result<UserProfileResponse>>
    {
        public async Task<Result<UserProfileResponse>> HandleAsync(UpdateProfileCommand command, CancellationToken ct = default)
        {

            if (currentUser.Id is null)
                return Result<UserProfileResponse>.Failure(IdentityErrors.InvalidCredentials);

            var updateResult = await identityService.UpdateProfileAsync(
                currentUser.Id.Value,
                command.DisplayName,
                ct);

            if (updateResult.IsFailure)
                return Result<UserProfileResponse>.Failure(updateResult.Error);

            var user = updateResult.Value;
            return Result<UserProfileResponse>.Success(
                new UserProfileResponse(user.UserId, user.Email, user.DisplayName));
        }
    }
}
