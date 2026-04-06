import Link from "next/link";

export default function Home() {
  return (
    <section className="hero">
      <p className="eyebrow">Instagram: @kvartiryvladikavkaza</p>
      <h1>CRM и портал недвижимости для Владикавказа</h1>
      <p>
        Единая система для агентов: клиенты, объекты, показы, сделки, комиссии и публичный каталог
        с фильтрами, галереей и картой.
      </p>
      <div className="actions">
        <Link href="/catalog" className="button">
          Открыть каталог
        </Link>
        <Link href="/crm" className="button button-secondary">
          Открыть CRM
        </Link>
      </div>
      <div className="grid two">
        <article className="info-block">
          <h2>Что уже есть в MVP</h2>
          <ul>
            <li>Управление клиентами и объектами</li>
            <li>История показов и сделок</li>
            <li>Автоуведомления по сохраненным фильтрам</li>
            <li>Аналитика продаж и комиссий</li>
          </ul>
        </article>
        <article className="info-block">
          <h2>Публичный портал</h2>
          <ul>
            <li>Каталог квартир, домов и коммерции</li>
            <li>Фильтры по цене, площади и району</li>
            <li>Галерея и виртуальный тур</li>
            <li>Карта объектов на Яндекс.Картах</li>
          </ul>
        </article>
      </div>
    </section>
  );
}
