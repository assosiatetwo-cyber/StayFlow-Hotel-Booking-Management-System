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

The repository includes the .NET 10 solution, domain model, validated application booking workflow, EF Core persistence mappings, Identity account tables, repository implementations, an initial PostgreSQL migration, and booking create/read API endpoints. Hotel, room, booking, and Identity account IDs are database-generated integers. Authentication, hotel/room management endpoints, and the Angular application remain planned implementation areas.

The current booking create endpoint accepts a guest ID in its request body for development. Once authentication is implemented, the guest ID must come from the authenticated user rather than client input.

In the Development environment, API startup idempotently creates a sample hotel, room, and guest if they do not already exist. Their database-generated IDs are printed in the API startup log. The sample guest has no password and cannot sign in; it exists only to exercise booking persistence until registration and authentication are implemented. No sample records are created outside Development.

## Database setup

Requirements: .NET 10 SDK and a PostgreSQL instance. The migration enables the PostgreSQL `btree_gist` extension; the database role used to apply migrations must be permitted to create it.

Configure the connection string in .NET User Secrets (run `init` once):

```powershell
dotnet user-secrets init --project .\backend\StayFlow.API\StayFlow.API.csproj
dotnet user-secrets set "ConnectionStrings:StayFlow" "Host=localhost;Port=5432;Database=stayflow;Username=<your-user>;Password=<your-local-password>" --project .\backend\StayFlow.API\StayFlow.API.csproj
```

No database credentials should be committed to source control.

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

The API root returns service information and `/openapi/v1.json` serves the OpenAPI document in Development. Booking requests are documented in `backend/StayFlow.API/StayFlow.API.http`; use existing room and guest IDs after applying the database migration.
