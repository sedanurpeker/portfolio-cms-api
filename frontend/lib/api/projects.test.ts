import { describe, it, expect, vi } from "vitest";
import { getProjects, getProjectBySlug, createProject } from "@/lib/api/projects";
import { apiFetch } from "@/lib/api/client";
import type { ProjectResponse } from "@/lib/types/project";

vi.mock("@/lib/api/client", () => ({
  apiFetch: vi.fn(),
}));

const sampleProject: ProjectResponse = {
  id: "1",
  slug: "sample-project",
  title: "Sample Project",
  tagline: null,
  description: null,
  createdAt: "2026-01-01T00:00:00Z",
};

describe("getProjects", () => {
  it("calls apiFetch with the correct path", async () => {
    vi.mocked(apiFetch).mockResolvedValueOnce([]);

    await getProjects();

    expect(apiFetch).toHaveBeenCalledWith("/api/v1/projects");
  });

  it("returns whatever apiFetch resolves with", async () => {
    vi.mocked(apiFetch).mockResolvedValueOnce([sampleProject]);

    const result = await getProjects();

    expect(result).toEqual([sampleProject]);
  });
});

describe("getProjectBySlug", () => {
  it("calls apiFetch with the correct path", async () => {
    vi.mocked(apiFetch).mockResolvedValueOnce(sampleProject);

    await getProjectBySlug("sample-project");

    expect(apiFetch).toHaveBeenCalledWith("/api/v1/projects/sample-project");
  });

  it("URL-encodes the slug", async () => {
    vi.mocked(apiFetch).mockResolvedValueOnce(sampleProject);

    await getProjectBySlug("a slug/with special?chars");

    expect(apiFetch).toHaveBeenCalledWith("/api/v1/projects/a%20slug%2Fwith%20special%3Fchars");
  });

  it("returns whatever apiFetch resolves with", async () => {
    vi.mocked(apiFetch).mockResolvedValueOnce(sampleProject);

    const result = await getProjectBySlug("sample-project");

    expect(result).toEqual(sampleProject);
  });
});

describe("createProject", () => {
  it("calls apiFetch with POST and a JSON-encoded body", async () => {
    vi.mocked(apiFetch).mockResolvedValueOnce(sampleProject);

    const result = await createProject({ title: "Sample Project" });

    expect(apiFetch).toHaveBeenCalledWith("/api/v1/projects", {
      method: "POST",
      body: JSON.stringify({ title: "Sample Project" }),
    });
    expect(result).toEqual(sampleProject);
  });
});
