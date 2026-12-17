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

When persistence is introduced, PostgreSQL will enforce non-overlapping reservations at the database level. This protects booking integrity when simultaneous requests race, while the API can return a conflict response when a room is no longer available.

## Implementation status

The repository currently contains the .NET 10 solution structure and initial domain model. The API project is scaffolded; persistence, API workflows, and the Angular application are planned implementation areas.

## Build and run

Requirements: .NET 10 SDK.

From the repository root:

```powershell
dotnet build .\backend\StayFlow.sln
dotnet test .\backend\StayFlow.sln
dotnet run --project .\backend\StayFlow.API\StayFlow.API.csproj
```

The current API scaffold exposes its OpenAPI document in the Development environment.
