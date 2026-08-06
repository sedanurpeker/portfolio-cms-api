# Technical Design Document — Phase 6
## Next.js Frontend

**Status:** Draft for review — no code written yet.
**Depends on:** Sprint 1 baseline (`portfolio-baseline-v3-final-fix`), frozen except for genuine bug fixes.

---

# 0. Scope Re-Framing (see accompanying critical review)

Phase 6 targets what the backend actually supports today, not the full PRD vision:

**In scope:** frontend foundation (API client, types, environment config), `/projects` list page (real data), a minimal homepage, component/unit testing setup.

**Explicitly out of scope, deferred to later phases:** blog, admin panel, dashboard, GitHub activity integration, full visual identity/design system (Apple/Stripe/Linear-inspired theming — deferred the same way Sprint 1 deferred theming in Phase 1), authentication implementation (no backend auth exists), a true project detail page backed by a real endpoint (workaround proposed below, pending your input).

---

# 1. Overall Frontend Architecture

Next.js App Router, Server Components by default. A pragmatic layered structure — **not** a full Clean Architecture port. Mapping backend-style Domain/Application/Infrastructure layers onto a content-display frontend with no real business logic yet would be over-engineering; revisit only if the frontend grows genuine client-side logic beyond display and simple forms.

```
app/           → Routes. Thin — page-level composition only, analogous to Controllers.
lib/api/       → The only layer that knows fetch/HTTP/endpoint shapes exist. Analogous to Infrastructure.
lib/types/     → TypeScript types mirroring backend DTOs — the contract the frontend depends on.
components/    → Presentational UI, no direct API knowledge.
```

Dependency direction: `app/` depends on `lib/api/` and `components/`; `components/` never imports `lib/api/` directly (receives data as props) — this keeps presentational components testable in isolation without mocking fetch, the frontend's version of Application staying ignorant of Infrastructure.

---

# 2. Folder Structure

```
/frontend
  /app
    layout.tsx                  ← exists (Phase 1), minimal
    page.tsx                    ← homepage, minimal scope this phase
    /projects
      page.tsx                  ← Server Component, GET /api/v1/projects
      loading.tsx                ← skeleton, per PRD's animation guidelines
      error.tsx                  ← error boundary
    /(admin)                    ← empty route group, seam only — see Section 6
  /components
    /ui                          ← generic primitives, minimal — only what /projects actually needs
    /projects
      ProjectCard.tsx
      ProjectList.tsx
      ProjectListEmptyState.tsx
  /lib
    /api
      client.ts                  ← thin fetch wrapper, ApiError type
      projects.ts                ← getProjects(), createProject() (unused seam for future admin)
    /types
      project.ts                  ← mirrors ProjectResponse exactly
  /tests                          ← or colocated *.test.tsx, see Section 13
```

---

# 3. State Management Strategy

