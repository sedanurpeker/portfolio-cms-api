import type { Config } from "tailwindcss";
import defaultTheme from "tailwindcss/defaultTheme";

const config: Config = {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}"],
  darkMode: "class",
  theme: {
    extend: {
      // Color tokens — Phase 7 Batch 1, values defined in app/globals.css.
      // hsl(var(--x) / <alpha-value>) lets Tailwind opacity modifiers work
      // (e.g. bg-accent/50) without a separate token per opacity level.
      colors: {
        background: "hsl(var(--background) / <alpha-value>)",
        foreground: "hsl(var(--foreground) / <alpha-value>)",
        muted: {
          DEFAULT: "hsl(var(--muted) / <alpha-value>)",
          foreground: "hsl(var(--muted-foreground) / <alpha-value>)",
        },
        border: "hsl(var(--border) / <alpha-value>)",
        accent: {
          DEFAULT: "hsl(var(--accent) / <alpha-value>)",
          foreground: "hsl(var(--accent-foreground) / <alpha-value>)",
        },
      },
      // Typography — Phase 7 Batch 2. CSS variables come from app/fonts.ts,
      // applied to <body> in app/layout.tsx. Tailwind's own default stacks
      // stay as fallbacks in case a custom font fails to load.
      fontFamily: {
        sans: ["var(--font-geist-sans)", ...defaultTheme.fontFamily.sans],
        mono: ["var(--font-geist-mono)", ...defaultTheme.fontFamily.mono],
      },
      // Spacing and border-radius scales are intentionally NOT overridden —
      // Tailwind's own defaults (4px base spacing unit; sm/md/lg/full radii)
      // already match what the PRD's Design System section specified, so
      // there's nothing to add here. Considered, not forgotten.
    },
  },
  plugins: [],
};

export default config;
