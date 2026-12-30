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

// jsdom doesn't implement IntersectionObserver at all. This is test
// infrastructure, not a weakening of any test — components using the real
// browser API (Reveal) need something to construct without throwing;
// individual tests still control when/whether it reports an intersection.
class MockIntersectionObserver implements IntersectionObserver {
  readonly root: Element | Document | null = null;
  readonly rootMargin: string = "";
  readonly thresholds: ReadonlyArray<number> = [];

  observe = () => {};
  unobserve = () => {};
  disconnect = () => {};
  takeRecords = (): IntersectionObserverEntry[] => [];
}

globalThis.IntersectionObserver = MockIntersectionObserver as unknown as typeof IntersectionObserver;
