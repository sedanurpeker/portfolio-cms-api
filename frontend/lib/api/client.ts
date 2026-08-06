/**
 * Thrown for any non-2xx API response. Maps the backend's ProblemDetails shape
 * (see ADR 0007 / ExceptionHandlingMiddleware) into a typed error rather than
 * letting a raw Response or generic Error propagate to calling code.
 */
export class ApiError extends Error {
  constructor(
    public readonly status: number,
    public readonly title: string,
    public readonly detail?: string,
    public readonly errors?: Record<string, string[]>
  ) {
    super(detail ?? title);
    this.name = "ApiError";
  }
}

interface ProblemDetailsBody {
  status?: number;
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

// Server-only — no NEXT_PUBLIC_ prefix. Only Server Components fetch data this
// phase, so this value is never exposed to the browser bundle. If client-side
// fetching is ever needed later, a separate, deliberately-public variable gets
// added then — see the Phase 6 TDD, Section 14.
const API_BASE_URL = process.env.API_BASE_URL;

if (!API_BASE_URL) {
  // Fail fast at startup with a clear message, rather than a confusing error
  // deep inside the first fetch call that happens to run.
  throw new Error(
    "API_BASE_URL environment variable is not set. Copy .env.example to .env.local and fill in the real value."
  );
}

/**
 * cache: "no-store" is the global default for now, per the Phase 6 TDD's
 * revalidation decision (correctness over caching while the frontend is still
 * being built). Callers can override via `init` if a future call needs
 * different behavior.
 */
export async function apiFetch<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    cache: "no-store",
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...init?.headers,
    },
  });

  if (!response.ok) {
    let problem: ProblemDetailsBody = {};
    try {
      problem = await response.json();
    } catch {
      // Response body wasn't valid JSON (e.g. a non-API error page) — fall
      // back to a generic error using just the HTTP status below.
    }

    throw new ApiError(response.status, problem.title ?? response.statusText, problem.detail, problem.errors);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}
