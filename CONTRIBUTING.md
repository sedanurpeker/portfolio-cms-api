# Contributing

This is a solo personal project, so this document mainly exists to make the repository self-explanatory to any reviewer — recruiter, interviewer, or otherwise — rather than to solicit outside contributions.

## Branching

Trunk-based development. `main` is protected and always deployable.

- `feature/*` — new functionality
- `fix/*` — bug fixes
- `chore/*` — tooling, dependencies, non-functional changes
- `docs/*` — documentation-only changes

## Commits

[Conventional Commits](https://www.conventionalcommits.org/), enforced via a commit-msg hook:

```
feat: add project creation endpoint
fix: handle slug collision on project creation
docs: update API overview for GetProjects
chore: bump EF Core to 9.0.1
```

## Pull Requests

Every change goes through a PR, even solo — this preserves a reviewable history and enforces a self-review pass before merge. PRs are squash-merged into `main`.

## Code Style

See [`docs/coding-standards.md`](./docs/coding-standards.md). Enforced automatically via `.editorconfig`, Roslyn analyzers (backend), and ESLint/Prettier (frontend) — style discussions shouldn't happen in review, tooling settles them.
