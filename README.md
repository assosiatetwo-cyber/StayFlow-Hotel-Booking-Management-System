# StayFlow — Hotel Booking Management System

StayFlow is a hotel booking and operations platform designed to help hotel teams manage properties, rooms, guests, and reservations through a unified application.

The solution is structured as a modular .NET application with an Angular client. Its architecture separates HTTP concerns, application workflows, domain rules, and infrastructure to support maintainable feature development and reliable booking operations.

## Planned capabilities

- Property and room administration
- Guest accounts and role-based access for administrators, managers, and customers
- Reservation creation, confirmation, cancellation, and booking history
- Date-based room availability with protection against overlapping reservations
- Operational dashboards for bookings, occupancy, and revenue
- Search, filtering, and paginated API results

## Technology

- **Backend:** C#, .NET 10, ASP.NET Core MVC Web API
- **Frontend:** Angular, TypeScript, Angular Material
- **Data:** Entity Framework Core, PostgreSQL
- **Quality:** xUnit, API integration testing
- **Delivery:** Docker Compose, GitHub Actions

## Architecture

The API uses MVC at the HTTP boundary: controllers handle requests and responses, DTOs define API contracts, and Angular components render the user interface. Clean Architecture organizes the backend dependencies:

```text
Angular client
      │ HTTP / JSON
      ▼
StayFlow.API ───────► StayFlow.Application
                            ▲        │
                            │        ▼
StayFlow.Infrastructure    StayFlow.Domain
```

The intended project references point inward:

- `Application` → `Domain`
- `Infrastructure` → `Application`, `Domain`
- `API` → `Application`, `Infrastructure`
- `Tests` → `Application`, `Domain`

```text
backend/
  StayFlow.sln
  StayFlow.API/
  StayFlow.Application/
  StayFlow.Domain/
  StayFlow.Infrastructure/
  StayFlow.Tests/
frontend/
  stayflow-angular/
```

### Booking integrity

The domain models hotels, rooms, and bookings, with rules for required hotel details, valid room capacity and pricing, valid stay dates, booking price snapshots, and booking status transitions. Date-specific availability is derived from reservations rather than stored as a static room flag.

PostgreSQL enforces non-overlapping active reservations with a GiST exclusion constraint over the room ID and the half-open stay range `[check-in, check-out)`. Cancelled bookings are excluded, so same-day checkout/check-in is permitted while concurrent overlapping inserts are rejected by the database.

## Implementation status

The repository includes the .NET 10 solution, domain model, validated application booking workflow, EF Core persistence mappings, ASP.NET Core Identity registration and login, JWT bearer authentication, role-based authorization, repository implementations, an initial PostgreSQL migration, and booking create/read API endpoints. Hotel, room, booking, and Identity account IDs are database-generated integers. Hotel/room management endpoints and the Angular application remain planned implementation areas.

Public registration creates a Customer account only; it never accepts a role from the client. Passwords must be at least 12 characters and include uppercase, lowercase, numeric, and non-alphanumeric characters. Admin, Manager, and Customer roles are initialized at startup. Failed login attempts are rate-limited through Identity lockout settings. Booking creation derives its guest ID from the authenticated JWT, and customers can only read their own bookings; managers and administrators can read any booking.

In the Development environment, API startup idempotently creates a sample hotel, room, and guest if they do not already exist. Their database-generated IDs are printed in the API startup log. The sample guest has no password and cannot sign in; register a customer through `POST /api/auth/register` to test authenticated booking. No sample hotel, room, or guest records are created outside Development.

## Database setup

Requirements: .NET 10 SDK and a PostgreSQL instance. The migration enables the PostgreSQL `btree_gist` extension; the database role used to apply migrations must be permitted to create it.

Configure the connection string in .NET User Secrets (run `init` once):

```powershell
dotnet user-secrets init --project .\backend\StayFlow.API\StayFlow.API.csproj
dotnet user-secrets set "ConnectionStrings:StayFlow" "Host=localhost;Port=5432;Database=stayflow;Username=<your-user>;Password=<your-local-password>" --project .\backend\StayFlow.API\StayFlow.API.csproj
```

Generate and store a local JWT signing key in User Secrets as well:

```powershell
$jwtBytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($jwtBytes)
$rng.Dispose()
$jwtKey = [Convert]::ToBase64String($jwtBytes)
dotnet user-secrets set "Jwt:SigningKey" $jwtKey --project .\backend\StayFlow.API\StayFlow.API.csproj | Out-Null
```

The API requires a signing key of at least 32 bytes and issues access tokens for 60 minutes by default. Do not commit database credentials or JWT signing keys; use your deployment platform's secret manager outside local development.

Restore the repository-local EF tool and apply the migration:

```powershell
Set-Location .\backend
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project .\StayFlow.Infrastructure\StayFlow.Infrastructure.csproj --startup-project .\StayFlow.API\StayFlow.API.csproj
```

## Build, test, and run

From the repository root:

```powershell
dotnet build .\backend\StayFlow.sln
dotnet test .\backend\StayFlow.sln
```

Run the API with the Development launch profile so it can load User Secrets:

```powershell
dotnet run --project .\backend\StayFlow.API\StayFlow.API.csproj --launch-profile http
```

The API root returns service information and `/openapi/v1.json` serves the OpenAPI document in Development. Authentication and booking requests are documented in `backend/StayFlow.API/StayFlow.API.http`. Register a Customer and log in to receive a token before calling protected booking endpoints; use the sample room ID printed at startup.
