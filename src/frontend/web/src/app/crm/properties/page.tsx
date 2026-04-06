import { revalidatePath } from "next/cache";
import { createCrmProperty, fetchCrmProperties, uploadCrmPropertyMedia } from "@/lib/crm-api";
import { requireAccessToken } from "@/lib/server-auth";

function formatPrice(price: number) {
  return new Intl.NumberFormat("ru-RU").format(price);
}

function enumTypeLabel(value: number): string {
  switch (value) {
    case 1:
      return "Квартира";
    case 2:
      return "Дом";
    case 3:
      return "Коммерция";
    default:
      return `Тип ${value}`;
  }
}

function asNumber(value: FormDataEntryValue | null, fallback = 0): number {
  if (!value || typeof value !== "string" || value.trim().length === 0) {
    return fallback;
  }

  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : fallback;
}

export default async function CrmPropertiesPage() {
  async function createPropertyAction(formData: FormData) {
    "use server";

    const token = await requireAccessToken();

    const title = String(formData.get("title") ?? "").trim();
    const description = String(formData.get("description") ?? "").trim();
    const district = String(formData.get("district") ?? "").trim();
    const address = String(formData.get("address") ?? "").trim();

    if (!title || !description || !district || !address) {
      return;
    }

    await createCrmProperty(token, {
      title,
      description,
      type: asNumber(formData.get("type"), 1),
      price: asNumber(formData.get("price"), 0),
      areaSquareMeters: asNumber(formData.get("areaSquareMeters"), 0),
      rooms: asNumber(formData.get("rooms"), 0) || null,
      district,
      address,
      latitude: asNumber(formData.get("latitude"), 43.0246),
      longitude: asNumber(formData.get("longitude"), 44.6819),
      virtualTourUrl: String(formData.get("virtualTourUrl") ?? "").trim() || null,
    });

    revalidatePath("/crm/properties");
  }

  async function uploadMediaAction(formData: FormData) {
    "use server";

    const token = await requireAccessToken();
    const propertyId = String(formData.get("propertyId") ?? "").trim();
    const file = formData.get("file");

    if (!propertyId || !(file instanceof File) || file.size === 0) {
      return;
    }

    const payload = new FormData();
    payload.set("file", file);
    payload.set("isCover", String(formData.get("isCover") === "on"));
    payload.set("sortOrder", String(asNumber(formData.get("sortOrder"), 0)));

    await uploadCrmPropertyMedia(token, propertyId, payload);
    revalidatePath("/crm/properties");
  }

  const token = await requireAccessToken();
  const properties = await fetchCrmProperties(token);

  return (
    <section className="section-stack">
      <div className="section-header">
        <h1>Объекты CRM</h1>
        <p>Создание объектов, публикация и загрузка фото в MinIO.</p>
      </div>

      <form action={createPropertyAction} className="info-block form-grid">
        <h2>Добавить объект</h2>
        <input name="title" placeholder="Название" required />
        <textarea name="description" placeholder="Описание" rows={3} required />
        <select name="type" defaultValue="1">
          <option value="1">Квартира</option>
          <option value="2">Дом</option>
          <option value="3">Коммерция</option>
        </select>
        <input name="price" type="number" placeholder="Цена" required />
        <input name="areaSquareMeters" type="number" placeholder="Площадь м²" required />
        <input name="rooms" type="number" placeholder="Комнат (для квартиры/дома)" />
        <input name="district" placeholder="Район" required />
        <input name="address" placeholder="Адрес" required />
        <input name="latitude" type="number" step="0.000001" placeholder="Широта" defaultValue="43.0246" />
        <input name="longitude" type="number" step="0.000001" placeholder="Долгота" defaultValue="44.6819" />
        <input name="virtualTourUrl" placeholder="URL виртуального тура" />
        <button type="submit" className="button">Сохранить объект</button>
      </form>

      <form action={uploadMediaAction} className="info-block form-grid">
        <h2>Загрузить фото объекта</h2>
        <select name="propertyId" required defaultValue="">
          <option value="" disabled>Выберите объект</option>
          {properties.map((property) => (
            <option key={property.id} value={property.id}>
              {property.title}
            </option>
          ))}
        </select>
        <input name="file" type="file" accept="image/png,image/jpeg,image/webp,image/gif" required />
        <label className="checkbox-label">
          <input name="isCover" type="checkbox" />
          Сделать обложкой
        </label>
        <input name="sortOrder" type="number" defaultValue="0" />
        <button type="submit" className="button button-secondary">Загрузить фото</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Название</th>
              <th>Тип</th>
              <th>Цена</th>
              <th>Площадь</th>
              <th>Район</th>
              <th>Фото</th>
            </tr>
          </thead>
          <tbody>
            {properties.length === 0 ? (
              <tr>
                <td colSpan={6}>Данных пока нет</td>
              </tr>
            ) : (
              properties.map((property) => (
                <tr key={property.id}>
                  <td>{property.title}</td>
                  <td>{enumTypeLabel(property.type)}</td>
                  <td>{formatPrice(property.price)} ₽</td>
                  <td>{property.areaSquareMeters} м²</td>
                  <td>{property.district}</td>
                  <td>{property.media.length}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </section>
  );
}
