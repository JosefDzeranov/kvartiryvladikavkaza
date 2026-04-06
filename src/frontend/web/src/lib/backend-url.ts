export function getBackendApiUrl(): string {
  const raw = process.env.BACKEND_API_URL || process.env.NEXT_PUBLIC_API_URL || "http://localhost:5000";
  return raw.endsWith("/") ? raw.slice(0, -1) : raw;
}
