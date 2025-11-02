## Premium Calculator - Project Overview

This repository contains a small Premium Calculator application with a backend API and a frontend single-page app.

High-level layout:

- `backend/PremiumCalculatorAPI/` - ASP.NET Core Web API (C#)
- `frontend/premium-calculator/` - Frontend app (React + Vite)

## Backend (PremiumCalculatorAPI)

Location: `backend/PremiumCalculatorAPI/PremiumCalculatorAPI`

Key folders and files:

- `Program.cs` - Application entry point and host configuration.
- `API/Controllers/PremiumController.cs` - API controller exposing endpoints for premium calculation.
- `API/Middleware/ExceptionHandlerMiddleware.cs` - Global exception handling middleware.
- `API/Configurations/SwaggerConfig.cs` - Swagger/OpenAPI configuration.
- `Application/DTOs/` - Data Transfer Objects for requests and responses (e.g. `PremiumRequestDto`, `PremiumResponseDto`, `ErrorResponseDto`).
- `Application/Services/` - Application service interfaces and implementations (e.g. `IPremiumCalculatorService`, `PremiumCalculatorService`).
- `Domain/Entities/` - Domain models (e.g. `Occupation`, `OccupationRating`).
- `Infrastructure/Data/AppDbContext.cs` - EF Core DbContext (wiring for MySQL configured here if used).
- `Infrastructure/Repositories/` - Repository interfaces and implementations (e.g. `IOccupationRepository`, `OccupationRepository`).
- `PremiumCalculatorAPI.Tests/` - Unit tests for controllers, services, and repositories.

Notes:
- The backend follows a layered architecture (API / Application / Domain / Infrastructure).
- Unit tests are included under `PremiumCalculatorAPI.Tests` with tests for controllers, services and repositories.

## Frontend (premium-calculator)

Location: `frontend/premium-calculator/`

Key files and folders:

- `package.json` - Frontend dependencies and scripts.
- `index.html` - Main HTML template used by Vite.
- `src/main.jsx` - Frontend entry point.
- `src/App.jsx` / `src/components/PremiumCalculator.jsx` - Main application UI and the premium calculator component.
- `src/App.css`, `src/index.css` - Styling files.

Notes:
- The frontend is a React app scaffolded to work with Vite.
- Typical scripts (install, dev, build, preview) are available in `package.json`.

## Database

- Database engine: MySQL
- The database table structure/layout is provided in the repository as an image: `DB Diagram.png`.


## Where to look next

- Backend startup and configuration: `backend/PremiumCalculatorAPI/PremiumCalculatorAPI/Program.cs` and `appsettings.json`.
- Domain models: `backend/PremiumCalculatorAPI/PremiumCalculatorAPI/Domain/Entities/`.
- Frontend component: `frontend/premium-calculator/src/components/PremiumCalculator.jsx`.
- Tests: `backend/PremiumCalculatorAPI/PremiumCalculatorAPI.Tests/`.

## Quick run hints

- Backend (assuming .NET SDK installed):
  - From `backend/PremiumCalculatorAPI/` run `dotnet run` to start the API.
- Frontend (assuming Node.js installed):
  - From `frontend/premium-calculator/` run `npm install` then `npm run dev` to start the dev server.
