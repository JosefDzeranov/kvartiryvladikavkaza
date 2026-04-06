import Link from "next/link";
import { fetchCatalog } from "@/lib/api";
import { PropertyCard } from "@/components/property-card";
import { YandexMap } from "@/components/yandex-map";

export default async function CatalogPage({
  searchParams,
}: {
  searchParams: Promise<Record<string, string | string[] | undefined>>;
}) {
  const params = await searchParams;
  const query = new URLSearchParams();

  for (const [key, value] of Object.entries(params)) {
    if (typeof value === "string" && value.length > 0) {
      query.set(key, value);
    }
  }

  const data = await fetchCatalog(query);

  return (
    <section className="section-stack">
      <div className="section-header">
        <h1>Каталог недвижимости</h1>
        <p>Квартиры, дома и коммерческие объекты во Владикавказе</p>
      </div>

      <form className="filter-grid" action="/catalog" method="get">
        <input name="district" placeholder="Район" defaultValue={query.get("district") ?? ""} />
        <input name="minPrice" placeholder="Цена от" type="number" defaultValue={query.get("minPrice") ?? ""} />
        <input name="maxPrice" placeholder="Цена до" type="number" defaultValue={query.get("maxPrice") ?? ""} />
        <input name="minArea" placeholder="Площадь от" type="number" defaultValue={query.get("minArea") ?? ""} />
        <button className="button" type="submit">Применить</button>
      </form>

      <YandexMap
        points={data.items.map((item) => ({
          id: item.id,
          title: item.title,
          latitude: item.latitude,
          longitude: item.longitude,
        }))}
      />

      <div className="stats-row">
        <strong>Найдено:</strong> {data.total}
      </div>

      <div className="grid cards">
        {data.items.map((property) => (
          <PropertyCard key={property.id} property={property} />
        ))}
      </div>

      <Link href="/" className="button button-secondary">На главную</Link>
    </section>
  );
}
