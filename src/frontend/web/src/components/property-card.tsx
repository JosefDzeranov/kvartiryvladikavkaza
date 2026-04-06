import Link from "next/link";
import { PropertyListItem } from "@/lib/types";

function formatPrice(price: number) {
  return new Intl.NumberFormat("ru-RU").format(price);
}

export function PropertyCard({ property }: { property: PropertyListItem }) {
  return (
    <article className="card">
      <div className="card-cover">
        {property.cover ? (
          // eslint-disable-next-line @next/next/no-img-element
          <img src={property.cover} alt={property.title} />
        ) : (
          <div className="placeholder">Фото</div>
        )}
      </div>
      <div className="card-body">
        <h3>{property.title}</h3>
        <p className="price">{formatPrice(property.price)} ₽</p>
        <p>{property.areaSquareMeters} м² {property.rooms ? `• ${property.rooms} комн.` : ""}</p>
        <p>{property.district}, {property.address}</p>
        <Link href={`/catalog/${property.slug}`} className="button button-small">
          Смотреть объект
        </Link>
      </div>
    </article>
  );
}
