using Microsoft.Extensions.Options;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Settings;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;

namespace Store.Application.Identity.Commands.Handlers;

public sealed class RegisterCommandHandler(
    IIdentityService identityService,
    IOtpGenerator otpGenerator,
    IEmailVerificationCodeStore codeStore,
    IEmailSender emailSender,
    IOptions<EmailVerificationSettings> emailSettings)
    : ICommandHandler<RegisterCommand, Result<EmailSentResponse>>
{
    public const string RegisteredMessage =
       "Registration successful. A verification code was sent to your email. Confirm your email before logging in.";
    public const string UnconfirmedResendMessage =
        "This email is registered but not confirmed. A new verification code was sent to your email.";
    private readonly EmailVerificationSettings _settings = emailSettings.Value;

    public async Task<Result<EmailSentResponse>> HandleAsync(
        RegisterCommand command,
        CancellationToken ct = default)
    {
        var email = command.Email.Trim();
        var existing = await identityService.GetUserByEmailAsync(email, ct);
        if (existing.IsSuccess)
        {
            if (await identityService.IsEmailConfarmed(email, ct))
                return Result<EmailSentResponse>.Failure(IdentityErrors.EmailAlreadyExists);

            return await SendVerificationAsync(
                email,
                verificationCodeResent: true,
                UnconfirmedResendMessage,
                ct);
        }
        var createResult = await identityService.CreateUserAsync(
           email,
           command.Password,
           command.DisplayName,
           ct);

        if (createResult.IsFailure)
            return Result<EmailSentResponse>.Failure(createResult.Error);

        return await SendVerificationAsync(
            email,
            verificationCodeResent: false,
            RegisteredMessage,
            ct);


    }
    private async Task<Result<EmailSentResponse>> SendVerificationAsync(
        string email,
        bool verificationCodeResent,
        string message,
        CancellationToken ct)
    {
        var code = otpGenerator.GenerateOtp();

        await codeStore.SaveCodeAsync(email, code, ct);

        var sendResult = await emailSender.SendAsync(
            email,
            "Confirm your ECommerce account",
            $"Your verification code is: {code}\n\nThis code expires in {_settings.ExpirationMinutes} minutes.\n\nYou cannot sign in until you confirm this email.",
            ct);

        if (sendResult.IsFailure)
            return Result<EmailSentResponse>.Failure(sendResult.Error);

        return Result<EmailSentResponse>.Success(
            new EmailSentResponse(email, verificationCodeResent, message));
    }
}