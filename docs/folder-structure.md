# Folder Structure

```
/ (repo root)
  README.md, LICENSE, CHANGELOG.md, CONTRIBUTING.md, CODE_OF_CONDUCT.md
  .gitignore, .editorconfig, .env.example
  docker-compose.yml

  /docs                      ← Living documentation (this folder)
    /adr                      ← Architecture Decision Records (immutable once written)

  /backend
    Portfolio.sln
    /src
      /Portfolio.Domain          ← Entities, zero dependencies
        /Entities                  ← Project
        /Exceptions                ← DomainException
      /Portfolio.Application     ← Commands/Queries/Handlers, CQRS-lite
        /Common
          /Behaviors                ← ValidationBehavior, LoggingBehavior
          /Exceptions                ← ValidationException, ConflictException
          /Interfaces                 ← IProjectRepository
          SlugGenerator.cs
        /Projects
          /Commands/CreateProject   ← Command, Validator, Handler
          /Queries/GetProjects      ← Query, Handler
          /Dtos                       ← ProjectResponse
        DependencyInjection.cs      ← AddApplication()
      /Portfolio.Infrastructure  ← EF Core, MSSQL, Repositories
      /Portfolio.Api             ← Controllers, Program.cs, Dockerfile
        /Contracts
          /Projects                 ← CreateProjectRequest + ToCommand() mapping
        /Controllers               ← ProjectsController
        /Middleware                ← ExceptionHandlingMiddleware
    /tests
      /Portfolio.Domain.Tests
      /Portfolio.Application.Tests
      /Portfolio.Api.Tests
        /Controllers                ← ProjectsControllerTests
        /TestSupport                ← ApiTestFactory, InMemoryProjectRepository

  /frontend
    /app                       ← Next.js App Router routes
    /lib                       ← API client, shared utilities
```

## Responsibility Summary

| Project/Folder | Responsibility |
|---|---|
| `Portfolio.Domain` | Business entities and domain exceptions. No framework dependencies. |
| `Portfolio.Application` | Use-case orchestration: Commands, Queries, Handlers, Validators, Pipeline Behaviors, and the repository interfaces Infrastructure must implement. |
| `Portfolio.Infrastructure` | The only project allowed to reference EF Core or MSSQL directly. Implements Application's interfaces. |
| `Portfolio.Api` | HTTP boundary: routing, middleware, Swagger, and the DI composition root. No business logic. |
| `/docs` | Explains the system's current *what* and *how* — kept in sync every sprint. |
| `/docs/adr` | Records *why* — one immutable file per significant decision. |
| `/frontend/app` | Page routes, following the App Router file-based routing convention. |
| `/frontend/lib` | Shared, non-visual code — API client, type definitions, utilities. |

This document is updated every sprint as new folders/projects are added — it should never describe aspirational structure that doesn't exist yet.
