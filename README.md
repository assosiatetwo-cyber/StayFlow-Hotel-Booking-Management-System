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
- **Frontend:** Angular, TypeScript, Angular Material, Tailwind CSS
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

The repository includes the .NET 10 solution, domain model, validated booking workflows, EF Core persistence mappings, ASP.NET Core Identity registration and login, JWT bearer authentication, role-based authorization, hotel and room management endpoints, booking history and lifecycle endpoints, a Manager/Admin dashboard API, repository implementations, and PostgreSQL migrations. The Angular client provides a Material-based Manager/Admin login, dashboard, hotel and room management, and booking management interfaces connected to the API. Hotel, room, booking, and Identity account IDs are database-generated integers.

Public registration creates a Customer account only; it never accepts a role from the client. Passwords must be at least 12 characters and include uppercase, lowercase, numeric, and non-alphanumeric characters. Admin, Manager, and Customer roles are initialized at startup. Failed login attempts are rate-limited through Identity lockout settings. Booking creation derives its guest ID from the authenticated JWT, and customers can only read or search their own bookings; managers and administrators can search across customers and read any booking. Customers may cancel their own Pending or Confirmed bookings only before the UTC check-in date. Managers and administrators may confirm Pending bookings or cancel any active booking. Invalid status transitions and closed cancellation windows return HTTP 409 Conflict. Hotel and room browse/search endpoints are public; creating, updating, or deactivating them requires the Manager or Admin role.

Hotel and room deactivation is a soft-delete operation: it preserves historical records, hides inactive items from public searches, and prevents new bookings. Room search can filter by capacity, type, price, and an optional check-in/check-out window; availability checks exclude overlapping Pending or Confirmed bookings. Booking history and management searches support filtering by guest, room, status, and inclusive check-in date range, with pagination and deterministic sorting.

In the Development environment, API startup idempotently creates a sample hotel, room, and guest if they do not already exist. Their database-generated IDs are printed in the API startup log. The sample guest has no password and cannot sign in; register a customer through `POST /api/auth/register` to test authenticated booking. A Development Manager account is created only when `DevelopmentManagement:Email` and `DevelopmentManagement:Password` are configured in User Secrets. No sample or management accounts are created outside Development.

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

To enable hotel and room write endpoints locally, configure a Development Manager account with a strong password:

```powershell
dotnet user-secrets set "DevelopmentManagement:Email" "manager@stayflow.local" --project .\backend\StayFlow.API\StayFlow.API.csproj
dotnet user-secrets set "DevelopmentManagement:Password" "<your-strong-local-password>" --project .\backend\StayFlow.API\StayFlow.API.csproj
```

The Development seeder assigns that account the Manager role. To inspect only these local values (do not share the password), run:

```powershell
dotnet user-secrets list --project .\backend\StayFlow.API\StayFlow.API.csproj | Select-String '^DevelopmentManagement:'
```

## Booking API

All booking endpoints require a bearer token. Customers can view and cancel their own bookings; Managers and Admins can search all bookings, confirm pending bookings, and cancel any active booking.

| Method | Endpoint | Access |
|---|---|---|
| `POST` | `/api/bookings` | Customer |
| `GET` | `/api/bookings/{id}` | Booking owner, Manager, or Admin |
| `GET` | `/api/bookings/mine` | Customer |
| `GET` | `/api/bookings` | Manager or Admin |
| `PATCH` | `/api/bookings/{id}/confirm` | Manager or Admin |
| `PATCH` | `/api/bookings/{id}/cancel` | Customer owner, Manager, or Admin |

History and management searches accept `page`, `pageSize`, `status`, `roomId`, `checkInFrom`, `checkInTo`, `sortBy` (`CheckIn`, `CheckOut`, or `Status`), and `descending`. The management search additionally accepts `guestId`; customer history always scopes results to the authenticated user, regardless of query parameters. The date range is inclusive. Customers can cancel before the UTC check-in date; an expired cancellation window or invalid status transition returns `409 Conflict`.

## Management dashboard

`GET /api/dashboard/summary` requires a Manager or Admin bearer token. It returns counts for all bookings and currently active hotels/rooms, plus occupancy and recent booking details. Occupancy is measured for the current UTC date; Pending and Confirmed stays count as occupied, and inactive rooms or hotels are excluded. The occupancy percentage is zero when there are no active rooms.

The monthly value is an estimate: it sums full prices for Confirmed bookings whose check-in date falls in the current UTC month. The app does not track payments, so this is not cash collected. The five recent bookings are ordered by generated booking ID because the model does not yet store a creation timestamp.

## Frontend development

The standalone Angular application uses Angular Material, Tailwind CSS, reactive forms, functional route guards, an HTTP interceptor, and Angular Signals for dashboard state. Dashboard data-access code and models are kept within their features; shared authentication and API concerns remain in `core`. The frontend management client provides Manager/Admin sign-in; the backend customer-registration endpoint remains available for API use. Management pages require a Manager or Admin account configured through Development User Secrets. The development server proxies `/api` requests to the ASP.NET Core API at `http://localhost:5220`, avoiding a permissive development CORS policy.

Start the backend first in one terminal:

```powershell
dotnet run --project .\backend\StayFlow.API\StayFlow.API.csproj --launch-profile http
```

In another terminal, install the locked dependencies and start Angular:

```powershell
Set-Location .\frontend\stayflow-angular
npm ci
npm start
```

Open `http://localhost:4200` and sign in with the Development Manager account configured through User Secrets. The API independently enforces the Manager/Admin role boundary. For this bearer-token MVP, the access token is kept in `sessionStorage`; a production deployment should evaluate an HttpOnly, Secure cookie/BFF and a token renewal strategy.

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

The API root returns service information and `/openapi/v1.json` serves the OpenAPI document in Development. Authentication, hotel, room, and booking requests are documented in `backend/StayFlow.API/StayFlow.API.http`. Use a Customer token for bookings and a Development Manager token for hotel/room changes; use the sample hotel and room IDs printed at startup for browse and search requests.
