using Microsoft.AspNetCore.Mvc;
using UptimeGuard.API.Data;
using UptimeGuard.API.DTOs;

namespace UptimeGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly UptimeGuardDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        UptimeGuardDbContext dbContext,
        IWebHostEnvironment environment,
        ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// Returns API liveness and SQL Server connectivity status.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthStatusDto>> GetHealth(CancellationToken cancellationToken)
    {
        var canConnect = false;
        try
        {
            canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Database health check failed.");
        }

        var dto = new HealthStatusDto(
            Service: "UptimeGuard.API",
            Status: canConnect ? "Healthy" : "Degraded",
            DatabaseStatus: canConnect ? "Connected" : "Disconnected",
            TimestampUtc: DateTime.UtcNow,
            Environment: _environment.EnvironmentName
        );

        return canConnect ? Ok(dto) : StatusCode(StatusCodes.Status503ServiceUnavailable, dto);
    }
}
