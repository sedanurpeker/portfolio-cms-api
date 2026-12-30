import Link from "next/link";
import { ThemeToggle } from "@/components/theme/ThemeToggle";

export function Nav() {
  return (
    <nav className="border-b border-border px-4 py-3">
      <div className="mx-auto flex max-w-5xl items-center justify-between">
        <Link
          href="/"
          className="rounded font-semibold focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent"
        >
          Personal Engineering Platform
        </Link>
        <div className="flex items-center gap-4">
          <Link
            href="/projects"
            className="rounded text-sm text-muted-foreground transition-colors duration-150 hover:text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent"
          >
            Projects
          </Link>
          <ThemeToggle />
        </div>
      </div>
    </nav>
  );
}
