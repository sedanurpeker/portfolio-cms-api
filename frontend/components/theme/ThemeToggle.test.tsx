import { describe, it, expect, vi } from "vitest";
import { render, screen, fireEvent } from "@testing-library/react";
import { ThemeToggle } from "@/components/theme/ThemeToggle";
import * as ThemeProviderModule from "@/components/theme/ThemeProvider";

vi.mock("@/components/theme/ThemeProvider", async () => {
  const actual = await vi.importActual<typeof ThemeProviderModule>("@/components/theme/ThemeProvider");
  return {
    ...actual,
    useTheme: vi.fn(),
  };
});

describe("ThemeToggle", () => {
  it("shows a label to switch to dark mode when currently light", () => {
    vi.mocked(ThemeProviderModule.useTheme).mockReturnValue({ theme: "light", toggleTheme: vi.fn() });

    render(<ThemeToggle />);

    expect(screen.getByRole("button", { name: "Switch to dark mode" })).toBeInTheDocument();
  });

  it("shows a label to switch to light mode when currently dark", () => {
    vi.mocked(ThemeProviderModule.useTheme).mockReturnValue({ theme: "dark", toggleTheme: vi.fn() });

    render(<ThemeToggle />);

    expect(screen.getByRole("button", { name: "Switch to light mode" })).toBeInTheDocument();
  });

  it("calls toggleTheme when clicked", () => {
    const toggleTheme = vi.fn();
    vi.mocked(ThemeProviderModule.useTheme).mockReturnValue({ theme: "light", toggleTheme });

    render(<ThemeToggle />);
    fireEvent.click(screen.getByRole("button"));

    expect(toggleTheme).toHaveBeenCalledOnce();
  });
});
