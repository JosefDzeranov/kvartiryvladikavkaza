import "server-only";

import { getBackendApiUrl } from "./backend-url";

export interface AuthTokenPayload {
  accessToken: string;
  refreshToken: string;
  expiresAtUtc: string;
  role: string;
  fullName: string;
}

export async function exchangeRefreshToken(refreshToken: string): Promise<AuthTokenPayload | null> {
  try {
    const response = await fetch(`${getBackendApiUrl()}/api/auth/refresh`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ refreshToken }),
      cache: "no-store",
    });

    if (!response.ok) {
      return null;
    }

    return (await response.json()) as AuthTokenPayload;
  } catch {
    return null;
  }
}

export async function revokeRefreshToken(refreshToken: string): Promise<void> {
  try {
    await fetch(`${getBackendApiUrl()}/api/auth/logout`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ refreshToken }),
      cache: "no-store",
    });
  } catch {
    // Intentionally ignore network errors during logout cleanup.
  }
}

export function setAuthCookies(
  cookieStore: {
    set: (...args: unknown[]) => unknown;
  },
  payload: AuthTokenPayload,
  isSecureCookie: boolean,
): void {
  cookieStore.set("kvk_access_token", payload.accessToken, {
    httpOnly: true,
    secure: isSecureCookie,
    sameSite: "lax",
    path: "/",
    maxAge: 60 * 60,
  });

  cookieStore.set("kvk_refresh_token", payload.refreshToken, {
    httpOnly: true,
    secure: isSecureCookie,
    sameSite: "lax",
    path: "/",
    maxAge: 60 * 60 * 24 * 14,
  });
}
