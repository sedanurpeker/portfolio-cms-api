import { getProjects } from "@/lib/api/projects";
import { ProjectList } from "@/components/projects/ProjectList";

export default async function ProjectsPage() {
  const projects = await getProjects();

  return (
    <main className="mx-auto max-w-5xl px-4 py-8">
      <h1 className="mb-6 text-2xl font-bold">Projects</h1>
      <ProjectList projects={projects} />
    </main>
  );
}
