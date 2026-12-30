import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import { act, render, screen } from "@testing-library/react";
import { Reveal } from "@/components/ui/Reveal";

type ObserverCallback = (entries: Array<Pick<IntersectionObserverEntry, "isIntersecting">>) => void;

let capturedCallback: ObserverCallback | null = null;
const observeMock = vi.fn();
const disconnectMock = vi.fn();

class ControllableIntersectionObserver {
  root = null;
  rootMargin = "";
  thresholds: ReadonlyArray<number> = [];

  constructor(callback: ObserverCallback) {
    capturedCallback = callback;
  }

  observe = observeMock;
  unobserve = vi.fn();
  disconnect = disconnectMock;
  takeRecords = (): IntersectionObserverEntry[] => [];
}

describe("Reveal", () => {
  const originalIntersectionObserver = globalThis.IntersectionObserver;

  beforeEach(() => {
    capturedCallback = null;
    observeMock.mockClear();
    disconnectMock.mockClear();
    globalThis.IntersectionObserver = ControllableIntersectionObserver as unknown as typeof IntersectionObserver;
  });

  afterEach(() => {
    globalThis.IntersectionObserver = originalIntersectionObserver;
  });

  it("always renders its children, regardless of visibility state", () => {
    render(
      <Reveal>
        <p>Card content</p>
      </Reveal>
    );

    expect(screen.getByText("Card content")).toBeInTheDocument();
  });

  it("starts without the is-visible class", () => {
    render(
      <Reveal>
        <p>Card content</p>
      </Reveal>
    );

    expect(screen.getByText("Card content").parentElement).not.toHaveClass("is-visible");
  });

  it("adds the is-visible class once it intersects", () => {
    render(
      <Reveal>
        <p>Card content</p>
      </Reveal>
    );

    expect(capturedCallback).not.toBeNull();
    act(() => {
      capturedCallback!([{ isIntersecting: true }]);
    });

    expect(screen.getByText("Card content").parentElement).toHaveClass("is-visible");
  });

  it("disconnects the observer after the first intersection", () => {
    render(
      <Reveal>
        <p>Card content</p>
      </Reveal>
    );

    act(() => {
      capturedCallback!([{ isIntersecting: true }]);
    });

    expect(disconnectMock).toHaveBeenCalledOnce();
  });

  it("does not toggle visibility or disconnect when the entry is not intersecting", () => {
    render(
      <Reveal>
        <p>Card content</p>
      </Reveal>
    );

    act(() => {
      capturedCallback!([{ isIntersecting: false }]);
    });

    expect(screen.getByText("Card content").parentElement).not.toHaveClass("is-visible");
    expect(disconnectMock).not.toHaveBeenCalled();
  });
});
