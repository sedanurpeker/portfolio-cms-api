"use client";

import { useEffect, useRef, useState, type ReactNode } from "react";

interface RevealProps {
  children: ReactNode;
}

/**
 * Reveals its children once, the first time they scroll into view, then
 * disconnects its observer — not a repeating show/hide on scroll direction,
 * which would read as distracting rather than purposeful.
 *
 * Reduced-motion is enforced entirely in CSS (see the .reveal rules in
 * app/globals.css), not here — this component's own behavior (observe once,
 * toggle a class) is identical regardless of the user's motion preference.
 * That split is deliberate: CSS owns motion policy, this component only
 * owns state, so the reduced-motion guarantee doesn't depend on this
 * component doing anything differently.
 */
export function Reveal({ children }: RevealProps) {
  const ref = useRef<HTMLDivElement>(null);
  const [isVisible, setIsVisible] = useState(false);

  useEffect(() => {
    const node = ref.current;
    if (!node) {
      return;
    }

    const observer = new IntersectionObserver(
      ([entry]) => {
        if (entry?.isIntersecting) {
          setIsVisible(true);
          observer.disconnect();
        }
      },
      { threshold: 0.1 }
    );

    observer.observe(node);

    return () => observer.disconnect();
  }, []);

  return (
    <div ref={ref} className={`reveal ${isVisible ? "is-visible" : ""}`}>
      {children}
    </div>
  );
}
