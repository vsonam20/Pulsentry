# UptimeGuard

**Tagline:** Monitor. Detect. Stay Reliable.

Full-stack Website Reliability Monitoring Platform built with **Angular 20**, **ASP.NET Core 8 Web API**, **Entity Framework Core 8**, and **Microsoft SQL Server 2025 Express**.

---

## Current Progress (Phase 1 Verified)

- Modular monolithic solution structure (`UptimeGuard.sln`, `UptimeGuard.API`, `UptimeGuard.UnitTests`, `UptimeGuard.IntegrationTests`, `uptimeguard-ui`).
- EF Core 8 (`Microsoft.EntityFrameworkCore.SqlServer` `8.0.11`) configured for **Microsoft SQL Server 2025 Express** (`.\SQLEXPRESS`, database `UptimeGuardDb`).
- Initial database migration (`InitialCreate`) generated and applied with all core tables (`Admins`, `Websites`, `WebsiteChecks`, `Incidents`, `NotificationLogs`, `SslChecks`).
- Global exception handling middleware, restricted CORS policy (`http://localhost:4200`), Swagger/OpenAPI (`v1`), and `GET /api/health` database connectivity endpoint.
- Angular 20 frontend with the locked brand design system (`#590A1C` Burgundy, `#FCEA9C` Butter Yellow, `#A8D4F9` Baby Blue), responsive landing page, and live backend/database health card.

---

## Technology Stack & Verified Versions

| Layer | Technology | Version |
| --- | --- | --- |
| Backend Runtime | .NET SDK | `8.0.428` (`net8.0`) |
| Web API & Docs | ASP.NET Core / Swashbuckle.AspNetCore | `8.0` / `6.6.2` |
| ORM | Entity Framework Core SqlServer & Design | `8.0.11` |
| Database | Microsoft SQL Server 2025 Express | `17.0.1000.7` (`.\SQLEXPRESS`) |
| Frontend | Angular / TypeScript | `20.3.x` / `~5.9.2` |
| Charts & Icons | Chart.js / @lucide/angular | `4.6.3` / `1.90.0` |
| Testing | xUnit / AspNetCore.Mvc.Testing / Karma + Jasmine | `2.5.3` / `8.0.11` |

---

## Local Setup & Database Migration Instructions

### 1. Prerequisites
- **.NET 8 SDK** (`8.0.428` or compatible `8.0.x`)
- **Node.js** (`v24.14.1` or `>=20.19`) and **npm**
- **Microsoft SQL Server 2025 Express** (installed locally as instance `.\SQLEXPRESS` with Windows Authentication enabled)
- **EF Core CLI tool:** `dotnet tool install --global dotnet-ef --version 8.0.11`

### 2. Configure Database Connection (No Hardcoded Passwords)
Create `backend/UptimeGuard.API/appsettings.Development.json` (git-ignored) or set the `ConnectionStrings__DefaultConnection` environment variable. For local Windows dev with SQL Server 2025 Express (`.\SQLEXPRESS`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=UptimeGuardDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True;"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:4200"
    ]
  }
}
```

See [`.env.example`](.env.example) for all environment variables.

### 3. Apply EF Core Migrations
From the repository root (`uptimeguard/`):

```powershell
dotnet ef database update --project backend/UptimeGuard.API/UptimeGuard.API.csproj --startup-project backend/UptimeGuard.API/UptimeGuard.API.csproj
```

An idempotent SQL reference script is also exported at [`database/schema/001_initial_schema.sql`](database/schema/001_initial_schema.sql).

### 4. Run Backend & Frontend Locally
Terminal 1 (ASP.NET Core Web API on `http://localhost:5296`):
```powershell
dotnet run --project backend/UptimeGuard.API/UptimeGuard.API.csproj
```
- Swagger UI: `http://localhost:5296/swagger`
- Health endpoint: `http://localhost:5296/api/health`

Terminal 2 (Angular frontend on `http://localhost:4200`):
```powershell
cd frontend/uptimeguard-ui
npm start
```
- Application UI: `http://localhost:4200`

### 5. Run Tests
```powershell
# Backend unit and integration tests
dotnet test UptimeGuard.sln

# Frontend unit tests
cd frontend/uptimeguard-ui
npx ng test --watch=false --browsers=ChromeHeadless
```
