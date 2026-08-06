# API Overview

Interactive, always-current endpoint documentation is available via Swagger at `/swagger` when running in the Development environment. This document provides narrative context Swagger doesn't — *why* an endpoint exists and how it fits the broader system — updated alongside each sprint.

## Live Endpoints (Phase 5 complete)

### `GET /health`
Still present alongside real routing — kept as a lightweight liveness check independent of the Application/Infrastructure layers (it doesn't touch MediatR or the database), useful for container orchestration health probes later. Not removed, contrary to the original Phase 1 plan to retire it once real endpoints existed — there was no real reason to.

**Response (200):**
```json
{ "status": "healthy", "timestampUtc": "2026-08-03T12:00:00Z" }
```

### `POST /api/v1/projects`
Creates a project. Request body: `CreateProjectRequest` (Api contract) → mapped via `ToCommand()` → `CreateProjectCommand` (Application). See ADR 0009 for why these are two distinct types rather than one shared shape.

- **201 Created** — `Location` header points to `api/v1/projects/{slug}` (anticipating a future `GetBySlug` endpoint, which doesn't exist yet)
- **400 Bad Request** — validation failure (empty/overlong title, overlong tagline/description), `application/problem+json` with an `errors` field-level dictionary
- **409 Conflict** — every reasonable slug variant for the title is already taken (see ADR 0008)

### `GET /api/v1/projects`
Lists all projects, newest first. No pagination yet (deferred until the list is large enough to matter).

- **200 OK** — array of `ProjectResponse`, empty array if none exist (never `404`)

## Conventions

All endpoints follow the API naming and versioning conventions defined in `/docs/coding-standards.md` — plural resource nouns, `/api/v1/` prefix, `application/problem+json` error responses (camelCase, consistent with success response casing — see the Phase 5 completion changelog entry for a casing bug that was caught and fixed here).
