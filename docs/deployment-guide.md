# Deployment Guide

## Current State

No hosting provider has been chosen yet (deliberate — see ADR 0005). This document will be filled in once a target is selected; the architecture itself does not need to change regardless of which is chosen, since the portable Docker profile is provider-agnostic.

## What Deployment Will Require (Any Provider)

1. A container registry to host the built `Portfolio.Api` image
2. A managed or containerized SQL Server instance reachable by the API container, with a **dedicated least-privilege SQL login** (not the `sa` account used for local Profile 2 convenience — this is a known simplification flagged for hardening before any real deployment, see Risks in the Sprint 1 TDD)
3. Environment variables for the connection string and any secrets, supplied via the provider's secret management (never baked into the image)
4. **CORS allowed origins** for the deployed frontend's real domain — `appsettings.Production.json`'s `Cors:AllowedOrigins` is an empty placeholder array; set the real value via the `Cors__AllowedOrigins__0` environment variable (ASP.NET Core's configuration binder maps `__N` suffixes to array indices — e.g. `Cors__AllowedOrigins__0=https://yourdomain.com`, `Cors__AllowedOrigins__1=https://www.yourdomain.com` for a second origin)
5. A frontend hosting target (e.g. Vercel, or served from the same container infrastructure as the API)

## To Be Completed

- Provider selection and rationale (will become its own ADR)
- CI/CD pipeline configuration (GitHub Actions build/test/deploy stages)
- DNS/HTTPS/custom domain setup
- Database migration strategy for production (how/when `dotnet ef database update` runs against a live database)
