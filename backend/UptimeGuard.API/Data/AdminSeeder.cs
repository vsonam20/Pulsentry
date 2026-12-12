using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UptimeGuard.API.Configuration;
using UptimeGuard.API.Models;

namespace UptimeGuard.API.Data;

/// <summary>
/// Provisions the initial administrator account from configuration when no administrator exists.
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedInitialAdminAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<UptimeGuardDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Admin>>();
        var seedOptions = scope.ServiceProvider.GetRequiredService<IOptions<AdminSeedSettings>>().Value;
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("AdminSeeder");

        if (await dbContext.Admins.AnyAsync(cancellationToken))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(seedOptions.Username) ||
            string.IsNullOrWhiteSpace(seedOptions.Email) ||
            string.IsNullOrWhiteSpace(seedOptions.Password))
        {
            logger.LogWarning(
                "No administrator accounts exist and AdminSeed configuration is incomplete. " +
                "Configure AdminSeed__Username, AdminSeed__Email, and AdminSeed__Password to provision an admin.");
            return;
        }

        var now = DateTime.UtcNow;
        var admin = new Admin
        {
            Username = seedOptions.Username.Trim(),
            Email = seedOptions.Email.Trim().ToLowerInvariant(),
            CreatedAt = now,
            UpdatedAt = now
        };

        admin.PasswordHash = passwordHasher.HashPassword(admin, seedOptions.Password);

        dbContext.Admins.Add(admin);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Initial administrator account '{Username}' provisioned from configuration.", admin.Username);
    }
}
