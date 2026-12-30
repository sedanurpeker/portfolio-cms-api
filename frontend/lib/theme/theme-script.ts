/**
 * Runs synchronously in <head>, before hydration and before paint, to avoid
 * a flash of the wrong theme. Must be fully self-contained — it executes
 * before any of our bundled JavaScript has loaded, so it cannot import
 * resolveTheme.ts or anything else. This is a deliberate, minimal
 * duplication of that file's logic; keep both in sync manually if the
 * resolution priority (stored > system > light) ever changes.
 *
 * Defined as a real function (then stringified below) rather than a hand-typed
 * string, purely for readability — it still can't share code with the rest
 * of the app once stringified.
 */
function setInitialTheme(): void {
  try {
    const stored = localStorage.getItem("theme");
    const prefersDark = window.matchMedia("(prefers-color-scheme: dark)").matches;
    const theme = stored === "light" || stored === "dark" ? stored : prefersDark ? "dark" : "light";

    if (theme === "dark") {
      document.documentElement.classList.add("dark");
    }
  } catch {
    // localStorage or matchMedia inaccessible (privacy mode, older browser,
    // etc.) — fail silently and stay on the light default rather than break
    // the page.
  }
}

export const themeScript = `(${setInitialTheme.toString()})();`;
