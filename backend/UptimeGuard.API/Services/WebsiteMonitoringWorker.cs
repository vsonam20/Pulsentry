
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;
using UptimeGuard.API.Models;

namespace UptimeGuard.API.Services;

/// <summary>
/// Automatically checks all enabled websites at their configured intervals.
/// Sends email notifications when downtime incidents start or recover.
/// </summary>
public class WebsiteMonitoringWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WebsiteMonitoringWorker> _logger;
    private readonly EmailNotificationService _emailService;

    public WebsiteMonitoringWorker(
        IServiceScopeFactory scopeFactory,
        IHttpClientFactory httpClientFactory,
        ILogger<WebsiteMonitoringWorker> logger,
        EmailNotificationService emailService)
    {
        _scopeFactory = scopeFactory;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _emailService = emailService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Website monitoring worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckDueWebsitesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred during the monitoring cycle.");
            }

            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
        }

        _logger.LogInformation("Website monitoring worker stopped.");
    }

    private async Task CheckDueWebsitesAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<UptimeGuardDbContext>();

        var httpClient = _httpClientFactory.CreateClient("Monitoring");

        var websites = await db.Websites
            .Where(w => w.IsMonitoringEnabled)
            .ToListAsync(cancellationToken);

        foreach (var website in websites)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var latestCheck = await db.WebsiteChecks
                .Where(c => c.WebsiteId == website.Id)
                .OrderByDescending(c => c.CheckedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var now = DateTime.UtcNow;

            var isDue = latestCheck == null ||
                now - latestCheck.CheckedAt >=
                TimeSpan.FromMinutes(website.MonitoringIntervalMinutes);

            if (!isDue)
                continue;

            await CheckWebsiteAsync(
                db,
                httpClient,
                website,
                cancellationToken);
        }
    }

    private async Task CheckWebsiteAsync(
        UptimeGuardDbContext db,
        HttpClient httpClient,
        Website website,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        int? statusCode = null;
        bool isAvailable = false;
        bool isSlow = false;
        string? errorMessage = null;

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                website.Url);

            using var response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            stopwatch.Stop();

            statusCode = (int)response.StatusCode;

            isAvailable = MatchesExpectedStatus(
                statusCode.Value,
                website.ExpectedStatusPolicy);

            isSlow = stopwatch.ElapsedMilliseconds >
                     website.SlowResponseThresholdMs;

            if (!isAvailable)
            {
                errorMessage =
                    $"HTTP status {statusCode} did not match the expected policy " +
                    $"({website.ExpectedStatusPolicy}).";
            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            errorMessage = ex is TaskCanceledException
                ? "The website request timed out."
                : "The website request failed.";
        }

        var check = new WebsiteCheck
        {
            WebsiteId = website.Id,
            CheckedAt = DateTime.UtcNow,
            HttpStatusCode = statusCode,
            ResponseTimeMs = (int)Math.Min(
                stopwatch.ElapsedMilliseconds,
                int.MaxValue),
            IsAvailable = isAvailable,
            IsSlow = isSlow,
            ErrorMessage = errorMessage
        };

        db.WebsiteChecks.Add(check);

        Incident? notificationIncident = null;
        string? notificationType = null;
        string? emailSubject = null;
        string? emailBody = null;

        // Find an existing open availability incident.
        var openIncident = await db.Incidents
            .Where(i => i.WebsiteId == website.Id
                && i.IncidentType == "Availability"
                && i.Status == "Open")
            .OrderByDescending(i => i.DetectedAt)
            .FirstOrDefaultAsync(cancellationToken);

        // Website is unavailable: create a new incident.
        if (!isAvailable && openIncident == null)
        {
            notificationIncident = new Incident
            {
                WebsiteId = website.Id,
                IncidentType = "Availability",
                DetectedAt = check.CheckedAt,
                Status = "Open",
                Description =
                    $"Website became unavailable. " +
                    $"{errorMessage ?? "The website did not meet its expected HTTP status policy."}"
            };

            db.Incidents.Add(notificationIncident);

            notificationType = "Downtime";

            emailSubject =
                $"[Pulsentry Alert] {website.Name} is DOWN";

            emailBody =
                "Pulsentry detected that your website is unavailable.\n\n" +
                $"Website: {website.Name}\n" +
                $"URL: {website.Url}\n" +
                $"Detected at (UTC): {check.CheckedAt:yyyy-MM-dd HH:mm:ss}\n" +
                $"HTTP Status: {statusCode?.ToString() ?? "Unavailable"}\n" +
                $"Reason: {errorMessage ?? "Website did not meet expected status policy."}\n";

            _logger.LogWarning(
                "Downtime incident created for {WebsiteName}.",
                website.Name);
        }

        // Website recovered: resolve the existing incident.
        else if (isAvailable && openIncident != null)
        {
            openIncident.Status = "Resolved";

            openIncident.RecoveredAt = check.CheckedAt;

            openIncident.DurationSeconds = Math.Max(
                0,
                (int)(check.CheckedAt - openIncident.DetectedAt)
                    .TotalSeconds);

            notificationIncident = openIncident;

            notificationType = "Recovery";

            emailSubject =
                $"[Pulsentry Recovery] {website.Name} is BACK ONLINE";

            emailBody =
                "Pulsentry detected that your website has recovered.\n\n" +
                $"Website: {website.Name}\n" +
                $"URL: {website.Url}\n" +
                $"Recovered at (UTC): {check.CheckedAt:yyyy-MM-dd HH:mm:ss}\n" +
                $"Downtime duration: {openIncident.DurationSeconds} seconds\n";

            _logger.LogInformation(
                "Downtime incident resolved for {WebsiteName}.",
                website.Name);
        }

        // Save the check and incident before sending the email.
        await db.SaveChangesAsync(cancellationToken);

        // Send an email only for a new downtime or recovery event.
        if (notificationIncident != null &&
            notificationType != null &&
            emailSubject != null &&
            emailBody != null)
        {
            var result = await _emailService.SendAsync(
                emailSubject,
                emailBody,
                cancellationToken);

            db.NotificationLogs.Add(new NotificationLog
            {
                WebsiteId = website.Id,
                IncidentId = notificationIncident.Id,
                NotificationType = notificationType,
                Recipient = _emailService.Recipient,
                SentAt = DateTime.UtcNow,
                DeliveryStatus = result.Success ? "Sent" : "Failed",
                ErrorMessage = result.ErrorMessage
            });

            await db.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation(
            "Checked {WebsiteName}: Status={StatusCode}, Available={IsAvailable}, ResponseTime={ResponseTime}ms",
            website.Name,
            statusCode,
            isAvailable,
            check.ResponseTimeMs);
    }

    private static bool MatchesExpectedStatus(
        int statusCode,
        string? policy)
    {
        if (string.IsNullOrWhiteSpace(policy))
            return statusCode >= 200 && statusCode < 300;

        policy = policy.Trim().ToLowerInvariant();

        // Examples: 2xx, 3xx, 4xx, 5xx.
        if (policy.Length == 3 &&
            policy[0] >= '1' && policy[0] <= '5' &&
            policy[1..] == "xx")
        {
            return statusCode / 100 == policy[0] - '0';
        }

        // Also support an exact status code, such as 200 or 204.
        return int.TryParse(policy, out var expectedCode) &&
               statusCode == expectedCode;
    }
}
