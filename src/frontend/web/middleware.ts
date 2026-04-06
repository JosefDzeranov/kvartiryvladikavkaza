import { NextResponse } from "next/server";
import type { NextRequest } from "next/server";
import { ACCESS_TOKEN_COOKIE, REFRESH_TOKEN_COOKIE } from "@/lib/auth-cookies";

export function middleware(request: NextRequest) {
  const { pathname } = request.nextUrl;
  const hasAccessToken = Boolean(request.cookies.get(ACCESS_TOKEN_COOKIE)?.value);
  const hasRefreshToken = Boolean(request.cookies.get(REFRESH_TOKEN_COOKIE)?.value);

  if (pathname.startsWith("/crm/login")) {
    if (hasAccessToken || hasRefreshToken) {
      return NextResponse.redirect(new URL("/crm", request.url));
    }

    return NextResponse.next();
  }

  if (pathname.startsWith("/crm") && !hasAccessToken && !hasRefreshToken) {
    return NextResponse.redirect(new URL("/crm/login", request.url));
  }

  return NextResponse.next();
}

export const config = {
  matcher: ["/crm/:path*"],
};
