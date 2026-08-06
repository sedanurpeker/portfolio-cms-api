# Database Design

## Current State (Phase 5 complete)

The schema below is live — migrated, verified against both the native SQLEXPRESS profile and the containerized Docker profile, and actively read/written by the API's `Create`/`GetAll` endpoints.

All tables live in a dedicated `portfolio` schema rather than the default `dbo` (see ADR 0008's neighbor decisions — established from the first migration, since moving schemas after data exists would be a real migration, not a config change).

```sql
portfolio.Project
  Id            UNIQUEIDENTIFIER  PK
  Slug          NVARCHAR(200)     NOT NULL, UNIQUE
  Title         NVARCHAR(200)     NOT NULL
  Tagline       NVARCHAR(300)     NULL
  Description   NVARCHAR(MAX)     NULL
  CreatedAt     DATETIME2         NOT NULL, default GETUTCDATE(), ValueGeneratedOnAdd
```

Only this table exists — deliberately. Sprint 1's goal was proving the EF Core/migration pipeline with one entity before adding the rest; every additional entity follows an identical, already-proven pattern.

## Full Planned Schema (Later Sprints)

Documented in the approved PRD — `ProjectImage`, `Skill`, `SkillCategory`, `ProjectSkill`, `Experience`, `ContactMessage`, `AdminUser`, `SiteSettings`, `PageView`, `AuditLog`, `BlogPost`, `Tag`, `BlogPostTag` — each added to this document as its migration lands, not before.
