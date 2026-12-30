import { describe, it, expect } from "vitest";
import { resolveTheme } from "@/lib/theme/resolveTheme";

describe("resolveTheme", () => {
  it("returns the stored value when it is a valid theme", () => {
    expect(resolveTheme("dark", false)).toBe("dark");
    expect(resolveTheme("light", true)).toBe("light");
  });

  it("falls back to the system preference when nothing is stored", () => {
    expect(resolveTheme(null, true)).toBe("dark");
    expect(resolveTheme(null, false)).toBe("light");
  });

  it("falls back to the system preference when the stored value is invalid", () => {
    expect(resolveTheme("not-a-theme", true)).toBe("dark");
    expect(resolveTheme("not-a-theme", false)).toBe("light");
  });
});
