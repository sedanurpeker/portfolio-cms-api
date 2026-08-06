# Coding Standards

## Naming Conventions

**C#:** PascalCase for types/methods/properties, camelCase for locals/parameters, `I`-prefix for interfaces, `Async` suffix for async methods.

**TypeScript:** PascalCase for components/types, camelCase for functions/variables, no `I`-prefix on interfaces.

**Folders:** kebab-case for frontend route folders, PascalCase for backend feature folders (matching the entity/aggregate name).

**Namespaces:** mirror folder structure exactly — no namespace ever diverges from its physical path.

**DTOs:** `{Verb}{Entity}Request` for inbound, `{Entity}Response` for outbound. Requests are Api-layer contracts, explicitly mapped to Application commands via a `ToCommand()` extension method — see ADR 0009 for why these stay separate types.

**Entities:** singular nouns (`Project`, not `Projects`).

**API routes:** plural resource nouns, kebab-case for multi-word resources.

## Git

**Commits:** [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `test:`), enforced via commit-msg hook.

**Branches:** `feature/*`, `fix/*`, `chore/*`, `docs/*`, off a protected `main`. PRs required even solo; squash-merge.

## Code Quality Gates

**Backend:** `Nullable` enabled, `TreatWarningsAsErrors` enabled from Sprint 1 onward, `.editorconfig` enforced, built-in Roslyn analyzers at recommended severity.

**Frontend:** ESLint (`next/core-web-vitals` + strict TypeScript rules) and Prettier, enforced via pre-commit hook (Husky + lint-staged).

## Error Handling

Domain/Application code throws typed exceptions (`DomainException`, `ValidationException`, `NotFoundException`, `ConflictException`) — never bare `Exception`. A single `ExceptionHandlingMiddleware` maps these to consistent `application/problem+json` responses:

- `ValidationException` → `400`
- `NotFoundException` → `404`
- `ConflictException` → `409` — a use case can't complete due to a conflict with existing data (e.g. slug-generation exhaustion); the entity itself would be valid, it just conflicts with what already exists
- `DomainException` → `422` — an entity's own invariant is violated
- anything unrecognized → `500`

See the Sprint 1 TDD's Error Handling Strategy for the full mapping table and rationale, and ADR 0007 for why these four types exist as separate concepts rather than a single generic exception.

## Logging

Serilog, structured logging only (no string concatenation). Information for normal flow, Warning for expected-but-notable conditions (validation failures, not-found), Error only for genuinely unexpected exceptions. See the Sprint 1 TDD's Logging Strategy for full detail.
