# PremiumCalculatorAPI

## Overview
- Minimal ASP.NET Core (.NET 8) API that calculates monthly premiums based on death sum insured, occupation rating factor and age.
- Endpoints:
  - GET  /api/v1/premium/occupations  -> list of occupations
  - POST /api/v1/premium/calculate   -> calculate monthly premium

## Clean architecture layers & file locations
- API (Presentation)
  - Controllers (HTTP entry points / validation / responses)
    - PremiumController: PremiumCalculatorAPI\API\Controllers\PremiumController.cs
  - API configuration / middleware
    - SwaggerConfig: PremiumCalculatorAPI\API\Configurations\SwaggerConfig.cs
- Application (Business logic)
  - Services implementing domain rules and validations
    - PremiumCalculatorService: PremiumCalculatorAPI\Application\Services\PremiumCalculatorService.cs
  - Service interfaces (if present) live alongside services or under Application\Interfaces
- Infrastructure (Data access & persistence)
  - EF Core DbContext
    - AppDbContext: PremiumCalculatorAPI\Infrastructure\Data\AppDbContext.cs
  - Repositories (data access abstractions / implementations)
    - IOccupationRepository: PremiumCalculatorAPI\Infrastructure\Repositories\IOccupationRepository.cs
    - OccupationRepository: PremiumCalculatorAPI\Infrastructure\Repositories\OccupationRepository.cs
  - Entity models (domain / persistence models)
    - Occupation, OccupationRating defined in the project (look under Infrastructure or a Models folder)
- Composition / Startup
  - Program.cs (DI registrations, provider configuration, logging, API versioning)
    - PremiumCalculatorAPI\Program.cs
- Configuration
  - appsettings.json (connection strings, logging levels)
    - PremiumCalculatorAPI\appsettings.json
  - appsettings.Development.json
    - PremiumCalculatorAPI\appsettings.Development.json

## Request flow (high-level)
1. HTTP request -> Controller (PremiumController)
2. Controller validates input and calls Application service (PremiumCalculatorService)
3. Service executes business rule and calls Repository if it needs data
4. Repository accesses the database through AppDbContext (EF Core)
5. Result returns back up the chain -> Controller -> HTTP response

## Important files to inspect or change
- To change persistence provider / connection string:
  - PremiumCalculatorAPI\appsettings.json (ConnectionStrings:DefaultConnection)
  - PremiumCalculatorAPI\Program.cs (DbContext registration)
- To change logging levels:
  - PremiumCalculatorAPI\appsettings.json (Logging:LogLevel) and Program.cs (logging providers)
- To extend models or add migrations:
  - PremiumCalculatorAPI\Infrastructure\Data\AppDbContext.cs and entity classes

## Unit tests overview
- Test project: PremiumCalculatorAPI.Tests (xUnit)
  - Project file: PremiumCalculatorAPI.Tests\PremiumCalculatorAPI.Tests.csproj
- Testing libraries used:
  - xUnit (test framework)
  - Moq (mocking)
  - Microsoft.EntityFrameworkCore.InMemory (in-memory EF Core provider for repository tests)
  - Microsoft.TestPlatform.TestHost (test host for Visual Studio)
- Coverage of tests included:
  - Services
    - PremiumCalculatorAPI.Tests\Services\PremiumCalculatorServiceTests.cs
    - Validates calculation correctness and argument validation (ArgumentException).
  - Repositories
    - PremiumCalculatorAPI.Tests\Repositories\OccupationRepositoryTests.cs
    - Uses EF Core InMemory to verify queries (GetOccupations, GetRatingByOccupation) and edge cases (not found / empty inputs).
  - Controllers
    - PremiumCalculatorAPI.Tests\Controllers\PremiumControllerTests.cs
    - Uses Moq to simulate repository/service behavior and verifies controller responses for happy and error paths (400, 404, 500, Ok).

How tests are structured (mapping)
- PremiumCalculatorAPI.Application.Services -> tested by PremiumCalculatorAPI.Tests\Services\PremiumCalculatorServiceTests.cs
- PremiumCalculatorAPI.Infrastructure.Repositories -> tested by PremiumCalculatorAPI.Tests\Repositories\OccupationRepositoryTests.cs
- PremiumCalculatorAPI.API.Controllers -> tested by PremiumCalculatorAPI.Tests\Controllers\PremiumControllerTests.cs

## Run tests locally
- From solution root (recommended):
  - dotnet test PremiumCalculatorAPI.Tests
- To run all tests in solution:
  - dotnet test
- Run a single test (example):
  - dotnet test --filter "FullyQualifiedName~PremiumCalculatorAPI.Tests.Services.PremiumCalculatorServiceTests.CalculatePremium_ValidInputs_ReturnsExpectedValue"
- Visual Studio:
  - Open Test Explorer (__Test > Test Explorer__) and Run All or individual tests.
  - Use __Debug Test__ to step through failing tests.

