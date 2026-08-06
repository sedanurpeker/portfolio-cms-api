# Changelog

All notable changes to this project are documented here, generated from [Conventional Commits](https://www.conventionalcommits.org/) history, following the [Keep a Changelog](https://keepachangelog.com/) format.

## [Unreleased]

### Fixed — Post-Phase-5 Cleanup (pre-Phase-6 review follow-up)
- Added `SlugGeneratorTests` (9 test methods, 15 executions including a 7-case regression theory) — closes the two Medium-severity test-coverage gaps from the pre-Phase-6 architectural review (`SlugGenerator` itself, and the previously-untested coupling between its output and `Project.SlugFormat`'s validation)
- Removed an unnecessary self-aliased `using ConflictException = ...ConflictException;` in `ExceptionHandlingMiddleware` (no actual naming collision existed for that type)
- Updated `ProjectDbContextFactory`'s XML doc — no longer describes itself as a workaround for a since-resolved Phase 4/5 sequencing gap
- Updated `docs/development-setup.md` to verify the real `/api/v1/projects` endpoints instead of only `/health`; corrected to reflect that Swagger is unavailable in the Docker profile (`ASPNETCORE_ENVIRONMENT: Production`), using `curl` there instead
- **Total test count: 40** (11 Domain, 24 Application, 5 Api)

### Added — Phase 5 (API Layer) — Complete
- `ExceptionHandlingMiddleware` — maps the 4-type exception hierarchy (ADR 0007) to `application/problem+json`, with per-type log levels
- `Portfolio.Api/Contracts/Projects/CreateProjectRequest.cs` + `ToCommand()` — dedicated Api-layer request contract, explicitly mapped rather than binding directly to `CreateProjectCommand` (ADR 0009, a deliberate divergence from the original Sprint 1 TDD)
- `ProjectsController` — `POST /api/v1/projects` (201/400/409) and `GET /api/v1/projects` (200), both genuinely thin (bind → map → send → return)
- `Program.cs` fully wired: `AddApplication()`, `AddInfrastructure()`, exception middleware, controllers
- `Portfolio.Api.Tests` — 5 controller-level tests (`ProjectsControllerTests`) via `WebApplicationFactory<Program>` with an in-memory fake repository (`InMemoryProjectRepository`/`ApiTestFactory`), exercising the full HTTP → Controller → MediatR → Handler pipeline without a real database
- **Total test count: 25** (11 Domain, 9 Application, 5 Api), all passing

### Fixed during this phase (caught via consistency review, not shipped broken)
- `ExceptionHandlingMiddleware` originally used raw `JsonSerializer.Serialize`, producing PascalCase error responses inconsistent with the rest of the API's camelCase convention — fixed via `HttpResponse.WriteAsJsonAsync(..., options: null, ...)`, which resolves the app's DI-configured camelCase `JsonOptions`
- A `StatusCode`-after-body-write ordering bug introduced during that same fix, caught before packaging
- A `WriteAsJsonAsync` overload mismatch (the initial fix used a call shape with no matching overload) — resolved by looking up the actual .NET 9 API surface rather than relying on memory

### Verification status
- All 25 automated tests pass, including the in-memory `WebApplicationFactory`-based Api tests — but these use a faked repository, not a real database
- **Manual verification against a real database (both native SQLEXPRESS and Docker profiles) is the one remaining step**, not yet performed by either party as of this entry — see the verification checklist below

### Added — Phase 4 (Application Layer) — Complete
- `ProjectResponse` DTO + `ToResponse()` mapping extension (manual mapping, no AutoMapper)
- `CreateProjectCommand` + `CreateProjectCommandValidator` + `CreateProjectCommandHandler` (slug generation, collision resolution up to 5 attempts, persistence, response mapping)
- `GetProjectsQuery` + `GetProjectsQueryHandler`
- `IProjectRepository.SlugExistsAsync` (+ `EfProjectRepository` implementation) — enables collision detection without Application depending on EF Core's exception types
- Exception hierarchy: `ConflictException` (workflow conflicts, e.g. slug exhaustion) and `ValidationException` (wraps FluentValidation failures) — both distinct from Domain's own `DomainException`; see ADR 0007
- `ValidationBehavior` + `LoggingBehavior` (MediatR pipeline behaviors) and `Portfolio.Application/DependencyInjection.cs` (`AddApplication()`) — the Application layer's request pipeline is now fully wired; `CreateProjectCommandValidator` genuinely runs on every request, not just in isolated unit tests
- Application-layer unit tests: **9 passing** (3 `CreateProjectCommandHandler`, 2 `GetProjectsQueryHandler`, 3 `ValidationBehavior`, 1 `LoggingBehavior`)

### Architecture decisions this phase (see ADRs for full reasoning)
- Slug uniqueness resolved via explicit repository check-then-act, not by catching a database exception — keeps Application independent of EF Core (ADR 0008)
- API layer (Phase 5) will use dedicated request contracts explicitly mapped to Application commands, not bind directly to MediatR commands — a deliberate divergence from the original Sprint 1 TDD's assumption that they'd stay merged

### Added — Phase 1–3 (recap)
- Solution skeleton, Domain (`Project` entity + 11 tests), Infrastructure (`ProjectDbContext`, configuration, repository, DI, design-time factory), repo/documentation standards


