
using System.Net.Security;
using System.Net.Sockets;
using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;
using UptimeGuard.API.Models;

namespace UptimeGuard.API.Services;

/// <summary>
/// Checks HTTPS certificates independently of website availability.
/// </summary>
public class SslMonitoringWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SslMonitoringWorker> _logger;

    private static readonly TimeSpan CheckInterval =
        TimeSpan.FromHours(6);

    private static readonly TimeSpan ConnectionTimeout =
        TimeSpan.FromSeconds(10);

    public SslMonitoringWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<SslMonitoringWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("SSL monitoring worker started.");

        // Perform an initial check when the application starts.
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAllWebsitesAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SSL monitoring cycle failed.");
            }

            try
            {
                await Task.Delay(CheckInterval, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("SSL monitoring worker stopped.");
    }

    private async Task CheckAllWebsitesAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<UptimeGuardDbContext>();

        var websites = await db.Websites
            .Where(w => w.IsMonitoringEnabled)
            .ToListAsync(cancellationToken);

        foreach (var website in websites)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!Uri.TryCreate(
                    website.Url,
                    UriKind.Absolute,
                    out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps)
            {
                continue;
            }

            var result = await InspectCertificateAsync(
                uri,
                cancellationToken);

            var sslCheck = new SslCheck
            {
                WebsiteId = website.Id,
                CheckedAt = DateTime.UtcNow,
                CertificateExpiryDate = result.ExpiryDate,
                DaysRemaining = result.DaysRemaining,
                CertificateStatus = result.Status,
                ErrorMessage = result.ErrorMessage
            };

            db.SslChecks.Add(sslCheck);

            try
            {
                await db.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "SSL checked for {WebsiteName}: {Status}, DaysRemaining={DaysRemaining}",
                    website.Name,
                    result.Status,
                    result.DaysRemaining);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Could not save SSL result for {WebsiteName}.",
                    website.Name);

                db.Entry(sslCheck).State = EntityState.Detached;
            }
        }
    }

    private static async Task<SslInspectionResult> InspectCertificateAsync(
        Uri uri,
        CancellationToken cancellationToken)
    {
        using var timeoutCts =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken);

        timeoutCts.CancelAfter(ConnectionTimeout);

        try
        {
            using var client = new TcpClient();

            await client.ConnectAsync(
                uri.Host,
                uri.Port,
                timeoutCts.Token);

            using var sslStream = new SslStream(
                client.GetStream(),
                leaveInnerStreamOpen: false,
                (_, certificate, _, _) => certificate is not null);

            await sslStream.AuthenticateAsClientAsync(
                new SslClientAuthenticationOptions
                {
                    TargetHost = uri.Host
                },
                timeoutCts.Token);

            var certificate = sslStream.RemoteCertificate;

            if (certificate is null)
            {
                return new SslInspectionResult(
                    null, null, "Error",
                    "The server did not provide a certificate.");
            }

            using var certificate2 =
                new System.Security.Cryptography.X509Certificates.X509Certificate2(
                    certificate);

            var expiryDate = certificate2.NotAfter.ToUniversalTime();

            var daysRemaining = (int)Math.Floor(
                (expiryDate - DateTime.UtcNow).TotalDays);

            string status = daysRemaining < 0
                ? "Expired"
                : daysRemaining <= 30
                    ? "ExpiringSoon"
                    : "Valid";

            string? errorMessage = null;

            if (status == "Expired")
            {
                errorMessage = "The SSL certificate has expired.";
            }

            return new SslInspectionResult(
                expiryDate,
                daysRemaining,
                status,
                errorMessage);
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return new SslInspectionResult(
                null, null, "Error",
                "SSL connection timed out.");
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return new SslInspectionResult(
                null, null, "Error",
                "Unable to inspect the SSL certificate.");
        }
    }

    private sealed record SslInspectionResult(
        DateTime? ExpiryDate,
        int? DaysRemaining,
        string Status,
        string? ErrorMessage);
}
