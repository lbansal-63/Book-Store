using System.Net;
using BookStore.UserService.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace BookStore.UserService.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public SmtpEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetToken)
    {
        var smtpSection = _configuration.GetSection("Smtp");
        var host = smtpSection["Host"] ?? throw new InvalidOperationException("Smtp:Host is not configured.");
        var port = int.TryParse(smtpSection["Port"], out var p) ? p : 587;
        var enableSsl = !bool.TryParse(smtpSection["EnableSsl"], out var ssl) || ssl;
        var username = smtpSection["Username"];
        var password = smtpSection["Password"];
        var fromEmail = smtpSection["FromEmail"];
        var fromName = smtpSection["FromName"] ?? "BookStore";

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fromEmail) ||
            username.Contains("SET_IN_USER_SECRETS", StringComparison.OrdinalIgnoreCase) ||
            password.Contains("SET_IN_USER_SECRETS", StringComparison.OrdinalIgnoreCase) ||
            username.Contains("your-email@gmail.com", StringComparison.OrdinalIgnoreCase) ||
            password.Contains("your-gmail-app-password", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Please set your real Gmail address and 16-character Google App Password in .NET User Secrets (Smtp:Username, Smtp:Password, Smtp:FromEmail).");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(fromName, fromEmail));
        message.To.Add(new MailboxAddress(fullName, toEmail));
        message.Subject = "BookStore - Password Reset Token";

        message.Body = new BodyBuilder
        {
            HtmlBody = $"""
                        <p>Hi {WebUtility.HtmlEncode(fullName)},</p>
                        <p>We received a request to reset your BookStore password.</p>
                        <p>Use the following reset token (valid for 30 minutes):</p>
                        <p style="font-size:18px;font-weight:bold;letter-spacing:1px;">{WebUtility.HtmlEncode(resetToken)}</p>
                        <p>If you did not request this, you can safely ignore this email.</p>
                        """
        }.ToMessageBody();

        var socketOptions = !enableSsl
            ? SecureSocketOptions.None
            : port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

        using var client = new SmtpClient();
        client.Timeout = 15000;
        await client.ConnectAsync(host, port, socketOptions);
        await client.AuthenticateAsync(username, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
