# ADR 0005: Docker-First for Portability

## Status
Accepted

## Context
The hosting destination for this project isn't decided yet, and may change over its lifetime (Azure, a VPS, another cloud provider). The architecture should not assume a specific host.

## Decision
Containerize the API (and, for the portable profile, the database) via Docker and Docker Compose from Sprint 1 onward, rather than deferring containerization until a hosting decision is made.

## Consequences
- The same container image can be deployed to Azure App Service, a VPS, Railway, or any other Docker-compatible host without rework.
- A local "portable profile" (`docker-compose up`) exists alongside a faster native development profile — see ADR 0003 and the Sprint 1 TDD for how these coexist without conflict.
- Slightly more upfront setup (Dockerfiles, Compose config) than deferring this decision — accepted because retrofitting containerization later is more expensive than building it in from the start.
