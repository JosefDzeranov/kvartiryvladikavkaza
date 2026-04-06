import type { Metadata } from "next";
import { Manrope, IBM_Plex_Mono } from "next/font/google";
import Link from "next/link";
import "./globals.css";

const manrope = Manrope({
  variable: "--font-manrope",
  subsets: ["latin", "cyrillic"],
});

const plexMono = IBM_Plex_Mono({
  variable: "--font-plex-mono",
  subsets: ["latin", "cyrillic"],
  weight: ["400", "500"],
});

export const metadata: Metadata = {
  title: "Квартиры Владикавказа",
  description: "CRM и портал недвижимости для агентства kvartiryvladikavkaza",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="ru" className={`${manrope.variable} ${plexMono.variable}`}>
      <body>
        <header className="site-header">
          <div className="container topbar">
            <Link href="/" className="brand">
              Квартиры Владикавказа
            </Link>
            <nav>
              <Link href="/catalog">Каталог</Link>
              <Link href="/crm">CRM</Link>
            </nav>
          </div>
        </header>
        <main className="container">{children}</main>
      </body>
    </html>
  );
}
