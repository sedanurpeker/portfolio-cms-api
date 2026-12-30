# Portfolio CMS API

[![CI](https://github.com/sedanurpeker/portfolio-cms-api/actions/workflows/ci.yml/badge.svg)](https://github.com/sedanurpeker/portfolio-cms-api/actions/workflows/ci.yml)

A REST API and web interface for managing portfolio projects, built with ASP.NET Core 9 and Next.js.

## Features

- Create, list and view projects by slug
- Automatic slug generation with conflict handling
- Request validation and consistent `application/problem+json` errors
- Project list and detail pages with theme support
- Backend and frontend tests run on every pull request

## Tech stack

- **Backend:** C#, ASP.NET Core 9, EF Core, SQL Server, MediatR, FluentValidation, Serilog
- **Frontend:** Next.js, TypeScript, Tailwind CSS
- **Testing and tooling:** xUnit, Vitest, Docker, GitHub Actions

## Architecture

The backend follows Clean Architecture with separate commands and queries:

- **Domain:** entities and business rules
- **Application:** use cases, validation and interfaces
- **Infrastructure:** EF Core and SQL Server
- **Api:** controllers, middleware and configuration

Design decisions are recorded in [docs/adr](docs/adr).

## API

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/v1/projects` | List all projects |
| GET | `/api/v1/projects/{slug}` | Get one project |
| POST | `/api/v1/projects` | Create a project |
| GET | `/health` | Health check |

## Run locally

Requires .NET 9 SDK, Node.js 22 and SQL Server. The commands are for Windows Command Prompt.

```bash
git clone https://github.com/sedanurpeker/portfolio-cms-api.git
cd portfolio-cms-api\backend
dotnet tool install --global dotnet-ef --version 9.*
set "ConnectionStrings__DefaultConnection=Server=localhost\SQLEXPRESS;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet ef database update --project src/Portfolio.Infrastructure --startup-project src/Portfolio.Api
dotnet run --project src/Portfolio.Api
```

In a second terminal, from the repository root:

```bash
cd frontend
copy .env.example .env.local
npm install
npm run dev
```

Set `API_BASE_URL` in `.env.local` to the address shown in the API console.

## Tests

```bash
dotnet test backend/Portfolio.sln
npm --prefix frontend test
```

## Status

In development. Authentication and the update and delete endpoints are not implemented yet, so the API should not be deployed publicly as is.

## License

[MIT](LICENSE)
