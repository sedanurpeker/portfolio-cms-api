# ADR 0001: Use Clean Architecture for the Backend

## Status
Accepted

## Context
The backend needs to be understandable, testable, and demonstrate real architectural judgment — this project's explicit purpose is to prove software architecture ability, not just deliver working endpoints.

## Decision
Structure the backend as four projects — Domain, Application, Infrastructure, Api — with dependencies pointing strictly inward. Domain has zero outward dependencies; Infrastructure implements interfaces defined in Application; Api is a thin composition root and HTTP boundary.

## Consequences
- Business logic (Application/Domain) is testable without a database or web server.
- Swapping infrastructure (e.g. MSSQL → another provider) requires no change to Application/Domain.
- More project-file ceremony than a single-project API — an accepted, deliberate cost for a project whose purpose includes demonstrating this pattern.
