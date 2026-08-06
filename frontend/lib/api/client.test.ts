import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import { apiFetch, ApiError } from "@/lib/api/client";

describe("apiFetch", () => {
  beforeEach(() => {
    vi.stubGlobal("fetch", vi.fn());
  });

  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it("returns parsed JSON on a successful response", async () => {
    vi.mocked(fetch).mockResolvedValueOnce(new Response(JSON.stringify({ hello: "world" }), { status: 200 }));

    const result = await apiFetch<{ hello: string }>("/test");

    expect(result).toEqual({ hello: "world" });
  });

  it("sends cache: no-store by default", async () => {
    vi.mocked(fetch).mockResolvedValueOnce(new Response("{}", { status: 200 }));

    await apiFetch("/test");

    expect(fetch).toHaveBeenCalledWith("https://api.test/test", expect.objectContaining({ cache: "no-store" }));
  });

  it("throws ApiError with the parsed ProblemDetails on a non-2xx response", async () => {
    vi.mocked(fetch).mockResolvedValueOnce(
      new Response(
        JSON.stringify({
          status: 400,
          title: "Validation Failed",
          errors: { title: ["Title is required."] },
        }),
        { status: 400 }
      )
    );

    await expect(apiFetch("/test")).rejects.toMatchObject({
      status: 400,
      title: "Validation Failed",
      errors: { title: ["Title is required."] },
    });
  });

  it("throws ApiError with a generic message when the error body isn't valid JSON", async () => {
    vi.mocked(fetch).mockResolvedValueOnce(
      new Response("not json", { status: 500, statusText: "Internal Server Error" })
    );

    await expect(apiFetch("/test")).rejects.toBeInstanceOf(ApiError);
  });

  it("returns undefined for a 204 No Content response", async () => {
    vi.mocked(fetch).mockResolvedValueOnce(new Response(null, { status: 204 }));

    const result = await apiFetch("/test");

    expect(result).toBeUndefined();
  });
});
