using Microsoft.EntityFrameworkCore;
using UptimeGuard.API.Models;

namespace UptimeGuard.API.Data;

/// <summary>
/// Primary Entity Framework Core database context for UptimeGuard.
/// </summary>
public class UptimeGuardDbContext : DbContext
{
    public UptimeGuardDbContext(DbContextOptions<UptimeGuardDbContext> options)
        : base(options)
    {
    }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Website> Websites => Set<Website>();
    public DbSet<WebsiteCheck> WebsiteChecks => Set<WebsiteCheck>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
    public DbSet<SslCheck> SslChecks => Set<SslCheck>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("Admins");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Username).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Email).IsRequired().HasMaxLength(255);
            entity.Property(a => a.PasswordHash).IsRequired().HasMaxLength(500);
            entity.Property(a => a.CreatedAt).HasColumnType("datetime2");
            entity.Property(a => a.UpdatedAt).HasColumnType("datetime2");
            entity.HasIndex(a => a.Username).IsUnique();
            entity.HasIndex(a => a.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.TokenHash).IsRequired().HasMaxLength(128);
            entity.Property(r => r.ReplacedByTokenHash).HasMaxLength(128);
            entity.Property(r => r.CreatedAt).HasColumnType("datetime2");
            entity.Property(r => r.ExpiresAt).HasColumnType("datetime2");
            entity.Property(r => r.RevokedAt).HasColumnType("datetime2");

            entity.HasOne(r => r.Admin)
                .WithMany(a => a.RefreshTokens)
                .HasForeignKey(r => r.AdminId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(r => r.TokenHash).IsUnique();
            entity.HasIndex(r => new { r.AdminId, r.ExpiresAt });
        });

        modelBuilder.Entity<Website>(entity =>
        {
            entity.ToTable("Websites");
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Name).IsRequired().HasMaxLength(150);
            entity.Property(w => w.Url).IsRequired().HasMaxLength(500);
            entity.Property(w => w.Description).HasMaxLength(500);
            entity.Property(w => w.ExpectedStatusPolicy).IsRequired().HasMaxLength(100).HasDefaultValue("2xx");
            entity.Property(w => w.MonitoringIntervalMinutes).HasDefaultValue(5);
            entity.Property(w => w.SlowResponseThresholdMs).HasDefaultValue(2000);
            entity.Property(w => w.IsMonitoringEnabled).HasDefaultValue(true);
            entity.Property(w => w.CreatedAt).HasColumnType("datetime2");
            entity.Property(w => w.UpdatedAt).HasColumnType("datetime2");
            entity.HasIndex(w => w.Url).IsUnique();
            entity.HasIndex(w => w.IsMonitoringEnabled);
        });

        modelBuilder.Entity<WebsiteCheck>(entity =>
        {
            entity.ToTable("WebsiteChecks");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.CheckedAt).HasColumnType("datetime2");
            entity.Property(c => c.ErrorMessage).HasMaxLength(1000);

            entity.HasOne(c => c.Website)
                .WithMany(w => w.WebsiteChecks)
                .HasForeignKey(c => c.WebsiteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(c => new { c.WebsiteId, c.CheckedAt });
            entity.HasIndex(c => c.CheckedAt);
        });

        modelBuilder.Entity<Incident>(entity =>
        {
            entity.ToTable("Incidents");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.IncidentType).IsRequired().HasMaxLength(50);
            entity.Property(i => i.DetectedAt).HasColumnType("datetime2");
            entity.Property(i => i.RecoveredAt).HasColumnType("datetime2");
            entity.Property(i => i.Status).IsRequired().HasMaxLength(50);
            entity.Property(i => i.Description).IsRequired().HasMaxLength(1000);

            entity.HasOne(i => i.Website)
                .WithMany(w => w.Incidents)
                .HasForeignKey(i => i.WebsiteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(i => new { i.WebsiteId, i.DetectedAt });
            entity.HasIndex(i => i.Status);
        });

        modelBuilder.Entity<NotificationLog>(entity =>
        {
            entity.ToTable("NotificationLogs");
            entity.HasKey(n => n.Id);
            entity.Property(n => n.NotificationType).IsRequired().HasMaxLength(50);
            entity.Property(n => n.Recipient).IsRequired().HasMaxLength(255);
            entity.Property(n => n.SentAt).HasColumnType("datetime2");
            entity.Property(n => n.DeliveryStatus).IsRequired().HasMaxLength(50);
            entity.Property(n => n.ErrorMessage).HasMaxLength(1000);

            entity.HasOne(n => n.Website)
                .WithMany(w => w.NotificationLogs)
                .HasForeignKey(n => n.WebsiteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Use NoAction on IncidentId to prevent SQL Server multiple cascade path conflicts.
            entity.HasOne(n => n.Incident)
                .WithMany(i => i.NotificationLogs)
                .HasForeignKey(n => n.IncidentId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(n => new { n.WebsiteId, n.SentAt });
            entity.HasIndex(n => n.SentAt);
        });

        modelBuilder.Entity<SslCheck>(entity =>
        {
            entity.ToTable("SslChecks");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.CheckedAt).HasColumnType("datetime2");
            entity.Property(s => s.CertificateExpiryDate).HasColumnType("datetime2");
            entity.Property(s => s.CertificateStatus).IsRequired().HasMaxLength(50);
            entity.Property(s => s.ErrorMessage).HasMaxLength(1000);

            entity.HasOne(s => s.Website)
                .WithMany(w => w.SslChecks)
                .HasForeignKey(s => s.WebsiteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(s => new { s.WebsiteId, s.CheckedAt });
        });
    }
}
