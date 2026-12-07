
using System.Net;
using System.Net.Mail;
using Campusly.Services.Interfaces;

namespace Campusly.Services.Implementations;

public class EmailService(IConfiguration configuration) : IEmailService
{
    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlMessage)
    {
        var host = configuration["EmailSettings:Host"];
        var username = configuration["EmailSettings:Username"];
        var password = configuration["EmailSettings:Password"];
        var fromEmail = configuration["EmailSettings:FromEmail"];
        var fromName = configuration["EmailSettings:FromName"];

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new InvalidOperationException(
                "Email settings are missing. Check User Secrets.");
        }

        var port = configuration.GetValue<int>(
            "EmailSettings:Port", 587);

        using var message = new MailMessage
        {
            From = new MailAddress(
                fromEmail,
                fromName ?? "Campusly"),

            Subject = subject,
            Body = htmlMessage,
            IsBodyHtml = true
        };

        message.To.Add(toEmail);

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        await client.SendMailAsync(message);
    }
}
