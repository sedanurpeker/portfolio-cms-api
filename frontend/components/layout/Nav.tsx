import Link from "next/link";

export function Nav() {
  return (
    <nav className="border-b border-gray-200 px-4 py-3">
      <div className="mx-auto flex max-w-5xl items-center justify-between">
        <Link href="/" className="font-semibold">
          Personal Engineering Platform
        </Link>
        <Link href="/projects" className="text-sm text-gray-600 hover:text-gray-900">
          Projects
        </Link>
      </div>
    </nav>
  );
}
