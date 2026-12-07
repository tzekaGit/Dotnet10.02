# Dotnet10.02 — Clean Architecture starter for .NET 10

A deliberately small starter template: a **.NET 10 Web API** built on
[Jason Taylor's Clean Architecture template](https://github.com/jasontaylordev/CleanArchitecture),
with the API separated from a lightweight Razor Pages front end, JWT bearer authentication,
and .NET Aspire for local orchestration.

The goal is to ship the essentials and let you add features. It is a starting point, not a finished product —
see [Status](#status) for what is and isn't included.

## What's different from Jason Taylor's template

| | Original | This template |
|---|---|---|
| Authentication | ASP.NET Identity UI | JWT bearer tokens issued by the API (`/api/Users/Login`), scope/role based policies |
| Authorization | Role-based | Secure by default: every endpoint requires a signed-in user unless marked `AllowAnonymous()` |
| Structure | One web project | Separate `Api` and `Presentation/WebApp` projects |
| Caching | None | Optional distributed cache pipeline (Memory / SQL Server / Redis) for queries implementing `ICacheableQuery` |
| Orchestration | None | .NET Aspire `AppHost` |

## Solution structure

```
src/
├── AppHost/          .NET Aspire orchestrator (start here)
├── ServiceDefaults/  Shared Aspire defaults (OpenTelemetry, health checks)
├── Domain/           Entities, enums, value objects, constants
├── Application/      MediatR use cases, validators, pipeline behaviours
├── DataAccess/       EF Core DbContext and configurations
├── Security/         JWT token service, authentication/authorization setup, password hashing
├── Api/              Minimal API endpoints (composition root)
└── Presentation/
    └── WebApp/       Razor Pages front end
tests/                Domain.UnitTests, Application.UnitTests, Application.FunctionalTests, Infrastructure.IntegrationTests
```

## Getting started

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), SQL Server (local or container),
and optionally Docker Desktop.

1. **Connection string.** The API reads `ConnectionStrings:dbConn-{API_ENV}`; `API_ENV` is `DEV` in the supplied launch profile.
   Add it with user secrets (or your own config source):

   ```bash
   dotnet user-secrets init --project src/AppHost
   dotnet user-secrets set "ConnectionStrings:dbConn-DEV" "Server=localhost;Database=Dotnet10;Trusted_Connection=True;TrustServerCertificate=True" --project src/AppHost
   ```

2. **JWT secret.** In `Development` the API uses a public, clearly-labelled development key from
   `appsettings.Development.json`. In any other environment the API refuses to start until you provide your own
   random value of at least 32 bytes, for example through the environment variable
   `Authentication__JwtSettings__Secret`.

3. **Run.** Always start the `AppHost` project (it supplies service discovery and connection strings):

   ```bash
   cd src/AppHost
   dotnet run
   ```

   The Aspire dashboard lists the running services; the API root redirects to its Swagger UI (`/api`) in non-production environments.

## Authentication

Configured in `src/Api/appsettings.json`:

```json
"Authentication": { "Mode": "Bearer", "TokenMode": "SharedJwt" }
```

- `POST /api/Users/Login` and `POST /api/Users/Register` are anonymous and rate limited (login: 5 attempts/minute).
- Everything else needs a bearer token. Endpoints can additionally require a policy, e.g.
  `.RequireAuthorization(Policies.ManageUsers)`; policies are defined in `Security/DependencyInjection.cs` and map to
  `scope` claims carried in the token.
- Only `Bearer` mode with a shared signing key is complete. `Basic` and `OAuth` modes are stubs/extension points.

## Adding a feature

Add a command or query under `src/Application`, a validator if needed, then a small endpoint class in
`src/Api/Endpoints` deriving from `EndpointGroupBase` (endpoint groups are discovered automatically).
`TodoItems` / `TodoLists` are the reference implementation.

## Testing

```bash
dotnet test
```

Test projects use NUnit, Shouldly, Moq, Respawn and Testcontainers (SQL Server); the functional tests need Docker.

## Status

- Included: API, authentication/authorization, validation, caching option, Aspire orchestration, tests for the Todo sample.
- **Not yet included:** EF Core migrations / database seeding (you must create the schema yourself for now) and a web UI
  that signs users in and calls the API — the `WebApp` project is currently a bare shell.
- Dependency licensing: `MediatR` and `AutoMapper` are dual-licensed (a free Community edition exists for small
  organisations; production use above that needs a license key). Check their terms before deploying commercially.

## License

[MIT](LICENSE). Based on Jason Taylor's Clean Architecture Solution Template (also MIT).
