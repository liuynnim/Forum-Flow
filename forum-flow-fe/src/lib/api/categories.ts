import { Category } from "@/types/forum";
import { ApiResponse, unwrapApiResponse } from "@/types/api";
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

  const body: ApiResponse<Category[]> = await res.json();
  return unwrapApiResponse(body);
}
