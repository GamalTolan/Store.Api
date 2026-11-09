using Microsoft.Extensions.Options;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Settings;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.Identity.Commands.Handlers;

public sealed class RegisterCommandHandler(
    IIdentityService identityService,
    IOtpGenerator otpGenerator,
    IEmailVerificationCodeStore codeStore,
    IEmailSender emailSender,
    IOptions<EmailVerificationSettings> emailSettings)
    : ICommandHandler<RegisterCommand, Result<EmailSentResponse>>
{
    private readonly EmailVerificationSettings _settings = emailSettings.Value;

    public async Task<Result<EmailSentResponse>> HandleAsyn(
        RegisterCommand command,
        CancellationToken ct = default)
    {

        var createResult = await identityService.CreateUserAsync(
            command.Email,
            command.Password,
            command.DisplayName,
            ct);

        if (createResult.IsFailure)
            return Result<EmailSentResponse>.Failure(createResult.Error!);

        //  Generate OTP.
        var otp = otpGenerator.GenerateOtp();

        // Save OTP in cache.
        await codeStore.SaveCodeAsync(
            command.Email,
            otp,
            ct);

        
        var emailBody = $"""
            Welcome to Store! Please verify your email address by using the following verification code:
            {otp}
            Your verification code will expire in {_settings.ExpirationMinutes} minutes.
            """;

        // Send verification email.
        var emailResult = await emailSender.SendAsync(
            command.Email,
            "Verify your email - Store",
            emailBody,
            ct);

        if (emailResult.IsFailure)
        {
            await codeStore.RemoveCodeAsync(command.Email, ct);

            return Result<EmailSentResponse>.Failure(emailResult.Error!);
        }

        return Result<EmailSentResponse>.Success(
            new EmailSentResponse(
                Email: command.Email,
                VerificationCodeResent: false,
                Message: "Registration successful. Please check your email for the verification code."));
    }
}