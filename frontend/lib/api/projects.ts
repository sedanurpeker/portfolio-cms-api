import { apiFetch } from "@/lib/api/client";
import type { ProjectResponse } from "@/lib/types/project";

export function getProjects(): Promise<ProjectResponse[]> {
  return apiFetch<ProjectResponse[]>("/api/v1/projects");
}

/**
 * Powers app/projects/[slug]/page.tsx. A 404 from the API surfaces as an
 * ApiError with status 404 — the caller is responsible for mapping that to
 * Next's notFound(), not this function (keeps this module free of any
 * Next.js-specific concerns).
 */
export function getProjectBySlug(slug: string): Promise<ProjectResponse> {
  return apiFetch<ProjectResponse>(`/api/v1/projects/${encodeURIComponent(slug)}`);
}

/**
 * Mirrors the backend's CreateProjectRequest contract (Portfolio.Api.Contracts.Projects).
 */
export interface CreateProjectRequest {
  title: string;
  tagline?: string | null;
  description?: string | null;
}

/**
 * Seam for the future admin panel — not called anywhere in Phase 6's actual UI.
 * Defined now so this module's shape doesn't need to change later, only where
 * it's used from. Same "documented seam, not a built stub" pattern the PRD
 * already established for other future modules.
 */
export function createProject(request: CreateProjectRequest): Promise<ProjectResponse> {
  return apiFetch<ProjectResponse>("/api/v1/projects", {
    method: "POST",
    body: JSON.stringify(request),
  });
}
