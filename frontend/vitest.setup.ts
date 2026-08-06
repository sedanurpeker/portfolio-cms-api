import { afterEach } from "vitest";
import { cleanup } from "@testing-library/react";
import "@testing-library/jest-dom/vitest";

// Without Vitest's `globals: true` (deliberately off, in favor of explicit
// imports everywhere), React Testing Library's automatic cleanup-detection
// doesn't register itself — without this, DOM nodes from one test leak into
// the next test in the same file. Caught by actually running this batch's
// suite, not just reviewing it statically.
afterEach(() => {
  cleanup();
});
