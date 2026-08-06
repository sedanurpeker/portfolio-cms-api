# ADR 0003: MSSQL as the Primary Database

## Status
Accepted

## Context
The data model is relational (Projects, Skills, Experience, Blog Posts, with real relationships between them) and the backend stack is ASP.NET Core/EF Core, which has first-class, well-documented support for SQL Server.

## Decision
Use Microsoft SQL Server (Developer/Express edition locally, containerized or managed in any future hosting environment) as the primary datastore, accessed exclusively through EF Core.

## Consequences
- Tight, well-supported integration with the chosen backend stack.
- Local development uses a real SQL Server Express instance rather than a lighter substitute (e.g. SQLite), so behavior matches production exactly — no "works on SQLite, breaks on SQL Server" surprises.
- Introduces the Windows Authentication / container networking conflict documented in the Sprint 1 TDD, resolved via a dual development-profile approach rather than by changing database engines.
