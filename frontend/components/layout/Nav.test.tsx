import { describe, it, expect } from "vitest";
import { render, screen } from "@testing-library/react";
import { Nav } from "@/components/layout/Nav";

describe("Nav", () => {
  it("renders a link to the homepage", () => {
    render(<Nav />);

    const homeLink = screen.getByRole("link", { name: "Personal Engineering Platform" });
    expect(homeLink).toHaveAttribute("href", "/");
  });

  it("renders a link to the projects page", () => {
    render(<Nav />);

    const projectsLink = screen.getByRole("link", { name: "Projects" });
    expect(projectsLink).toHaveAttribute("href", "/projects");
  });
});
