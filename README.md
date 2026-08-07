# Theo's Clean Blueprint

A production-grade Clean Architecture solution for **.NET 10**, built on [Jason Taylor's Clean Architecture Template](https://github.com/jasontaylordev/CleanArchitecture) and extended for real-world enterprise deployments.

> This is not just a starting point — it is a blueprint. Every architectural decision has been made with production deployment, security, and scalability in mind.

---

## What's Different from Jason Taylor's Template

Jason Taylor's template is an excellent learning resource and clean starting point. This blueprint extends it with the features teams consistently need when moving from template to production:

| Feature | JT Original | Theo's Clean Blueprint |
|---|---|---|
| Authentication | ASP.NET Identity UI | Custom JWT + Basic auth, configurable per environment |
| Authorization | Role-based (basic) | Policy-based with custom roles and claims |
| Caching | None | Distributed cache pipeline (Memory / SQL Server / Redis) |
| Orchestration | None | .NET Aspire with native and container modes |
| Frontend | Razor Pages / React | Blazor Server + Razor Pages |
| Project structure | Single Web project | Multi-project, two-tier enterprise topology |
| Configuration | `IConfiguration` | Strongly typed `IConfig` / `AppSettings` with assembly scanning |
| API client | None | `ApiClientProxy` with Bearer token and resilience handlers |
| OpenAPI | NSwag (build-time) | NSwag (runtime, no spawned processes) |
| Deployment topology | Single server | API behind firewall + public Web tier |

---

## Architecture

### Clean Architecture Layers

```
Domain
  └── Entities, Value Objects, Enums, Constants

Application
  └── Use Cases (Commands / Queries via MediatR)
  └── Pipeline Behaviours (Validation, Caching, Exception Handling)
  └── Interfaces (IAppCache, IConfig, IUser, ...)

DataAccess (Infrastructure)
  └── EF Core DbContext, Migrations, Repositories

Security (Infrastructure)
  └── JWT Token Service, Auth Handlers, Password Hasher

Api
  └── Minimal API Endpoints, DI Composition Root

BlazorApp / WebApp
  └── Presentation Tier (Blazor Server / Razor Pages)

ApiClientProxy
  └── Typed HTTP client with auth token handling
```

### Two-Tier Enterprise Deployment

The solution is designed for deployments where the API and Web tiers run on **physically separate servers**:

```
Internet
    │
    ▼
┌─────────────────────┐
│   Web Server        │  BlazorApp / WebApp (public-facing)
│   (Public DMZ)      │  ApiClientProxy
└─────────────────────┘
    │  Internal network only
    ▼
┌─────────────────────┐
│   API Server        │  Api (never directly accessible)
│   (Behind Firewall) │  Application + DataAccess + Security
└─────────────────────┘
    │
    ▼
┌─────────────────────┐
│   Data Layer        │  SQL Server + Redis (optional)
└─────────────────────┘
```

`AppSettings` and `IConfig` are intentionally separate between the `Application` and `WebApp.Common` layers — each tier owns its configuration independently, so a compromised web server has no visibility into API-side secrets.

---

## Solution Structure

```
src/
├── AppHost/              .NET Aspire orchestrator (start here)
├── ServiceDefaults/      Shared Aspire service defaults (OpenTelemetry, health checks)
├── Domain/               Entities, enums, value objects, domain constants
├── Application/          MediatR use cases, pipeline behaviours, interfaces
├── DataAccess/           EF Core, migrations, ApplicationDbContext
├── Security/             JWT, Basic auth, password hashing, policies
├── Api/                  Minimal API endpoints, DI composition
├── ApiClientProxy/       HTTP client proxy with auth token handling
├── BlazorApp/            Blazor Server frontend
├── WebApp/               Razor Pages frontend
└── WebApp.Common/        Shared contracts, request models, interfaces

tests/
├── Domain.UnitTests/
├── Application.UnitTests/
├── Application.FunctionalTests/
└── Infrastructure.IntegrationTests/
```

---

## Key Features

### Configurable Authentication

Authentication mode is controlled via `appsettings.json` — no code changes needed between environments:

```json
{
  "Auth": {
    "AuthMode": "Bearer",
    "BearerTokenMode": "SharedJwt"
  }
}
```

Supported modes:
- `Bearer` — JWT token authentication (production default)
- `Basic` — HTTP Basic authentication (useful for service-to-service or dev)
- `None` — no authentication (dev/testing only)

### Distributed Caching Pipeline

Queries opt into caching by implementing `ICacheableQuery`:

```csharp
public record GetUsersWithPaginationQuery : ICacheableQuery, IRequest<PaginatedList<UserBriefDto>>
{
    public string CacheKey => "Users_Paginated";
    public TimeSpan? SlidingExpiration => TimeSpan.FromMinutes(10);
}
```

The `CachingBehaviour` MediatR pipeline behaviour handles the rest automatically. Cache backing store is configured in `appsettings.json`:

```json
{
  "DistributedCacheConfig": {
    "Enabled": true,
    "DistributedCacheType": "Memory"
  }
}
```

Supported stores: `Memory`, `SqlServer`, `Redis`.

### Strongly Typed Configuration

All configuration is strongly typed via `IConfig`. New config classes are discovered automatically via assembly scanning — no manual registration needed:

```csharp
public class EmailConfig : IConfig
{
    public bool Enabled { get; protected set; } = false;
    public string Host { get; protected set; } = string.Empty;
    public int Port { get; protected set; } = 587;
}
```

Consumed anywhere via injected `AppSettings`:

```csharp
var emailConfig = _appSettings.Get<EmailConfig>();
```

### .NET Aspire Orchestration

The `AppHost` project supports two modes, controlled by the `useContainers` flag in `AppHost/Program.cs`:

- **Native mode** (default) — runs projects directly, fastest for daily development
- **Container mode** — builds and runs Docker images, closest to production

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [.NET Aspire workload](https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/setup-tooling)
- SQL Server (local or via connection string)
- Docker Desktop (optional, for container mode)

Install the Aspire workload if not already installed:

```bash
dotnet workload install aspire
```

### Running the Solution

> **Important:** Always use `AppHost` as the startup project. Running `Api`, `BlazorApp`, or `WebApp` directly will fail — they depend on Aspire for service discovery, connection strings, and environment variables.

**Via Visual Studio:**
1. Set `AppHost` as the startup project
2. Press `F5`

**Via CLI:**
```bash
cd src/AppHost
dotnet run
```

The Aspire dashboard will open automatically and show all running services with their URLs, logs, and telemetry.

### Connection Strings

Add your SQL Server connection string to `appsettings.json` or user secrets:

```json
{
  "ConnectionStrings": {
    "GRAMOS2022Db-DEV": "Server=localhost;Database=CleanBlueprint;Trusted_Connection=True;"
  }
}
```

### Database Migrations

```bash
cd src/DataAccess
dotnet ef database update
```

---

## Code Scaffolding

The solution supports the `ca-usecase` scaffolding tool from JT's template to generate new commands and queries in the Application layer.

Create a new command:

```bash
dotnet new ca-usecase --name CreateProduct --feature-name Products --usecase-type command --return-type int
```

Create a new query:

```bash
dotnet new ca-usecase --name GetProducts --feature-name Products --usecase-type query --return-type ProductsVm
```

If the template is not installed:

```bash
dotnet new install Clean.Architecture.Solution.Template::10.0.0-preview
```

---

## Testing

The solution includes unit, integration, and functional tests.

```bash
dotnet test
```

Test projects use NUnit, Shouldly, Moq, Respawn, and Testcontainers for SQL Server integration tests.

---

## Technology Stack

| Concern | Library / Tool |
|---|---|
| Framework | .NET 10 |
| Orchestration | .NET Aspire 9 |
| ORM | Entity Framework Core 10 |
| Database | SQL Server |
| Mediator | MediatR 14 |
| Validation | FluentValidation 12 |
| Mapping | AutoMapper 16 |
| API Docs | NSwag 14 |
| Caching | IDistributedCache (Memory / SQL / Redis) |
| Auth | JWT Bearer + custom Basic auth |
| Observability | OpenTelemetry (traces, metrics, logs) |
| Frontend | Blazor Server + Razor Pages |
| Package Management | Central Package Management (`Directory.Packages.props`) |
| Code Style | EditorConfig |

---

## Code Style & Formatting

The solution includes [EditorConfig](https://editorconfig.org/) support to maintain consistent coding styles across editors and IDEs. The `.editorconfig` file at the root defines the formatting rules for the solution.

---

## Credits

Built on [Jason Taylor's Clean Architecture Template](https://github.com/jasontaylordev/CleanArchitecture) (v10.0.0-preview). Extended by **Theo Tzeka** with production enterprise patterns.

---

## License

This project is licensed under the MIT License.
