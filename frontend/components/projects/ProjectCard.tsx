import Link from "next/link";
import type { ProjectResponse } from "@/lib/types/project";

interface ProjectCardProps {
  project: ProjectResponse;
}

export function ProjectCard({ project }: ProjectCardProps) {
  return (
    <article className="rounded-lg border border-border p-4">
      <h2 className="text-lg font-semibold">
        <Link
          href={`/projects/${project.slug}`}
          className="rounded hover:underline focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent"
        >
          {project.title}
        </Link>
      </h2>
      {project.tagline && <p className="text-sm text-muted-foreground">{project.tagline}</p>}
      {project.description && <p className="mt-2 text-sm text-foreground">{project.description}</p>}
    </article>
  );
}
