import Link from "next/link";
import { notFound } from "next/navigation";
import { fetchPropertyBySlug } from "@/lib/api";

function formatPrice(price: number) {
  return new Intl.NumberFormat("ru-RU").format(price);
}

export default async function PropertyPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = await params;
  const property = await fetchPropertyBySlug(slug);

  if (!property) {
    notFound();
  }

  return (
    <section className="section-stack">
      <Link href="/catalog" className="button button-secondary">Назад в каталог</Link>
      <h1>{property.title}</h1>
      <p className="price-xl">{formatPrice(property.price)} ₽</p>
      <div className="grid two">
        <article className="info-block">
          <h2>Параметры</h2>
          <p>Тип: {property.type}</p>
          <p>Площадь: {property.areaSquareMeters} м²</p>
          <p>Комнат: {property.rooms ?? "-"}</p>
          <p>Район: {property.district}</p>
          <p>Адрес: {property.address}</p>
        </article>
        <article className="info-block">
          <h2>Описание</h2>
          <p>{property.description}</p>
          {property.virtualTourUrl ? (
            <a href={property.virtualTourUrl} className="button" target="_blank" rel="noreferrer">
              Виртуальный тур
            </a>
          ) : (
            <p>Виртуальный тур пока не добавлен.</p>
          )}
        </article>
      </div>
      <div className="grid gallery">
        {property.gallery.length === 0 ? (
          <div className="placeholder">Фотографии появятся после загрузки в CRM</div>
        ) : (
          property.gallery.map((item) => (
            // eslint-disable-next-line @next/next/no-img-element
            <img key={item.url} src={item.url} alt={property.title} className="gallery-image" />
          ))
        )}
      </div>
    </section>
  );
}
