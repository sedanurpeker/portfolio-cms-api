import { describe, it, expect, vi } from "vitest";
import { render, screen } from "@testing-library/react";
import ProjectDetailPage from "@/app/projects/[slug]/page";
import { getProjectBySlug } from "@/lib/api/projects";
import { ApiError } from "@/lib/api/client";
import type { ProjectResponse } from "@/lib/types/project";

vi.mock("@/lib/api/projects", () => ({
  getProjectBySlug: vi.fn(),
}));

vi.mock("next/navigation", () => ({
  notFound: vi.fn(() => {
    // Real Next.js throws a special internal error recognized by its own
    // routing machinery. This test only needs to verify our page calls
    // notFound() at the right time, not re-implement Next's own internals.
    throw new Error("NEXT_NOT_FOUND");
  }),
}));

const sampleProject: ProjectResponse = {
  id: "1",
  slug: "sample-project",
  title: "Sample Project",
  tagline: "A tagline",
  description: "A description",
  createdAt: "2026-01-01T00:00:00Z",
};

describe("ProjectDetailPage", () => {
  it("renders the project when found", async () => {
    vi.mocked(getProjectBySlug).mockResolvedValueOnce(sampleProject);

    const jsx = await ProjectDetailPage({ params: Promise.resolve({ slug: "sample-project" }) });
    render(jsx);

    expect(screen.getByRole("heading", { name: "Sample Project" })).toBeInTheDocument();
    expect(screen.getByText("A tagline")).toBeInTheDocument();
    expect(screen.getByText("A description")).toBeInTheDocument();
  });

  it("calls notFound() when the API returns a 404", async () => {
    vi.mocked(getProjectBySlug).mockRejectedValueOnce(new ApiError(404, "Not Found"));

    await expect(ProjectDetailPage({ params: Promise.resolve({ slug: "missing" }) })).rejects.toThrow(
      "NEXT_NOT_FOUND"
    );
  });

  it("re-throws non-404 errors for the parent error boundary to handle", async () => {
    vi.mocked(getProjectBySlug).mockRejectedValueOnce(new ApiError(500, "Server Error"));

    await expect(ProjectDetailPage({ params: Promise.resolve({ slug: "sample-project" }) })).rejects.toThrow(
      "Server Error"
    );
  });
});
