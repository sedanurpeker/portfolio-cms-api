import { describe, it, expect } from "vitest";
import { render, screen } from "@testing-library/react";
import { ProjectCard } from "@/components/projects/ProjectCard";
import type { ProjectResponse } from "@/lib/types/project";

const baseProject: ProjectResponse = {
  id: "1",
  slug: "my-project",
  title: "My Project",
  tagline: null,
  description: null,
  createdAt: "2026-01-01T00:00:00Z",
};

describe("ProjectCard", () => {
  it("renders the title", () => {
    render(<ProjectCard project={baseProject} />);

    expect(screen.getByText("My Project")).toBeInTheDocument();
  });

  it("renders the tagline when present", () => {
    render(<ProjectCard project={{ ...baseProject, tagline: "A tagline" }} />);

    expect(screen.getByText("A tagline")).toBeInTheDocument();
  });

  it("does not render a tagline when it is null", () => {
    render(<ProjectCard project={baseProject} />);

    expect(screen.queryByText("A tagline")).not.toBeInTheDocument();
  });

  it("renders the description when present", () => {
    render(<ProjectCard project={{ ...baseProject, description: "A description" }} />);

    expect(screen.getByText("A description")).toBeInTheDocument();
  });

  it("links the title to the project's detail page", () => {
    render(<ProjectCard project={baseProject} />);

    expect(screen.getByRole("link", { name: "My Project" })).toHaveAttribute("href", "/projects/my-project");
  });
});
