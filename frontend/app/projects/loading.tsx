export default function ProjectsLoading() {
  return (
    <main className="mx-auto max-w-5xl px-4 py-8">
      <h1 className="mb-6 text-2xl font-bold">Projects</h1>
      <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
        {[...Array(6).keys()].map((index) => (
          <div key={index} className="h-32 animate-pulse rounded-lg border border-gray-200 bg-gray-100" />
        ))}
      </div>
    </main>
  );
}
