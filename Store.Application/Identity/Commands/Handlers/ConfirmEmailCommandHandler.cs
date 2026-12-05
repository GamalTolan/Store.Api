using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;

namespace Store.Application.Identity.Commands.Handlers;

public sealed class ConfirmEmailCommandHandler(
    IIdentityService identityService,
    IEmailVerificationCodeStore codeStore)
    : ICommandHandler<ConfirmEmailCommand, Result>
{
    public async Task<Result> HandleAsync(
        ConfirmEmailCommand command,
        CancellationToken ct = default)
    {
        var email = command.Email.Trim();
        var userResult = await identityService.GetUserByEmailAsync(email);

        if (userResult.IsFailure)
            return Result.Failure(userResult.Error!);

        var isConfirmed = await identityService.IsEmailConfarmed(email, ct);

        if (isConfirmed)
            return Result.Failure(
                IdentityErrors.EmailAlreadyConfirmed);

        // Validate and consume OTP.
        var isValidCode = await codeStore.ValidateAndConsumeAsync(
            email,
            command.Code,
            ct);

        if (!isValidCode)
        {
            return Result.Failure(
                Error.Validation(
                    "Identity.InvalidVerificationCode",
                    "The verification code is invalid or expired."));
        }

        var confirmResult = await identityService.ConfirmEmailAsync(email, ct);

        if (confirmResult.IsFailure)
            return confirmResult;

        return Result.Success();
    }
}
