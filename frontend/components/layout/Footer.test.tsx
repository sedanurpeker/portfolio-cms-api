import { describe, it, expect } from "vitest";
import { render, screen } from "@testing-library/react";
import { Footer } from "@/components/layout/Footer";

describe("Footer", () => {
  it("renders a copyright line with the current year", () => {
    render(<Footer />);

    expect(screen.getByText(/© \d{4} Personal Engineering Platform\./)).toBeInTheDocument();
  });
});
