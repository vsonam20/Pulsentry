# UptimeGuard System Architecture

## 1. Architectural Style

UptimeGuard uses a **modular monolithic architecture**:

```text
Angular Frontend (uptimeguard-ui)
        ↓  HTTPS / REST JSON (CORS-restricted)
ASP.NET Core Web API (UptimeGuard.API)
        ├── Controllers (thin HTTP layer, validation, DTO mapping)
        ├── Middleware (exception handling, rate limiting, security headers)
        ├── Services (application & domain services)
        ├── BackgroundServices (5-minute scheduled monitoring & SSL checks)
        └── Repositories / Data (EF Core DbContext & SQL Server)
                ↓
Microsoft SQL Server (UptimeGuardDb)
```

## 2. Database Entity-Relationship (ER) Overview

```mermaid
erDiagram
    Admins {
        int Id PK
        nvarchar Username UK
        nvarchar Email UK
        nvarchar PasswordHash
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Websites {
        int Id PK
        nvarchar Name
        nvarchar Url UK
        nvarchar Description
        int MonitoringIntervalMinutes
        int SlowResponseThresholdMs
        nvarchar ExpectedStatusPolicy
        bit IsMonitoringEnabled
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    WebsiteChecks {
        bigint Id PK
        int WebsiteId FK
        datetime2 CheckedAt
        int HttpStatusCode
        int ResponseTimeMs
        bit IsAvailable
        bit IsSlow
        nvarchar ErrorMessage
    }

    Incidents {
        int Id PK
        int WebsiteId FK
        nvarchar IncidentType
        datetime2 DetectedAt
        datetime2 RecoveredAt
        int DurationSeconds
        nvarchar Status
        nvarchar Description
    }

    NotificationLogs {
        bigint Id PK
        int WebsiteId FK
        int IncidentId FK
        nvarchar NotificationType
        nvarchar Recipient
        datetime2 SentAt
        nvarchar DeliveryStatus
        nvarchar ErrorMessage
    }

    SslChecks {
        bigint Id PK
        int WebsiteId FK
        datetime2 CheckedAt
        datetime2 CertificateExpiryDate
        int DaysRemaining
        nvarchar CertificateStatus
        nvarchar ErrorMessage
    }

    Websites ||--o{ WebsiteChecks : "has"
    Websites ||--o{ Incidents : "experiences"
    Websites ||--o{ NotificationLogs : "triggers"
    Incidents ||--o{ NotificationLogs : "referenced_by"
    Websites ||--o{ SslChecks : "checked_for"
```

## 3. Verified Technology Stack Versions (Phase 1)

- **Backend:** `.NET 8.0.428` SDK (`net8.0`), ASP.NET Core Web API, `Swashbuckle.AspNetCore` `6.6.2`
- **ORM & Database:** Entity Framework Core `8.0.11` (`Microsoft.EntityFrameworkCore.SqlServer` `8.0.11`, `Microsoft.EntityFrameworkCore.Design` `8.0.11`) + **Microsoft SQL Server 2025 Express** (`17.0.1000.7`, local instance `.\SQLEXPRESS`, database `UptimeGuardDb`)
- **Frontend:** Angular `20.3.x` (`@angular/cli` `20.3.43`), TypeScript `~5.9.2`, `chart.js` `4.6.3`, `@lucide/angular` `1.90.0`
- **Testing:** xUnit (`2.5.3`), `Microsoft.AspNetCore.Mvc.Testing` (`8.0.11`), Jasmine/Karma (`ChromeHeadless`)

## 4. Core Design Rules

- **UTC Everywhere:** All timestamps in SQL Server (`datetime2`) and API payloads use UTC.
- **No Exposed Entities:** Controllers accept and return DTOs only.
- **SSRF Protection:** Public URL checks and redirects validate schemes (`http`/`https`), resolve DNS, and reject private, loopback, link-local, and reserved IP ranges.
- **Single Monitoring Worker:** Initial deployment runs a single ASP.NET Core `BackgroundService` worker with per-website locking and a configurable concurrency semaphore to avoid overlapping or duplicate checks.
- **Observable Outage Reporting:** Incidents report the first observed failed check (`DetectedAt`) and first confirmed recovery (`RecoveredAt`), never claiming exact real-world outage start times.
