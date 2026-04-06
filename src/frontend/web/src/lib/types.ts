export type PropertyType = "Apartment" | "House" | "Commercial";

export interface PropertyListItem {
  id: string;
  title: string;
  slug: string;
  price: number;
  areaSquareMeters: number;
  rooms: number | null;
  district: string;
  address: string;
  latitude: number;
  longitude: number;
  type: PropertyType;
  cover: string | null;
}

export interface PropertyListResponse {
  total: number;
  page: number;
  pageSize: number;
  items: PropertyListItem[];
}

export interface PropertyDetails {
  id: string;
  title: string;
  description: string;
  price: number;
  areaSquareMeters: number;
  rooms: number | null;
  district: string;
  address: string;
  latitude: number;
  longitude: number;
  virtualTourUrl: string | null;
  type: PropertyType;
  gallery: { url: string; isCover: boolean }[];
}

export interface ClientItem {
  id: string;
  fullName: string;
  phone: string;
  preferredDistrict?: string;
  budgetMin?: number;
  budgetMax?: number;
  createdAtUtc: string;
}
