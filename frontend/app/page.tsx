import Link from "next/link";

export default function HomePage() {
  return (
    <main className="mx-auto max-w-5xl px-4 py-16 text-center">
      <h1 className="text-3xl font-bold">Personal Engineering Platform</h1>
      <p className="mt-4 text-muted-foreground">
        A production-grade personal platform demonstrating full-stack software engineering.
      </p>
      <Link
        href="/projects"
        className="mt-8 inline-block rounded bg-accent px-6 py-2 text-sm font-medium text-accent-foreground transition-colors duration-150 hover:bg-accent/90 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent"
      >
        View Projects
      </Link>
    </main>
  );
}
