import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";
import path from "node:path";

export default defineConfig({
  plugins: [react()],
  test: {
    environment: "jsdom",
    setupFiles: ["./vitest.setup.ts"],
    env: {
      // Required by lib/api/client.ts, which throws at module-load time if
      // unset. Test-only value, never a real API — set here so every test file
      // can use a normal static import instead of a dynamic-import workaround.
      API_BASE_URL: "https://api.test",
    },
  },
  resolve: {
    alias: {
      // Mirrors tsconfig.json's "@/*": ["./*"] — kept in sync manually since
      // Vitest (via Vite) doesn't read tsconfig path mappings automatically.
      "@": path.resolve(import.meta.dirname, "."),
    },
  },
});
