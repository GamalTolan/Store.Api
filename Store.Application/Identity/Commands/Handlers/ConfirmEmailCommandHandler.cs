using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Domain.Common;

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
        // Check whether the user exists.
        var userResult = await identityService.GetUserByEmailAsync(
            command.Email);

        if (userResult.IsFailure)
            return Result.Failure(userResult.Error!);

        //  Check whether the email is already confirmed.
        var isConfirmed = await identityService.IsEmailConfarmed(
            command.Email, ct);

        if (isConfirmed)
            return Result.Failure(
                IdentityErrors.EmailAlreadyConfirmed);

        // Validate and consume OTP.
        var isValidCode = await codeStore.ValidateAndConsumeAsync(
            command.Email,
            command.Code,
            ct);

        if (!isValidCode)
        {
            return Result.Failure(
                Error.Validation(
                    "Identity.InvalidVerificationCode",
                    "The verification code is invalid or expired."));
        }

        // Confirm email in Identity.
        var confirmResult = await identityService.ConfirmEmailAsync(
            command.Email,
            ct);

        if (confirmResult.IsFailure)
            return confirmResult;

        return Result.Success();
    }
}
