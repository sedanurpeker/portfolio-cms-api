import type { ProjectResponse } from "@/lib/types/project";
import { ProjectCard } from "@/components/projects/ProjectCard";
import { ProjectListEmptyState } from "@/components/projects/ProjectListEmptyState";
import { Reveal } from "@/components/ui/Reveal";

interface ProjectListProps {
  projects: ProjectResponse[];
}

export function ProjectList({ projects }: ProjectListProps) {
  if (projects.length === 0) {
    return <ProjectListEmptyState />;
  }

  return (
    <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
      {projects.map((project) => (
        <Reveal key={project.id}>
          <ProjectCard project={project} />
        </Reveal>
      ))}
    </div>
  );
}
