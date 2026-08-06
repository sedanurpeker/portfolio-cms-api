# ADR 0004: Next.js (App Router) for the Frontend

## Status
Accepted

## Context
The public site needs strong SEO (recruiters and search engines both need to find and index it well) and fast perceived performance, while the admin panel needs a rich, interactive client experience. A single frontend framework needs to serve both reasonably.

## Decision
Use Next.js with the App Router. Public pages default to Server Components (SSR/static generation, best for SEO and initial load), while admin/interactive areas use Client Components where needed.

## Consequences
- Server Components mean no client-side data-fetching library is needed for most public pages — reduces frontend complexity for this project's actual needs.
- App Router's routing conventions map cleanly onto the site's page map from the PRD.
- Requires care to keep Server/Client Component boundaries intentional rather than accidental, since mixing them carelessly is a common Next.js pitfall.
