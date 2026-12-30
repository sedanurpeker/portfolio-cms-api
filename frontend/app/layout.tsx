import type { Metadata } from "next";
import "./globals.css";
import { geistSans, geistMono } from "@/app/fonts";
import { themeScript } from "@/lib/theme/theme-script";
import { ThemeProvider } from "@/components/theme/ThemeProvider";
import { Nav } from "@/components/layout/Nav";
import { Footer } from "@/components/layout/Footer";

export const metadata: Metadata = {
  title: "Personal Engineering Platform",
  description: "Backend complete (Sprint 1). Frontend in progress.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    // suppressHydrationWarning is scoped to this element's own attributes only
    // (not its subtree) — it exists because the blocking script below adds a
    // .dark class before React hydrates, which the server's render couldn't
    // have known about. That's a legitimate, expected difference, not a bug
    // this suppression is hiding.
    <html lang="en" suppressHydrationWarning>
      <head>
        {/* Must run synchronously before paint to avoid a flash of the wrong
            theme — see the Phase 7 Batch 3 plan for why this can't be a
            regular React effect. */}
        <script dangerouslySetInnerHTML={{ __html: themeScript }} />
      </head>
      <body className={`${geistSans.variable} ${geistMono.variable} flex min-h-screen flex-col`}>
        <ThemeProvider>
          <Nav />
          <div className="flex-1">{children}</div>
          <Footer />
        </ThemeProvider>
      </body>
    </html>
  );
}
