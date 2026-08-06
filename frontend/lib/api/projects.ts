import { apiFetch } from "@/lib/api/client";
import type { ProjectResponse } from "@/lib/types/project";

export function getProjects(): Promise<ProjectResponse[]> {
  return apiFetch<ProjectResponse[]>("/api/v1/projects");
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
