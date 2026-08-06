# ADR 0002: CQRS-lite via MediatR, Not Full CQRS

## Status
Accepted

## Context
The Application layer needs an organizing pattern. Options considered: a plain service layer, CQRS-lite (commands/queries as discrete objects with handlers, via MediatR), or full CQRS with separate read/write data stores and event sourcing.

## Decision
Adopt CQRS-lite: every use case is a Command or Query object with a single handler, composed through MediatR pipeline behaviors for cross-cutting concerns (validation, logging, and later, audit logging). Explicitly reject full CQRS (separate read models, event sourcing) as unjustified for this project's scale.

## Consequences
- Cross-cutting concerns (validation, logging, audit) are implemented once as pipeline behaviors and apply automatically to every current and future use case.
- Clear, consistent shape for every use case, which scales predictably as entities are added.
- Full CQRS's benefits (independent read/write scaling, historical event replay) aren't needed here and aren't paid for — avoiding that complexity is itself the architectural decision worth recording.
