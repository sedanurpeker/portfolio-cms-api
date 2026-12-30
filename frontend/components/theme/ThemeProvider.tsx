"use client";

import { createContext, useContext, useSyncExternalStore, type ReactNode } from "react";
import type { Theme } from "@/lib/theme/resolveTheme";

interface ThemeContextValue {
  theme: Theme;
  toggleTheme: () => void;
}

const ThemeContext = createContext<ThemeContextValue | undefined>(undefined);

const STORAGE_KEY = "theme";

/**
 * The DOM's .dark class (set by the blocking script before React even
 * mounts) is the external source of truth this store synchronizes with.
 * useSyncExternalStore rather than useState+useEffect — this is exactly the
 * case that hook exists for: reading a value React doesn't own, with a
 * principled SSR story via getServerSnapshot, instead of an effect racing to
 * correct an assumed initial value after mount (which is what triggered
 * ESLint's react-hooks/set-state-in-effect rule on the previous version).
 * This is the standard subscribe/notify shape from React's own docs for
 * building a minimal external store — nothing exotic.
 */
type ThemeListener = () => void;
let themeListeners: ThemeListener[] = [];

function subscribeToThemeChanges(listener: ThemeListener): () => void {
  themeListeners = [...themeListeners, listener];
  return () => {
    themeListeners = themeListeners.filter((existing) => existing !== listener);
  };
}

function notifyThemeListeners(): void {
  themeListeners.forEach((listener) => listener());
}

function getThemeSnapshot(): Theme {
  return document.documentElement.classList.contains("dark") ? "dark" : "light";
}

function getServerThemeSnapshot(): Theme {
  // The server always assumes light — it has no way to know the real
  // preference. The blocking script (app/layout.tsx) has already corrected
  // the *visual* theme before paint; this only affects what this hook
  // reports until the client takes over on mount.
  return "light";
}

export function ThemeProvider({ children }: { children: ReactNode }) {
  const theme = useSyncExternalStore(subscribeToThemeChanges, getThemeSnapshot, getServerThemeSnapshot);

  const toggleTheme = () => {
    const next: Theme = theme === "dark" ? "light" : "dark";
    document.documentElement.classList.toggle("dark", next === "dark");
    notifyThemeListeners();

    try {
      localStorage.setItem(STORAGE_KEY, next);
    } catch {
      // localStorage inaccessible — theme still applies for this session via
      // the DOM class, it just won't persist across visits.
    }
  };

  return <ThemeContext.Provider value={{ theme, toggleTheme }}>{children}</ThemeContext.Provider>;
}

export function useTheme(): ThemeContextValue {
  const context = useContext(ThemeContext);

  if (!context) {
    throw new Error("useTheme must be used within a ThemeProvider");
  }

  return context;
}
