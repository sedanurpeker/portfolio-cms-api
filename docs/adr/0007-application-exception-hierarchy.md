# ADR 0007: Application-Level Exception Hierarchy

## Status
Accepted

## Context
Beyond `DomainException` (Domain layer, entity invariant violations), the Application layer needs to signal other kinds of failure — input validation failures at the boundary, and use cases that can't complete due to a conflict with existing data (e.g. exhausting every reasonable slug variant for a title). Reusing `DomainException` for these was considered and rejected: a `Project` that can't get a unique slug is not an invalid entity, it's a valid entity that never gets constructed because the use case itself can't complete. Conflating these blurs a distinction worth keeping — both semantically and in the HTTP status codes each should map to.

## Decision
Four distinct exception types, each with a single clear meaning and HTTP mapping (applied by the API's exception-handling middleware, Phase 5):

- `DomainException` (Domain) — an entity's own invariant is violated → `422`
- `ValidationException` (Application) — wraps FluentValidation failures at the request boundary → `400`
- `ConflictException` (Application) — a use case can't complete due to a conflict with existing data → `409`
- `NotFoundException` (Application, not yet implemented — no lookup-by-id use case exists yet) — a requested entity doesn't exist → `404`

`ValidationException` is a dedicated Application-level type rather than reusing FluentValidation's own exception of the same name, so the middleware never needs to reference FluentValidation directly — and to avoid the type ambiguity that arises when both namespaces are in scope in the same file (resolved via a `using` alias where needed, not by renaming either type).

## Consequences
- Each exception type maps to exactly one HTTP status code — no branching logic needed in the middleware beyond a type check.
- Adding a new failure category means adding a new exception type with a clear single meaning, not overloading an existing one.
- Slightly more types to keep track of than a single generic exception — accepted, since the alternative (one exception type covering multiple unrelated failure modes) would make the middleware's mapping logic ambiguous and force every catch site to inspect a message string instead of a type.
