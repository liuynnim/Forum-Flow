import { Category } from "@/types/forum";
import { cacheLife, cacheTag } from "next/cache";

const API_URL = process.env.NEXT_PUBLIC_API_URL;

export async function getCategories(): Promise<Category[]> {
  "use cache";
  cacheLife("minutes");
  cacheTag("category");

  const res = await fetch(`${API_URL}/categories`);

  if (!res.ok) {
    throw new Error(`Không lấy được danh sách chuyên mục (HTTP ${res.status})`);
  }
  const body = await res.json();
  return Array.isArray(body) ? body : body.data;
}
