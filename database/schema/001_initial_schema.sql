IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE TABLE [Admins] (
        [Id] int NOT NULL IDENTITY,
        [Username] nvarchar(100) NOT NULL,
        [Email] nvarchar(255) NOT NULL,
        [PasswordHash] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Admins] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE TABLE [Websites] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(150) NOT NULL,
        [Url] nvarchar(500) NOT NULL,
        [Description] nvarchar(500) NULL,
        [MonitoringIntervalMinutes] int NOT NULL DEFAULT 5,
        [SlowResponseThresholdMs] int NOT NULL DEFAULT 2000,
        [ExpectedStatusPolicy] nvarchar(100) NOT NULL DEFAULT N'2xx',
        [IsMonitoringEnabled] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Websites] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE TABLE [Incidents] (
        [Id] int NOT NULL IDENTITY,
        [WebsiteId] int NOT NULL,
        [IncidentType] nvarchar(50) NOT NULL,
        [DetectedAt] datetime2 NOT NULL,
        [RecoveredAt] datetime2 NULL,
        [DurationSeconds] int NULL,
        [Status] nvarchar(50) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        CONSTRAINT [PK_Incidents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Incidents_Websites_WebsiteId] FOREIGN KEY ([WebsiteId]) REFERENCES [Websites] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE TABLE [SslChecks] (
        [Id] bigint NOT NULL IDENTITY,
        [WebsiteId] int NOT NULL,
        [CheckedAt] datetime2 NOT NULL,
        [CertificateExpiryDate] datetime2 NULL,
        [DaysRemaining] int NULL,
        [CertificateStatus] nvarchar(50) NOT NULL,
        [ErrorMessage] nvarchar(1000) NULL,
        CONSTRAINT [PK_SslChecks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SslChecks_Websites_WebsiteId] FOREIGN KEY ([WebsiteId]) REFERENCES [Websites] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE TABLE [WebsiteChecks] (
        [Id] bigint NOT NULL IDENTITY,
        [WebsiteId] int NOT NULL,
        [CheckedAt] datetime2 NOT NULL,
        [HttpStatusCode] int NULL,
        [ResponseTimeMs] int NOT NULL,
        [IsAvailable] bit NOT NULL,
        [IsSlow] bit NOT NULL,
        [ErrorMessage] nvarchar(1000) NULL,
        CONSTRAINT [PK_WebsiteChecks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WebsiteChecks_Websites_WebsiteId] FOREIGN KEY ([WebsiteId]) REFERENCES [Websites] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE TABLE [NotificationLogs] (
        [Id] bigint NOT NULL IDENTITY,
        [WebsiteId] int NOT NULL,
        [IncidentId] int NULL,
        [NotificationType] nvarchar(50) NOT NULL,
        [Recipient] nvarchar(255) NOT NULL,
        [SentAt] datetime2 NOT NULL,
        [DeliveryStatus] nvarchar(50) NOT NULL,
        [ErrorMessage] nvarchar(1000) NULL,
        CONSTRAINT [PK_NotificationLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_NotificationLogs_Incidents_IncidentId] FOREIGN KEY ([IncidentId]) REFERENCES [Incidents] ([Id]),
        CONSTRAINT [FK_NotificationLogs_Websites_WebsiteId] FOREIGN KEY ([WebsiteId]) REFERENCES [Websites] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Admins_Email] ON [Admins] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Admins_Username] ON [Admins] ([Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Incidents_Status] ON [Incidents] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Incidents_WebsiteId_DetectedAt] ON [Incidents] ([WebsiteId], [DetectedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationLogs_IncidentId] ON [NotificationLogs] ([IncidentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationLogs_SentAt] ON [NotificationLogs] ([SentAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationLogs_WebsiteId_SentAt] ON [NotificationLogs] ([WebsiteId], [SentAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SslChecks_WebsiteId_CheckedAt] ON [SslChecks] ([WebsiteId], [CheckedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WebsiteChecks_CheckedAt] ON [WebsiteChecks] ([CheckedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WebsiteChecks_WebsiteId_CheckedAt] ON [WebsiteChecks] ([WebsiteId], [CheckedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Websites_IsMonitoringEnabled] ON [Websites] ([IsMonitoringEnabled]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Websites_Url] ON [Websites] ([Url]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211211736_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211211736_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

