import { defineConfig, globalIgnores } from "eslint/config";
import nextVitals from "eslint-config-next/core-web-vitals";
import nextTypescript from "eslint-config-next/typescript";

// Next.js 16 removed the `next lint` command entirely, which previously shimmed
// support for the legacy .eslintrc.json format. eslint-config-next now ships
// flat-config exports directly (./core-web-vitals, ./typescript) — this file
// replaces .eslintrc.json's content exactly, translated to flat config syntax.
// Discovered via actually running `npm run lint` in this batch, not caught
// statically — next lint's absence produced a confusing "no such directory"
// error rather than an obvious "command not found."
const eslintConfig = defineConfig([
  ...nextVitals,
  ...nextTypescript,
  {
    rules: {
      "@typescript-eslint/no-explicit-any": "error",
      "@typescript-eslint/no-unused-vars": "error",
    },
  },
  globalIgnores([".next/**", "out/**", "build/**", "next-env.d.ts", "node_modules/**"]),
]);

export default eslintConfig;
