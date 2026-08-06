# ADR 0008: Slug Uniqueness via Repository Check, Not Exception Handling

## Status
Accepted

## Context
`CreateProjectCommandHandler` must guarantee a unique slug. Two approaches were considered:

- **Exception-driven:** attempt the insert, catch the database's unique-constraint violation (`DbUpdateException` wrapping a `SqlException`), retry with a suffix.
- **Check-then-act:** query `IProjectRepository.SlugExistsAsync` before constructing the entity, retry with a suffix until a free slug is found (capped at 5 attempts).

The exception-driven approach would require the Application layer to catch an EF Core-specific exception type, directly violating this project's Clean Architecture principle that Application must remain independent of EF Core (ADR 0001).

A related question — where `SlugExistsAsync` should live — was also considered: extending `IProjectRepository` (Option A) vs. introducing a dedicated `ISlugUniquenessChecker` service (Option B). Option B would better name the business capability and would matter if uniqueness ever needed to span multiple entities, but at Sprint 1's scale (one entity, no cross-entity uniqueness requirement) it would add a new interface, DI registration, and Infrastructure class that does nothing but delegate to the same single EF Core query Option A already makes directly.

## Decision
Check-then-act, via `IProjectRepository.SlugExistsAsync` (Option A). The extraction trigger for `ISlugUniquenessChecker` is documented directly on the interface: if a second entity ever needs slug uniqueness checked against `Project`'s slugs too (not just its own), that's the point to extract a dedicated cross-entity abstraction.

## Consequences
- Application layer never references an EF Core-specific exception type — independence preserved.
- Trade-off, stated honestly: a small theoretical race condition exists (two near-simultaneous requests could both pass the existence check before either inserts) that exception-based retry against the database's own unique constraint wouldn't have. Acceptable for a single-admin system with no concurrent writers; would need revisiting if this system ever gained concurrent multi-user writes.
- `IProjectRepository` carries one method (`SlugExistsAsync`) that isn't strictly CRUD — accepted as reasonable at one entity's scale; the documented extraction trigger prevents this from being silently forgotten if the interface grows further.
