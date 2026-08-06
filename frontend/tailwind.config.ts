import type { Config } from "tailwindcss";

const config: Config = {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}"],
  darkMode: "class",
  theme: {
    extend: {
      // Design tokens (spacing/color/typography scale) are added when the
      // visual identity sprint begins — intentionally not defined yet.
    },
  },
  plugins: [],
};

export default config;
