using MimeKit;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Settings;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
namespace Store.Infrastructure.Identity.Email;

public sealed class SmtpEmailSender(IOptions<EmailSettings> options) : IEmailSender
{
    private readonly EmailSettings _settings = options.Value;

    public async Task<Result> SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        try 
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _settings.FromName,
                    _settings.FromEmail));

            message.To.Add(MailboxAddress.Parse(to));

            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.StartTls,
                ct);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await client.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password,
                    ct);
            }

            await client.SendAsync(message, ct);

            await client.DisconnectAsync(
                true,
                ct);

            return Result.Success();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex) when (
            ex is SmtpCommandException ||
            ex is MailKit.Security.AuthenticationException ||
            ex is System.Net.Sockets.SocketException ||
            ex is FormatException)
        {
            return Result.Failure(
                Error.Failure(
                    "Email.SendingFailed",
                    "Failed to send the email. Please try again later."));
        }
    }
}

