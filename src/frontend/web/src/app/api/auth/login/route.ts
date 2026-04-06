import { NextResponse } from "next/server";
import { cookies } from "next/headers";
import { setAuthCookies } from "@/lib/auth-session";
import { getBackendApiUrl } from "@/lib/backend-url";

export async function POST(request: Request) {
  let body: { email?: string; password?: string };
  try {
    body = (await request.json()) as { email?: string; password?: string };
  } catch {
    return NextResponse.json({ message: "Некорректный JSON в запросе." }, { status: 400 });
  }

  if (!body.email || !body.password) {
    return NextResponse.json({ message: "Email and password are required." }, { status: 400 });
  }

  let response: Response;
  try {
    response = await fetch(`${getBackendApiUrl()}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ email: body.email, password: body.password }),
      cache: "no-store",
    });
  } catch {
    return NextResponse.json({ message: "Backend API недоступен." }, { status: 502 });
  }

  if (!response.ok) {
    return NextResponse.json({ message: "Неверный логин или пароль." }, { status: 401 });
  }

  const payload = (await response.json()) as {
    accessToken: string;
    refreshToken: string;
    expiresAtUtc: string;
    role: string;
    fullName: string;
  };

  const cookieStore = await cookies();
  const isSecureCookie = new URL(request.url).protocol === "https:";
  setAuthCookies(cookieStore as any, payload, isSecureCookie);

  return NextResponse.json({ role: payload.role, fullName: payload.fullName });
}
