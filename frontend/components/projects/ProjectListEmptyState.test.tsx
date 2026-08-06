import { describe, it, expect } from "vitest";
import { render, screen } from "@testing-library/react";
import { ProjectListEmptyState } from "@/components/projects/ProjectListEmptyState";

describe("ProjectListEmptyState", () => {
  it("renders the empty-state message", () => {
    render(<ProjectListEmptyState />);

    expect(screen.getByText("No projects yet. Check back soon.")).toBeInTheDocument();
  });
});
