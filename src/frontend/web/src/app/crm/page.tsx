import Link from "next/link";
import { LogoutButton } from "@/components/logout-button";

export default function CrmPage() {
  return (
    <section className="section-stack">
      <div className="section-header row-between">
        <h1>CRM агента недвижимости</h1>
        <LogoutButton />
      </div>

      <p>Рабочая зона для командной работы с лидами, клиентами, объектами и сделками.</p>

      <div className="grid two">
        <article className="info-block">
          <h2>Операционный блок</h2>
          <ul>
            <li>Клиенты и история запросов</li>
            <li>Показы и календарь</li>
            <li>Сделки и стадии</li>
            <li>Комиссии и отчеты</li>
          </ul>
          <Link className="button" href="/crm/clients">Открыть клиентов</Link>
        </article>

        <article className="info-block">
          <h2>Объекты и публикация</h2>
          <ul>
            <li>Карточки объектов</li>
            <li>Фото и виртуальные туры</li>
            <li>Публикация в каталог</li>
            <li>Геометки на карте</li>
          </ul>
          <Link className="button" href="/crm/properties">Открыть объекты</Link>
        </article>
      </div>
    </section>
  );
}
