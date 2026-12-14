import { PostSummary } from "@/types/forum";
import { ApiResponse, PaginationMeta, unwrapApiResponse } from "@/types/api";
import { cacheLife, cacheTag } from "next/cache";
import "server-only";

const API_URL = process.env.NEXT_PUBLIC_API_URL;

export interface PostsPageResult {
  items: PostSummary[];
  meta: PaginationMeta;
}

export async function getLatestPosts(limit = 10): Promise<PostSummary[]> {
  "use cache";
  cacheLife("minutes");
  cacheTag("posts");

  const res = await fetch(
    `${API_URL}/posts?sort=newest&page=1&pageSize=${limit}`,
  );
  if (!res.ok) {
    throw new Error(`Không lấy được bài viết mới nhất (HTTP ${res.status})`);
  }

  const body: ApiResponse<PostSummary[]> = await res.json();
  return unwrapApiResponse(body);
}
