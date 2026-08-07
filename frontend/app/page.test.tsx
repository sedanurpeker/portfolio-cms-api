import { describe, it, expect } from "vitest";
import { render, screen } from "@testing-library/react";
import HomePage from "@/app/page";

describe("HomePage", () => {
  it("renders the main heading", () => {
    render(<HomePage />);

    expect(screen.getByRole("heading", { name: "Personal Engineering Platform" })).toBeInTheDocument();
  });

  it("renders a link to the projects page", () => {
    render(<HomePage />);

    const projectsLink = screen.getByRole("link", { name: "View Projects" });
    expect(projectsLink).toHaveAttribute("href", "/projects");
  });
});
