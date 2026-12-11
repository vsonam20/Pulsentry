using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Data;
using UptimeGuard.API.Models;

namespace UptimeGuard.UnitTests;

public class DbContextModelTests
{
    private static UptimeGuardDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<UptimeGuardDbContext>()
            .UseSqlServer("Server=.\\SQLEXPRESS;Database=UptimeGuardModelTest;Trusted_Connection=True;")
            .Options;

        return new UptimeGuardDbContext(options);
    }

    [Fact]
    public void Model_ConfiguresExpectedTablesAndUniqueIndexes()
    {
        using var db = CreateContext();
        var model = db.Model;

        var adminEntity = model.FindEntityType(typeof(Admin));
        Assert.NotNull(adminEntity);
        Assert.Contains(adminEntity!.GetIndexes(), i => i.IsUnique && i.Properties.Any(p => p.Name == nameof(Admin.Username)));
        Assert.Contains(adminEntity.GetIndexes(), i => i.IsUnique && i.Properties.Any(p => p.Name == nameof(Admin.Email)));

        var websiteEntity = model.FindEntityType(typeof(Website));
        Assert.NotNull(websiteEntity);
        Assert.Contains(websiteEntity!.GetIndexes(), i => i.IsUnique && i.Properties.Any(p => p.Name == nameof(Website.Url)));
    }

    [Fact]
    public void Model_NotificationLogIncidentForeignKey_UsesNoActionToPreventMultipleCascadePaths()
    {
        using var db = CreateContext();
        var notificationEntity = db.Model.FindEntityType(typeof(NotificationLog));

        Assert.NotNull(notificationEntity);

        var incidentFk = notificationEntity!.GetForeignKeys()
            .Single(fk => fk.Properties.Any(p => p.Name == nameof(NotificationLog.IncidentId)));

        Assert.Equal(DeleteBehavior.NoAction, incidentFk.DeleteBehavior);
    }
}
