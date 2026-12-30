import { notFound } from "next/navigation";
import { getProjectBySlug } from "@/lib/api/projects";
import { ApiError } from "@/lib/api/client";

interface ProjectDetailPageProps {
  params: Promise<{ slug: string }>;
}

export default async function ProjectDetailPage({ params }: ProjectDetailPageProps) {
  const { slug } = await params;

  let project;
  try {
    project = await getProjectBySlug(slug);
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) {
      notFound();
    }
    // Any other error (network failure, 500) isn't this page's job to render —
    // let it propagate to the parent route segment's error.tsx boundary.
    throw error;
  }

  return (
    <main className="mx-auto max-w-3xl px-4 py-8">
      <h1 className="text-2xl font-bold">{project.title}</h1>
      {project.tagline && <p className="mt-2 text-muted-foreground">{project.tagline}</p>}
      {project.description && <p className="mt-4 whitespace-pre-line text-foreground">{project.description}</p>}
    </main>
  );
}
