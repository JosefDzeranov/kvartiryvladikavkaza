import "server-only";

import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { ACCESS_TOKEN_COOKIE, REFRESH_TOKEN_COOKIE } from "./auth-cookies";
import { exchangeRefreshToken, setAuthCookies } from "./auth-session";

const REFRESH_SKEW_SECONDS = 30;

function decodeJwtExpiration(token: string): number | null {
  try {
    const parts = token.split(".");
    if (parts.length < 2) {
      return null;
    }

    const payload = parts[1];
    const base64 = payload.replace(/-/g, "+").replace(/_/g, "/");
    const padded = base64.padEnd(Math.ceil(base64.length / 4) * 4, "=");
    const json = Buffer.from(padded, "base64").toString("utf-8");
    const data = JSON.parse(json) as { exp?: number };

    return typeof data.exp === "number" ? data.exp : null;
  } catch {
    return null;
  }
}

function isTokenExpiringSoon(token: string): boolean {
  const exp = decodeJwtExpiration(token);
  if (!exp) {
    return true;
  }

  const now = Math.floor(Date.now() / 1000);
  return exp <= now + REFRESH_SKEW_SECONDS;
}

async function setCookiesIfPossible(payload: {
  accessToken: string;
  refreshToken: string;
  expiresAtUtc: string;
  role: string;
  fullName: string;
}): Promise<void> {
  try {
    const cookieStore = await cookies();
    const isSecureCookie = process.env.AUTH_COOKIE_SECURE === "true";
    setAuthCookies(cookieStore as any, payload, isSecureCookie);
  } catch {
    // Server components may not allow setting cookies; skip silently.
  }
}

export async function refreshAccessTokenIfPossible(): Promise<string | null> {
  const cookieStore = await cookies();
  const refreshToken = cookieStore.get(REFRESH_TOKEN_COOKIE)?.value;

  if (!refreshToken) {
    return null;
  }

  const payload = await exchangeRefreshToken(refreshToken);
  if (!payload) {
    return null;
  }

  await setCookiesIfPossible(payload);
  return payload.accessToken;
}

export async function getAccessToken(): Promise<string | null> {
  const cookieStore = await cookies();
  const token = cookieStore.get(ACCESS_TOKEN_COOKIE)?.value;

  if (!token) {
    return await refreshAccessTokenIfPossible();
  }

  if (isTokenExpiringSoon(token)) {
    const refreshed = await refreshAccessTokenIfPossible();
    if (refreshed) {
      return refreshed;
    }
  }

  return token;
}

export async function requireAccessToken(): Promise<string> {
  const token = await getAccessToken();
  if (!token) {
    redirect("/crm/login");
  }

  return token;
}
