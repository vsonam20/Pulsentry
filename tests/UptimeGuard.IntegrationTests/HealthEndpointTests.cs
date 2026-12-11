using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using UptimeGuard.API.DTOs;

namespace UptimeGuard.IntegrationTests;

public class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
        });
    }

    [Fact]
    public async Task GetHealth_ReturnsOkAndConnectedDatabaseStatus()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<HealthStatusDto>();
        Assert.NotNull(payload);
        Assert.Equal("UptimeGuard.API", payload!.Service);
        Assert.Equal("Healthy", payload.Status);
        Assert.Equal("Connected", payload.DatabaseStatus);
    }
}
