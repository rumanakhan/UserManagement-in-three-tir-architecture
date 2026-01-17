using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;
using UserManagement.Shared.Entities;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Service.Infrastructure;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _settings;

    public EmailService(IOptions<SmtpSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string userName)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("User Management System", _settings.FromEmail));
        message.To.Add(new MailboxAddress(userName, toEmail));
        message.Subject = "Welcome / Registration Successful";

        var bodyBuilder = new BodyBuilder
        {
            TextBody = $"Hello {userName},\n\nWelcome to our system! Your registration was successful.\n\nBest regards,\nThe Team"
        };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_settings.Host, _settings.Port, _settings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTlsWhenAvailable);
            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            // Log error but don't rethrow as per requirement: Registration should not fail if email sending fails
            Console.WriteLine($"Email sending failed: {ex.Message}");
        }
    }
}
