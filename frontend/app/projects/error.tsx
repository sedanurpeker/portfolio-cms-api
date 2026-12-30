"use client";

import { useEffect } from "react";

// Next.js requires error.tsx to be a Client Component — React error boundaries
// are structurally client-side. This is the one exception to "Server Components
// by default" in this batch, and it's Next.js's own convention, not a choice.
export default function ProjectsError({
  error,
  reset,
}: {
  error: Error & { digest?: string };
  reset: () => void;
}) {
  useEffect(() => {
    // Next.js's documented pattern: log to an error reporting service here once
    // one exists. Console logging for now — no error reporting service is wired
    // up yet, out of scope for Phase 6.
    console.error(error);
  }, [error]);

  return (
    <main className="mx-auto max-w-5xl px-4 py-8">
      <h1 className="mb-2 text-2xl font-bold">Something went wrong</h1>
      <p className="mb-4 text-sm text-muted-foreground">We couldn&apos;t load the projects. Please try again.</p>
      <button
        onClick={() => reset()}
        className="rounded border border-border px-4 py-2 text-sm transition-colors duration-150 hover:bg-muted focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent"
      >
        Try again
      </button>
    </main>
  );
}
