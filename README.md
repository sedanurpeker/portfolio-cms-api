# Personal Engineering Platform

A production-grade personal platform built to demonstrate full-stack software engineering: Clean Architecture, CQRS-lite, a self-hosted CMS-driven content model, and a polished Next.js frontend — not just a static portfolio.

**Status:** Sprint 1 — Phases 1–5 complete (Foundation, Domain, Infrastructure, Application, API). Backend is fully functional end-to-end: `POST`/`GET /api/v1/projects` work against a real database. Frontend (Phase 6) next.

## Stack

- **Backend:** ASP.NET Core (.NET 9), Clean Architecture, CQRS-lite via MediatR, EF Core, MSSQL
- **Frontend:** Next.js (App Router), TypeScript, Tailwind CSS
- **Infrastructure:** Docker (portable profile), dual-profile local development

## Documentation

Full project documentation lives in [`/docs`](./docs), including:
- [Architecture](./docs/architecture.md)
- [Folder Structure](./docs/folder-structure.md)
- [Database Design](./docs/database-design.md)
- [API Overview](./docs/api-overview.md)
- [Development Setup](./docs/development-setup.md)
- [Deployment Guide](./docs/deployment-guide.md)
- [Coding Standards](./docs/coding-standards.md)
- [Architecture Decision Records](./docs/adr)

## Quick Start

See [`docs/development-setup.md`](./docs/development-setup.md) for full instructions, including both the native and containerized development profiles.

## License

MIT — see [LICENSE](./LICENSE).
