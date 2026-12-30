import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import { render, screen, fireEvent } from "@testing-library/react";
import { ThemeProvider, useTheme } from "@/components/theme/ThemeProvider";

function ThemeConsumer() {
  const { theme, toggleTheme } = useTheme();
  return (
    <div>
      <span data-testid="theme-value">{theme}</span>
      <button onClick={toggleTheme}>Toggle</button>
    </div>
  );
}

describe("ThemeProvider", () => {
  beforeEach(() => {
    document.documentElement.classList.remove("dark");
    localStorage.clear();
  });

  afterEach(() => {
    document.documentElement.classList.remove("dark");
    localStorage.clear();
  });

  it("initializes from the DOM class already set by the blocking script", async () => {
    document.documentElement.classList.add("dark");

    render(
      <ThemeProvider>
        <ThemeConsumer />
      </ThemeProvider>
    );

    expect(await screen.findByTestId("theme-value")).toHaveTextContent("dark");
  });

  it("toggles the theme, updates the DOM class, and persists to localStorage", async () => {
    render(
      <ThemeProvider>
        <ThemeConsumer />
      </ThemeProvider>
    );

    expect(await screen.findByTestId("theme-value")).toHaveTextContent("light");

    fireEvent.click(screen.getByText("Toggle"));

    expect(screen.getByTestId("theme-value")).toHaveTextContent("dark");
    expect(document.documentElement.classList.contains("dark")).toBe(true);
    expect(localStorage.getItem("theme")).toBe("dark");
  });
});

describe("useTheme", () => {
  it("throws when used outside a ThemeProvider", () => {
    // React logs its own error to the console for a thrown render — expected
    // here, suppressing just to keep test output clean.
    const consoleErrorSpy = vi.spyOn(console, "error").mockImplementation(() => {});

    expect(() => render(<ThemeConsumer />)).toThrow("useTheme must be used within a ThemeProvider");

    consoleErrorSpy.mockRestore();
  });
});
