export type Theme = "light" | "dark";

/**
 * Given a raw stored value (from localStorage, may be anything or null) and
 * whether the system prefers dark mode, resolves which theme should apply.
 * Priority: a valid stored override wins; otherwise falls back to system
 * preference; otherwise light.
 *
 * This mirrors — but cannot literally share code with — the raw blocking
 * script in lib/theme/theme-script.ts, which must be fully self-contained
 * since it runs before any of our bundled JavaScript (including this file)
 * has loaded. Keep both in sync manually if this logic ever changes.
 */
export function resolveTheme(storedValue: string | null, prefersDark: boolean): Theme {
  if (storedValue === "light" || storedValue === "dark") {
    return storedValue;
  }

  return prefersDark ? "dark" : "light";
}
