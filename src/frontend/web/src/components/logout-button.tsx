"use client";

import { useRouter } from "next/navigation";

export function LogoutButton() {
  const router = useRouter();

  async function handleLogout() {
    await fetch("/api/auth/logout", { method: "POST" });
    router.push("/crm/login");
    router.refresh();
  }

  return (
    <button type="button" className="button button-secondary" onClick={handleLogout}>
      Выйти
    </button>
  );
}
