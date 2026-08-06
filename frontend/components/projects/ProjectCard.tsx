import type { ProjectResponse } from "@/lib/types/project";

interface ProjectCardProps {
  project: ProjectResponse;
}

export function ProjectCard({ project }: ProjectCardProps) {
  return (
    <article className="rounded-lg border border-gray-200 p-4">
      <h2 className="text-lg font-semibold">{project.title}</h2>
      {project.tagline && <p className="text-sm text-gray-600">{project.tagline}</p>}
      {project.description && <p className="mt-2 text-sm text-gray-800">{project.description}</p>}
    </article>
  );
}
