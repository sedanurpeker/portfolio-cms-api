# Development Setup

Two development profiles exist, per the Sprint 1 TDD's Docker Strategy. Use Profile 1 day-to-day; use Profile 2 to verify the system is genuinely portable/deployable.

## Prerequisites

- .NET 9 SDK
- Node.js 20+ and npm
- SQL Server Express (local named instance) — for Profile 1 only
- Docker Desktop — for Profile 2 only

## Profile 1 — Native Development (day-to-day)

1. Ensure your local SQL Server Express instance is running and accessible (Windows Authentication).
2. From `backend/`, restore and build:
   ```
   dotnet restore
   dotnet build
   ```
3. Run the API:
   ```
   dotnet run --project src/Portfolio.Api
   ```
4. Confirm it's running: open `https://localhost:<port>/swagger` (port is assigned by the SDK on first run — check the console output) and confirm both endpoints are listed:
   - `POST /api/v1/projects` — try it with a valid title; expect `201` and the created project in the response
   - `GET /api/v1/projects` — expect `200` with an array containing the project just created
   `https://localhost:<port>/health` still works too, as a lightweight liveness check independent of the database.
5. From `frontend/`, install dependencies and run:
   ```
   npm install
   npm run dev
   ```

## Profile 2 — Containerized/Portable

1. Copy `.env.example` to `.env` and set a real `MSSQL_SA_PASSWORD`.
2. From the repo root:
   ```
   docker-compose up --build
   ```
3. Confirm it's running — note that Swagger is **not** available here (Docker Compose runs with `ASPNETCORE_ENVIRONMENT: Production`, and Swagger is Development-only, per `Program.cs`). Verify directly instead:
   ```
   curl http://localhost:8080/health
   curl -X POST http://localhost:8080/api/v1/projects -H "Content-Type: application/json" -d "{\"title\":\"Docker Test Project\"}"
   curl http://localhost:8080/api/v1/projects
   ```
   Expect `200` from the first and third calls, `201` from the second.

## Running Tests

```
dotnet test
```
(run from `backend/`)

## Notes

- Profile 1 uses Windows Authentication and cannot be replicated inside a container — this is intentional, not a bug. See ADR 0003 and ADR 0005 for the reasoning.
- Both profiles share identical Application/Domain/Infrastructure code and identical EF Core migrations; only configuration differs.
