import { describe, it, expect } from "vitest";
import { render, screen } from "@testing-library/react";
import { Nav } from "@/components/layout/Nav";
import { ThemeProvider } from "@/components/theme/ThemeProvider";

// Nav renders ThemeToggle, which calls useTheme() — every render here needs
// a ThemeProvider ancestor or that hook throws.
function renderNav() {
  return render(
    <ThemeProvider>
      <Nav />
    </ThemeProvider>
  );
}

describe("Nav", () => {
  it("renders a link to the homepage", () => {
    renderNav();

    const homeLink = screen.getByRole("link", { name: "Personal Engineering Platform" });
    expect(homeLink).toHaveAttribute("href", "/");
  });

  it("renders a link to the projects page", () => {
    renderNav();

    const projectsLink = screen.getByRole("link", { name: "Projects" });
    expect(projectsLink).toHaveAttribute("href", "/projects");
  });

  it("renders the theme toggle", () => {
    renderNav();

    expect(screen.getByRole("button", { name: /switch to (dark|light) mode/i })).toBeInTheDocument();
  });
});
