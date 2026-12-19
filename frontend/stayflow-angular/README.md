# StayFlow Angular Client

The StayFlow management client is a standalone Angular application styled with Angular Material and Tailwind CSS. Its feature-oriented structure keeps dashboard and hotel data access with their features. It provides Manager/Admin sign-in and a responsive management dashboard backed by the StayFlow API.

## Frontend structure

```text
src/app/
  core/
    api/                 Shared API root
    auth/                Authentication state, route guard, and interceptor
  features/
    auth/                Manager/Admin sign-in page
    dashboard/
      data-access/       Dashboard HTTP service
      models/            Dashboard response types
      dashboard-page.*  Dashboard UI and feature styles
    hotels/
      data-access/       Hotel HTTP service
      models/            Hotel and pagination types
      hotel-page.*       Searchable directory and management actions
      hotel-form-dialog.* Create/edit reactive form
    rooms/
      data-access/       Room HTTP service
      models/            Room and search types
      room-page.*        Hotel-scoped inventory, filters, and management actions
      room-form-dialog.* Create/edit reactive form
    bookings/
      data-access/       Booking search and lifecycle HTTP service
      models/            Booking and search types
      booking-page.*     Management register and status actions
  shared/
    layout/              Reusable authenticated management shell
    date-only.pipe.ts    Date-only formatting utility
```

Keep feature-specific code inside its feature. Put cross-feature infrastructure in `core`, and place genuinely reusable UI utilities in `shared`.

The dashboard, hotel management, room inventory, and booking register require a Manager or Admin account. Set up the local Development Manager credentials as described in the repository README.

The Hotels and Rooms pages use the existing Manager/Admin-protected APIs for filtering, pagination, sorting, create/update, activation, and soft deactivation. Room inventory is scoped to an active hotel; deactivated properties and rooms retain their booking history. The Bookings page uses the management search API and exposes only the booking transitions allowed by the backend.

## Run locally

Requirements: a Node.js release supported by Angular CLI 22 and npm. Tailwind CSS utilities are processed by the Angular build; component SCSS remains for feature-specific visual styling. Entrance motion respects the operating system's reduced-motion preference.

Start the ASP.NET Core API with its Development profile on port `5220`. Then, from this directory, install the locked dependencies and run the Angular dev server:

```powershell
npm ci
npm start
```

Open `http://localhost:4200`. The development server proxies `/api` requests to `http://localhost:5220`; no permissive API CORS configuration is needed.

## Validate

```powershell
npm run build
npm test -- --watch=false
```

The access token is held in browser `sessionStorage` for this bearer-token MVP. For production, evaluate an HttpOnly, Secure cookie/BFF and a token renewal strategy. The dashboard guard is only a navigation aid; the API independently requires a Manager or Admin role.
