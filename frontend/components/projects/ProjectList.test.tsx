import { describe, it, expect } from "vitest";
import { render, screen } from "@testing-library/react";
import { ProjectList } from "@/components/projects/ProjectList";
import type { ProjectResponse } from "@/lib/types/project";

const projects: ProjectResponse[] = [
  {
    id: "1",
    slug: "first-project",
    title: "First Project",
    tagline: null,
    description: null,
    createdAt: "2026-01-01T00:00:00Z",
  },
  {
    id: "2",
    slug: "second-project",
    title: "Second Project",
    tagline: null,
    description: null,
    createdAt: "2026-01-02T00:00:00Z",
  },
];

describe("ProjectList", () => {
  it("renders a card for each project", () => {
    render(<ProjectList projects={projects} />);

    expect(screen.getByText("First Project")).toBeInTheDocument();
    expect(screen.getByText("Second Project")).toBeInTheDocument();
  });

  it("renders the empty state when there are no projects", () => {
    render(<ProjectList projects={[]} />);

    expect(screen.getByText("No projects yet. Check back soon.")).toBeInTheDocument();
  });
});
