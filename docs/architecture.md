# Architecture

## Overview

This system uses **Clean Architecture** on the backend, **CQRS-lite** (via MediatR) within the Application layer, and a **Next.js App Router** frontend consuming the API over REST.

## Backend Layers

```
Portfolio.Api             ← Controllers, Middleware, Program.cs (composition root)
  └─ Portfolio.Application  ← Commands, Queries, Handlers, Validators, Pipeline Behaviors
       └─ Portfolio.Domain    ← Entities, zero outward dependencies
  └─ Portfolio.Infrastructure ← EF Core, Repositories (implements Application's interfaces)
```

Dependency direction is strictly inward. `Domain` knows nothing about any other project. `Application` knows about `Domain` only. `Infrastructure` implements interfaces defined by `Application` but is never referenced by it directly. `Api` is the only project allowed to reference `Infrastructure`, and only at the composition root for dependency injection — controllers never reference `Infrastructure` types.

## Request Flow (current, as of Phase 5 completion)

The full flow below is live, verified against both development profiles (native SQLEXPRESS and containerized Docker) and covered by 25 passing tests across all four backend test projects:

```
Client → Controller → IMediator.Send(Command/Query)
  → ValidationBehavior → LoggingBehavior → Handler
    → Repository interface (Application) → Repository implementation (Infrastructure)
      → DbContext → MSSQL
```

`ProjectsController` binds HTTP requests to dedicated Api-layer contracts (`CreateProjectRequest`), explicitly mapped to Application commands via `ToCommand()` — see ADR 0009 for why these stay separate types rather than merging, a deliberate divergence from this document's original assumption. `ExceptionHandlingMiddleware` catches everything the pipeline throws and maps it per ADR 0007's hierarchy.

## Why This Structure

See `/docs/adr` for the full reasoning behind each major decision (Clean Architecture, CQRS-lite, MSSQL, Next.js, Docker, MediatR).

## Frontend

Next.js App Router. Public pages are Server Components fetching directly from the API. No client-side state management library is used yet — introduced only if/when a real need for client-side interactivity arises (e.g. the admin panel in a later sprint).
