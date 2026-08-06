# ADR 0009: Dedicated API Contracts, Explicitly Mapped to Application Commands

## Status
Accepted

## Context
The original Sprint 1 TDD assumed the API's request body would bind directly to `CreateProjectCommand` (Application layer) — reasoning that, since the two shapes would be identical, a separate `CreateProjectRequest` type would just be duplicated ceremony. This was revisited before Phase 5 began: binding a controller directly to a MediatR command means the Api layer's HTTP contract *is* the Application layer's internal message type — any future change to either (e.g. the API adding a field the command doesn't need, or the command's shape changing for an internal reason) forces a change to both, and the layers are no longer independently versionable.

## Decision
The Api layer defines its own contracts (e.g. `CreateProjectRequest`, under `Portfolio.Api/Contracts/`) and maps them explicitly to Application commands via a named extension method (`ToCommand()`), never by constructing a command directly inside a controller action. Responses, by contrast, reuse Application's DTOs directly (e.g. `ProjectResponse`) — outbound coupling is lower-risk than inbound, and mapping both directions would double the ceremony for a currently-identical shape with no independent reason to diverge yet. If a response shape does need to diverge from its Application DTO in the future, a dedicated Api response contract gets introduced at that point, not preemptively.

`Contracts` (not `Requests`) was chosen as the folder name specifically because it's expected to grow beyond inbound requests — responses, pagination envelopes, `ProblemDetails` shapes, and upload contracts are all anticipated to live here eventually.

## Consequences
- The Api and Application layers can evolve independently — a command's internal shape can change without forcing an API contract-breaking change, and vice versa.
- Controllers stay thin: bind → map → send → return, with the mapping itself isolated in one well-named method per contract, not scattered inline.
- Slightly more ceremony than direct binding for what are, today, identical shapes — accepted as the cost of the independence, and consistent with how `ProjectResponse`'s own `ToResponse()` mapping (Phase 4) already established this pattern for Domain → Application.
