import { revalidatePath } from "next/cache";
import { createCrmClient, fetchCrmClients } from "@/lib/crm-api";
import { requireAccessToken } from "@/lib/server-auth";

function asNullableDecimal(value: FormDataEntryValue | null): number | null {
  if (!value || typeof value !== "string" || value.trim().length === 0) {
    return null;
  }

  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : null;
}

export default async function CrmClientsPage() {
  async function createClientAction(formData: FormData) {
    "use server";

    const token = await requireAccessToken();

    const fullName = String(formData.get("fullName") ?? "").trim();
    const phone = String(formData.get("phone") ?? "").trim();

    if (!fullName || !phone) {
      return;
    }

    await createCrmClient(token, {
      fullName,
      phone,
      telegram: String(formData.get("telegram") ?? "").trim() || null,
      whatsApp: String(formData.get("whatsApp") ?? "").trim() || null,
      budgetMin: asNullableDecimal(formData.get("budgetMin")),
      budgetMax: asNullableDecimal(formData.get("budgetMax")),
      preferredDistrict: String(formData.get("preferredDistrict") ?? "").trim() || null,
      notes: String(formData.get("notes") ?? "").trim() || null,
    });

    revalidatePath("/crm/clients");
  }

  const token = await requireAccessToken();
  const clients = await fetchCrmClients(token);

  return (
    <section className="section-stack">
      <div className="section-header">
        <h1>Клиенты CRM</h1>
        <p>Управление клиентской базой и запросами.</p>
      </div>

      <form action={createClientAction} className="info-block form-grid">
        <h2>Добавить клиента</h2>
        <input name="fullName" placeholder="ФИО" required />
        <input name="phone" placeholder="Телефон" required />
        <input name="telegram" placeholder="Telegram" />
        <input name="whatsApp" placeholder="WhatsApp" />
        <input name="preferredDistrict" placeholder="Предпочитаемый район" />
        <input name="budgetMin" type="number" placeholder="Бюджет от" />
        <input name="budgetMax" type="number" placeholder="Бюджет до" />
        <textarea name="notes" placeholder="Комментарий" rows={3} />
        <button type="submit" className="button">Сохранить клиента</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Имя</th>
              <th>Телефон</th>
              <th>Район</th>
              <th>Бюджет</th>
              <th>Комментарий</th>
            </tr>
          </thead>
          <tbody>
            {clients.length === 0 ? (
              <tr>
                <td colSpan={5}>Данных пока нет</td>
              </tr>
            ) : (
              clients.map((client) => (
                <tr key={client.id}>
                  <td>{client.fullName}</td>
                  <td>{client.phone}</td>
                  <td>{client.preferredDistrict ?? "-"}</td>
                  <td>
                    {client.budgetMin ?? "-"}
                    {client.budgetMax ? ` - ${client.budgetMax}` : ""}
                  </td>
                  <td>{client.notes ?? "-"}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </section>
  );
}
