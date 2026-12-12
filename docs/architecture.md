# PULSENTRY – SYSTEM ARCHITECTURE

## 1. Architectural Style

Pulsentry follows a **Modular Monolithic Architecture**. The application is divided into separate modules for frontend, backend, business logic, monitoring services, and database operations.

```text
Angular Frontend (Pulsentry UI)
          |
          | HTTP / REST JSON
          | (CORS configured)
          v
ASP.NET Core Web API (UptimeGuard.API)
          |
          +-- Controllers
          |     Handles HTTP requests and responses
          |
          +-- Middleware
          |     Handles application-level request processing
          |
          +-- Services
          |     Contains business logic and application operations
          |
          +-- Background Services
          |     Performs scheduled website and SSL monitoring
          |
          +-- Data Access Layer
          |     Entity Framework Core and DbContext
          |
          +-- Models and DTOs
                Defines database entities and API data structures
                         |
                         v
              Microsoft SQL Server
              Database: UptimeGuardDb