No global client state library. Server Components handle data fetching (Section 4); the only client state Phase 6 needs is local (`useState` for a future form's submit-in-progress flag, if any UI needs it). This reaffirms ADR 0004's existing decision rather than introducing anything new — Redux/Zustand/Jotai would be solving a problem this phase doesn't have. Revisit only when/if the admin panel (with genuinely complex client-side interaction) arrives.

---

# 4. Data Fetching Strategy

Server Components fetch directly via `lib/api/projects.ts`, using Next's extended `fetch`.

**Open decision, not resolved unilaterally:** caching/revalidation strategy for `/projects`.
- `cache: 'no-store'` — always fresh, simplest to reason about, no stale-data risk, costs a network round-trip on every request
- `next: { revalidate: 60 }` — served from cache for up to 60s, faster, but a just-created project might not appear immediately

Given there's no admin UI yet to create projects through the live site (creation currently only happens via Swagger/API directly), staleness risk is low either way. I'd lean toward `revalidate: 60` for the performance characteristic, but this is genuinely your call — flagging rather than deciding.

---

# 5. API Client Design

`lib/api/client.ts` — a generic `apiFetch<T>(path, options)`  helper: resolves the base URL from server-only environment config (Section 14), parses JSON, and on a non-2xx response, parses the body as `ProblemDetails` and throws a typed `ApiError` (`status`, `title`, `detail`, `errors?`) rather than letting a raw `Response` or generic `Error` propagate.

`lib/api/projects.ts` — one exported function per capability, mirroring the backend's own "interface expresses exactly what's needed" discipline (`IProjectRepository`'s pattern): `getProjects(): Promise<ProjectResponse[]>`. `createProject(...)` is defined as a seam for the future admin panel but is not called anywhere in Phase 6's actual UI — same "documented seam, not built stub" pattern the PRD already established for other future modules.

---

# 6. Authentication Flow (Future-Ready)

No backend auth exists (Phase 4/5's explicitly-tracked tech debt). Design a seam only, not an implementation:

- Route grouping: `app/(admin)/` exists as an empty group now, ready to hold protected routes once backend JWT auth lands — no actual routes inside it yet.
- `lib/auth/session.ts` — a placeholder `getSession(): Promise<Session | null>` that always returns `null` today. Its signature is designed now so nothing downstream needs to change shape when real auth arrives, only this function's implementation.
- No `middleware.ts` route protection yet — there's nothing to protect until `(admin)` has real routes.

---

# 7. Route Structure

| Route | Status this phase |
|---|---|
| `/` | Minimal homepage — hero text, link to `/projects`. **Not** the PRD's full 10-section vision. |
| `/projects` | Real, data-driven — the one genuine vertical slice this phase delivers. |
| `/projects/[slug]` | **Deferred**, pending your answer on the `GetBySlug` workaround (Section 0/17). |
| `/about`, `/contact`, `/blog` | Not built — no backend support exists for any of them. |
| `/(admin)/*` | Empty group, no routes — see Section 6. |

---

# 8. Component Organization

Pragmatic, not a premature design system: `components/ui` holds only what `/projects` actually needs (likely nothing beyond what Tailwind utilities handle inline, until real polish work begins); `components/projects` holds the three components listed in Section 2. No component library, no Storybook, no design tokens yet — consistent with deferring visual identity to a later phase.

---

# 9. Styling Approach

Tailwind (already scaffolded — v3.4.19 LTS, per Phase 1). No custom theme/design tokens yet — reaffirming Phase 1's original deferral of visual identity work. Phase 6's UI will be functional, not polished; the PRD's Apple/Stripe/Linear-inspired visual identity is real, planned work, but belongs in its own later phase (proposing this be called **Phase 7 — Design System**, mirroring how the backend kept structure and polish as separate concerns across its own phases).

---

# 10. Error Handling

- `app/projects/error.tsx` — catches unexpected failures (network error, 500) with a generic retry UI.
- `ApiError` (Section 5) is caught at the page level; a 4xx is distinguished from a 5xx for messaging purposes (e.g., "no projects yet" is not the same UI as "something went wrong").
- Form-level field error handling (mapping a `400`'s `errors` dictionary to per-field messages) is **not** built this phase — no forms exist yet in scope. Documented here as the future pattern: Zod schema mirroring `CreateProjectCommandValidator`'s rules, React Hook Form, field errors sourced from the same `ApiError.errors` shape the client already parses.

---

# 11. Loading States

`app/projects/loading.tsx` — a skeleton grid (not a spinner, per the PRD's already-approved animation guidelines: skeletons communicate content shape, spinners communicate nothing). Kept visually minimal this phase — real skeleton styling is Phase 7's concern once the design system exists.

---

# 12. Form Validation Strategy (Documented, Not Built This Phase)

No forms exist in Phase 6's actual scope. For when they do arrive (admin `Create` form, contact form): Zod schemas kept in sync with backend FluentValidation rules (matching field limits like `Project.TitleMaxLength` conceptually, even though the frontend can't literally import the backend's C# constants — worth a comment linking the two so they don't silently drift, similar to the backend's own established pattern of one source of truth per limit). React Hook Form for form state. This section exists to document direction, not to be implemented now.

---

# 13. Testing Strategy

**Recommendation: Vitest + React Testing Library**, not Jest — faster, native ESM support, better alignment with Next.js 16/React 19's toolchain. Flagging as a real choice rather than an unexamined default; Jest remains a reasonable alternative if you have a preference.

**Phase 6 test scope:**
- `lib/api/client.ts` / `projects.ts` — unit tests with `fetch` mocked, covering success, 4xx (mapped to `ApiError`), 5xx, network failure
- `ProjectCard`, `ProjectList`, `ProjectListEmptyState` — component tests (renders correctly, empty state renders when list is empty)
- `/projects` page — a light integration test if practical with Next's testing patterns, otherwise covered adequately by the component + client-layer tests below it

**Deferred:** Playwright E2E tests — genuinely more valuable once there's enough real UI/user flow to justify the setup cost, mirroring how `Portfolio.Api.Tests` itself arrived after the unit-test layers, not before.

---

# 14. Environment Configuration

`API_BASE_URL` (server-only, **no** `NEXT_PUBLIC_` prefix) — since only Server Components fetch data this phase, keeping it server-only means it's never shipped into the browser bundle, which is strictly more secure than defaulting to a public variable "just in case." If client-side fetching becomes necessary later (e.g., a future interactive admin panel), a separate, deliberately-public variable gets added then — not introduced speculatively now.

`.env.local` (gitignored, already covered by the existing root `.gitignore`) for local development; `.env.example` updated to document the new variable, following the same convention already established for the backend's own `.env.example`.

---

# 15. Deployment Strategy

Consistent with ADR 0005 (Docker-first portability). **Correction from an earlier draft of this document:** I had claimed the frontend's `Dockerfile` already exists from Phase 1 — verified during the scaffold review below that it does not; only the backend (`Portfolio.Api`) has one. Creating a frontend `Dockerfile` is deferred until the deployment target is actually decided (see the two options below) — building it now, before knowing whether the frontend deploys containerized or via a platform like Vercel, would be guessing at requirements it doesn't have yet. Two real options remain genuinely open, not resolved here: containerized alongside the API (same `docker-compose.yml`, same origin behind a reverse proxy — sidesteps CORS entirely) vs. deployed separately (e.g., Vercel, natural fit for Next.js, but requires CORS regardless of the classification question raised in the critical review). This connects directly back to the CORS decision — worth deciding both together rather than the frontend's deployment target being decided in isolation later.

---

# 16. Risks and Trade-offs

| Risk | Mitigation / Status |
|---|---|
| CORS completely unconfigured | Blocks all browser-based API access regardless of frontend quality — needs your classification decision before Batch 1 |
| No `GetBySlug` endpoint | Project detail page either uses a client-side workaround (Section 17) or is deferred until backend adds the endpoint |
| PRD vision vs. actual backend capability mismatch | Resolved by this document's Section 0 re-scoping — flagging here so it's visible as a risk, not just a decision buried in a preamble |
| Revalidation strategy unresolved | Low actual risk at current scale (no live creation UI yet); needs a decision before Batch 3, not before Batch 1 |
| No auth yet | Admin/CMS UI genuinely cannot be built until backend auth exists — not a Phase 6 problem, just a hard dependency worth restating |

---

# 17. Sprint Breakdown

**Batch 0 (pending your CORS classification decision) — CORS configuration**
If classified as a genuine bug fix: add `AddCors`/`UseCors` to `Program.cs`, scoped to the frontend's dev origin (`http://localhost:3000`) and whatever the eventual deployed origin is via configuration, not a wildcard. Smallest possible change, single file, existing test suite re-run to confirm nothing else breaks.

**Batch 1 — Frontend foundation**
`lib/types/project.ts`, `lib/api/client.ts` (with `ApiError`), `lib/api/projects.ts` (`getProjects`, seam `createProject`), environment config (`API_BASE_URL`, `.env.local`, `.env.example`). No UI yet — this batch is purely the data layer, verified via unit tests against a mocked `fetch`.

**Batch 2 — `/projects` page**
`ProjectCard`, `ProjectList`, `ProjectListEmptyState` components; `app/projects/page.tsx` (Server Component); `loading.tsx`; `error.tsx`. Verified against the real running API (both dev profiles, once CORS is resolved).

**Batch 3 — Testing**
Vitest + React Testing Library setup; tests for Batch 1's API client and Batch 2's components, per Section 13's scope.

**Batch 4 — Minimal homepage**
`app/page.tsx` — hero text, link to `/projects`, minimal nav/footer. Deliberately small; full homepage work is Phase 7+.

**Batch 5 — Decision-dependent: project detail**
Only if you confirm the `GetBySlug` workaround (client-side lookup: fetch the full list already cached from `/projects`, find by slug, 404 via `notFound()` if absent). If you'd rather wait for a real backend endpoint, this batch is dropped from Phase 6 entirely and revisited alongside whichever backend phase adds it.

---

# Decisions Needed From You Before Batch 0/1

1. **CORS** — genuine bug fix (proceed as Batch 0) or a backend change requiring separate approval?
2. **Revalidation strategy** — `no-store` vs. `revalidate: 60` (or another interval)?
3. **Testing tool** — Vitest (recommended) or Jest?
4. **Project detail page** — client-side slug-lookup workaround (Batch 5) or defer entirely until a real `GetBySlug` endpoint exists?
5. **Scope re-framing (Section 0)** — do you agree Phase 6 should target only what the backend supports, with the PRD's fuller vision explicitly deferred to later phases?
