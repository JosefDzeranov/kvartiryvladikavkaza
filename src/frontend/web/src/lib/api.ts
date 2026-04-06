import "server-only";

import { PropertyDetails, PropertyListResponse, ClientItem } from "./types";
import { getBackendApiUrl } from "./backend-url";

const fallbackProperties: PropertyListResponse = {
  total: 3,
  page: 1,
  pageSize: 20,
  items: [
    {
      id: "demo-1",
      title: "2-комн. квартира на проспекте Коста",
      slug: "2-komn-kv-kosta",
      price: 6200000,
      areaSquareMeters: 58,
      rooms: 2,
      district: "Иристонский",
      address: "ул. Коста, 123",
      latitude: 43.0328,
      longitude: 44.6819,
      type: "Apartment",
      cover: null,
    },
    {
      id: "demo-2",
      title: "Дом с участком в Затеречном районе",
      slug: "dom-zaterechny",
      price: 12900000,
      areaSquareMeters: 142,
      rooms: 4,
      district: "Затеречный",
      address: "ул. Весенняя, 22",
      latitude: 43.0375,
      longitude: 44.6701,
      type: "House",
      cover: null,
    },
    {
      id: "demo-3",
      title: "Коммерческое помещение 96 м2",
      slug: "commerce-96",
      price: 10400000,
      areaSquareMeters: 96,
      rooms: null,
      district: "Промышленный",
      address: "ул. Гадиева, 7",
      latitude: 43.0245,
      longitude: 44.7089,
      type: "Commercial",
      cover: null,
    },
  ],
};

export async function fetchCatalog(query?: URLSearchParams): Promise<PropertyListResponse> {
  const API_URL = getBackendApiUrl();
  const url = `${API_URL}/api/catalog/properties${query ? `?${query.toString()}` : ""}`;

  try {
    const response = await fetch(url, { next: { revalidate: 60 } });
    if (!response.ok) {
      return fallbackProperties;
    }

    return (await response.json()) as PropertyListResponse;
  } catch {
    return fallbackProperties;
  }
}

export async function fetchPropertyBySlug(slug: string): Promise<PropertyDetails | null> {
  const API_URL = getBackendApiUrl();
  const url = `${API_URL}/api/catalog/properties/${slug}`;

  try {
    const response = await fetch(url, { next: { revalidate: 60 } });
    if (!response.ok) {
      const item = fallbackProperties.items.find((x) => x.slug === slug);
      if (!item) {
        return null;
      }

      return {
        id: item.id,
        title: item.title,
        description: "Демо-описание. Подключите backend для реальных данных.",
        price: item.price,
        areaSquareMeters: item.areaSquareMeters,
        rooms: item.rooms,
        district: item.district,
        address: item.address,
        latitude: item.latitude,
        longitude: item.longitude,
        virtualTourUrl: null,
        type: item.type,
        gallery: [],
      };
    }

    return (await response.json()) as PropertyDetails;
  } catch {
    const item = fallbackProperties.items.find((x) => x.slug === slug);
    if (!item) {
      return null;
    }

    return {
      id: item.id,
      title: item.title,
      description: "Демо-описание. Подключите backend для реальных данных.",
      price: item.price,
      areaSquareMeters: item.areaSquareMeters,
      rooms: item.rooms,
      district: item.district,
      address: item.address,
      latitude: item.latitude,
      longitude: item.longitude,
      virtualTourUrl: null,
      type: item.type,
      gallery: [],
    };
  }
}

export async function fetchClients(): Promise<ClientItem[]> {
  const API_URL = getBackendApiUrl();
  const url = `${API_URL}/api/clients`;

  try {
    const response = await fetch(url, { cache: "no-store" });
    if (!response.ok) {
      return [];
    }

    return (await response.json()) as ClientItem[];
  } catch {
    return [];
  }
}

export async function fetchCrmProperties(): Promise<PropertyListResponse["items"]> {
  const API_URL = getBackendApiUrl();
  const url = `${API_URL}/api/properties`;

  try {
    const response = await fetch(url, { cache: "no-store" });
    if (!response.ok) {
      return fallbackProperties.items;
    }

    return (await response.json()) as PropertyListResponse["items"];
  } catch {
    return fallbackProperties.items;
  }
}



