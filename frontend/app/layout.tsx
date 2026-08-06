import type { Metadata } from "next";
import "./globals.css";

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
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