Test environment notes
- Repository tests use the EF Core InMemory provider � good for fast unit tests but not a replacement for integration tests against MySQL.
- Controller tests use Moq to isolate external dependencies (repository/service). They verify HTTP status codes, expected DTO payloads, and exception handling.


## Development setup (quick)
1. Edit connection string in PremiumCalculatorAPI\appsettings.json:
   - "ConnectionStrings": { "DefaultConnection": "Server=...;Database=...;User=...;Password=...;" }
2. Ensure required NuGet packages:
   - Pomelo.EntityFrameworkCore.MySql
   - Microsoft.EntityFrameworkCore.Design
3. Create and apply EF migrations (example CLI):
   - dotnet tool install --global dotnet-ef
   - dotnet ef migrations add InitialCreate -s PremiumCalculatorAPI
   - dotnet ef database update -s PremiumCalculatorAPI
4. Run locally:
   - In Visual Studio: press __F5__ (debug) or __Ctrl+F5__ (run without debugging)
   - Or CLI: `dotnet run --project PremiumCalculatorAPI`


## Assumptions & clarifications

This section documents assumptions, precise business rules implemented in the code, and areas that may need clarification or follow-up. It is intended to help maintainers and reviewers understand the current behavior and any implicit choices made in the implementation.

- Purpose: the API exposes a single calculation endpoint (`POST /api/v1/premium/calculate`) which returns a `PremiumResponseDto` that contains a `MonthlyPremium` decimal value.

- Input DTO (request shape): `PremiumRequestDto` fields used by the controller/service:
  - `Name` (string) — optional for calculation.
  - `AgeNextBirthday` (int) — required. The controller validates this is > 0 and passes it to the service as the `age` parameter.
  - `DateOfBirth` (string) — present on the DTO but not used by the current calculation flow (the controller uses `AgeNextBirthday`).
  - `Occupation` (string) — required. Must match an occupation name present in the database (exact match). If the occupation is missing or not found, the API returns an error.
  - `DeathSumInsured` (decimal) — required. Must be > 0.

- Validation and error handling:
  - Controller-level validations (throw `PremiumCalculatorException` with HTTP status codes):
    - Null request -> BadRequest
    - Empty `Occupation` -> BadRequest
    - `AgeNextBirthday` <= 0 -> BadRequest
    - `DeathSumInsured` <= 0 -> BadRequest
  - Repository-level errors (e.g., no occupations or no rating found) throw `PremiumCalculatorException` with appropriate HTTP status codes (NotFound or InternalServerError).
  - Service-level validations: `PremiumCalculatorService.CalculatePremium` throws `ArgumentException` if `deathSumInsured`, `factor`, or `age` are <= 0.

- Occupation rating data model:
  - `OccupationRating` contains `Id`, `RatingName`, and `Factor` (decimal). The repository looks up the `Factor` by joining the `Occupations` and `Ratings` tables.
  - The `Factor` is expected to be a positive decimal (e.g., 1.0, 1.1, 1.5, etc.). The service expects `factor > 0`.

- Exact calculation implemented (important to review):

  The service currently computes the returned value using the following formula (copied from `PremiumCalculatorService`):

  $$\text{MonthlyPremium} = \frac{\text{DeathSumInsured} \times \text{Factor} \times \text{Age}}{1000} \times 12$$

  Notes and clarification:
  - The value above is returned in the `MonthlyPremium` property of the response DTO.
  - This formula multiplies by 12. That means the returned number will be 12 times the value you might expect if the intended formula was "(DSI * factor * age) / 1000 / 12" (which is a common way to convert an annual premium into a monthly premium). In short: the math in code currently multiplies by 12, so despite the property name `MonthlyPremium` the magnitude may reflect an annual scaling. This is probably intentional in this repo's tests, but it is a non-obvious detail and worth confirming with the product owner.
  - Recommendation: If the intended business rule is to return a monthly payment derived from an annual premium, consider changing the formula to divide by 12 instead of multiplying by 12. If the current behavior is intended, add explicit documentation and a unit test demonstrating the expected numeric example.

- Rounding and formatting:
  - The service returns a raw `decimal` without additional rounding or currency formatting. Consumers should decide rounding/currency display rules (e.g., two decimal places) when presenting results.

- Currency and units:
  - The API assumes `DeathSumInsured` and the returned premium are in the same base currency (no currency conversion is applied).

- Occupation matching and casing:
  - Occupation lookup in the repository uses an equality comparison against the `Name` stored in the DB. Ensure client requests use the exact occupation name (or update repository to use case-insensitive matching / a canonical id).

- Tester assumptions / tests to check:
  - Unit tests in the repo target the existing formula and behavior. 
  - Controller and repository tests simulate the database via EF InMemory and use `Moq` for other layers. 