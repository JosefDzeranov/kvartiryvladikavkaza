import { NextResponse } from "next/server";
import { cookies } from "next/headers";
import { ACCESS_TOKEN_COOKIE, REFRESH_TOKEN_COOKIE } from "@/lib/auth-cookies";
import { exchangeRefreshToken, setAuthCookies } from "@/lib/auth-session";

export async function POST(request: Request) {
  const cookieStore = await cookies();
  const refreshToken = cookieStore.get(REFRESH_TOKEN_COOKIE)?.value;

  if (!refreshToken) {
    return NextResponse.json({ message: "Refresh token is missing." }, { status: 401 });
  }

  const payload = await exchangeRefreshToken(refreshToken);
  if (!payload) {
    cookieStore.delete(ACCESS_TOKEN_COOKIE);
    cookieStore.delete(REFRESH_TOKEN_COOKIE);
    return NextResponse.json({ message: "Refresh token is invalid or expired." }, { status: 401 });
  }

  const isSecureCookie = new URL(request.url).protocol === "https:";
  setAuthCookies(cookieStore as any, payload, isSecureCookie);

  return NextResponse.json({ role: payload.role, fullName: payload.fullName });
}
