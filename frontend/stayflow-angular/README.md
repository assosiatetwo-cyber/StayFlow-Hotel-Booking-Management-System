# StayFlow Angular Client

The StayFlow management client is a standalone Angular application styled with Angular Material and Tailwind CSS. Its feature-oriented structure keeps dashboard data access and models with the dashboard UI. It provides Manager/Admin sign-in and a responsive dashboard backed by the StayFlow API.

## Frontend structure

```text
src/app/
  core/
    api/                 Shared API root
    auth/                Authentication state, route guard, and interceptor
  features/
    auth/                Sign-in page and form
    dashboard/
      data-access/       Dashboard HTTP service
      models/            Dashboard response types
      dashboard-page.*  Dashboard UI and feature styles
  shared/                Reusable UI utilities, such as date-only formatting
```

Keep feature-specific code inside its feature. Put cross-feature infrastructure in `core`, and place genuinely reusable UI utilities in `shared`.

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
