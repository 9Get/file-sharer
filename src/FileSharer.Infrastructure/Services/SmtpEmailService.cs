using FileSharer.Application.Common.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;

namespace FileSharer.Infrastructure.Services;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public SmtpEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        var email = new MimeMessage();

        email.From.Add(
            new MailboxAddress(
                _configuration["Email:SenderName"],
                _configuration["Email:SenderEmail"]!
        ));

        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = subject;

        email.Body = new TextPart(TextFormat.Html) { Text = htmlBody };

        using var smtp = new SmtpClient();
        try
        {
            var host = _configuration["Email:Host"];
            var port = int.Parse(_configuration["Email:Port"]!);
            var useSsl = bool.Parse(_configuration["Email:UseSSL"]!);

            var secureOptions = useSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;

            await smtp.ConnectAsync(host!, port, secureOptions, cancellationToken);

            var username = _configuration["Email:Username"];
            var password = _configuration["Email:Password"];
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                await smtp.AuthenticateAsync(username, password, cancellationToken);
            }

            await smtp.SendAsync(email, cancellationToken);
        }
        finally
        {
            await smtp.DisconnectAsync(true, cancellationToken);
        }
    }
}