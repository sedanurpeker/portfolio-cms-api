/**
 * Mirrors Portfolio.Application.Projects.Dtos.ProjectResponse exactly.
 * Field names are camelCase, matching ASP.NET Core's default JSON casing policy
 * for controller responses. Kept in sync manually — there's no shared codegen
 * between the C# and TypeScript sides yet; if this drifts from the backend's
 * actual shape, it'll surface as a runtime shape mismatch, not a compile error.
 */
export interface ProjectResponse {
  id: string;
  slug: string;
  title: string;
  tagline: string | null;
  description: string | null;
  createdAt: string;
}
