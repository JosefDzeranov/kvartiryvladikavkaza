import "server-only";

import { redirect } from "next/navigation";
import { getBackendApiUrl } from "./backend-url";
import { refreshAccessTokenIfPossible } from "./server-auth";

export interface CrmClient {
  id: string;
  fullName: string;
  phone: string;
  telegram?: string;
  whatsApp?: string;
  preferredDistrict?: string;
  budgetMin?: number;
  budgetMax?: number;
  notes?: string;
  createdAtUtc: string;
}

export interface CrmProperty {
  id: string;
  title: string;
  description: string;
  type: number;
  status: number;
  price: number;
  areaSquareMeters: number;
  rooms: number | null;
  district: string;
  address: string;
  latitude: number;
  longitude: number;
  isPublished: boolean;
  slug: string;
  virtualTourUrl: string | null;
  media: { id: string; url: string; isCover: boolean; sortOrder: number }[];
}

export async function fetchCrmClients(token: string): Promise<CrmClient[]> {
  const response = await authorizedFetch("/api/clients", token, { cache: "no-store" });
  return (await response.json()) as CrmClient[];
}

export async function fetchCrmProperties(token: string): Promise<CrmProperty[]> {
  const response = await authorizedFetch("/api/properties", token, { cache: "no-store" });
  return (await response.json()) as CrmProperty[];
}

export async function createCrmClient(token: string, payload: unknown): Promise<void> {
  await authorizedFetch("/api/clients", token, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload),
  });
}

export async function createCrmProperty(token: string, payload: unknown): Promise<void> {
  await authorizedFetch("/api/properties", token, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload),
  });
}

export async function uploadCrmPropertyMedia(
  token: string,
  propertyId: string,
  formData: FormData,
): Promise<void> {
  await authorizedFetch(`/api/properties/${propertyId}/media/upload`, token, {
    method: "POST",
    body: formData,
  });
}

async function authorizedFetch(path: string, token: string, init?: RequestInit): Promise<Response> {
  let response = await performAuthorizedFetch(path, token, init);

  if (response.status === 401 || response.status === 403) {
    const refreshedToken = await refreshAccessTokenIfPossible();
    if (!refreshedToken) {
      redirect("/crm/login");
    }

    response = await performAuthorizedFetch(path, refreshedToken, init);

    if (response.status === 401 || response.status === 403) {
      redirect("/crm/login");
    }
  }

  if (!response.ok) {
    const details = await response.text();
    throw new Error(`CRM API error: ${response.status}. ${details}`);
  }

  return response;
}

async function performAuthorizedFetch(path: string, token: string, init?: RequestInit): Promise<Response> {
  return await fetch(`${getBackendApiUrl()}${path}`, {
    ...init,
    headers: {
      ...(init?.headers ?? {}),
      Authorization: `Bearer ${token}`,
    },
    cache: init?.cache ?? "no-store",
  });
}
