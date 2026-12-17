
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using UptimeGuard.API.Configuration;

namespace UptimeGuard.API.Services;

public class EmailNotificationService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailNotificationService> _logger;
    public string Recipient => _settings.ToEmail;

    public EmailNotificationService(
        IOptions<EmailSettings> options,
        ILogger<EmailNotificationService> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<(bool Success, string? ErrorMessage)> SendAsync(
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_settings.Username) ||
            string.IsNullOrWhiteSpace(_settings.Password) ||
            string.IsNullOrWhiteSpace(_settings.FromEmail) ||
            string.IsNullOrWhiteSpace(_settings.ToEmail))
        {
            return (false, "Email configuration is incomplete.");
        }

        try
        {
            using var message = new MailMessage(
                _settings.FromEmail,
                _settings.ToEmail,
                subject,
                body);

            using var client = new SmtpClient(
                _settings.SmtpHost,
                _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl,
                Credentials = new NetworkCredential(
                    _settings.Username,
                    _settings.Password)
            };

            await client.SendMailAsync(message, cancellationToken);

            _logger.LogInformation(
                "Email notification sent successfully to {Recipient}.",
                _settings.ToEmail);

            return (true, null);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send email notification to {Recipient}.",
                _settings.ToEmail);

            return (false, "Email delivery failed. Check the SMTP configuration and server logs.");
        }
    }
}
