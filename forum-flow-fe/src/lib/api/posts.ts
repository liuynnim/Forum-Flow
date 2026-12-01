import { PostSummary } from "@/types/forum";
import { cacheLife, cacheTag } from "next/cache";
import "server-only";

const API_URL = process.env.NEXT_PUBLIC_API_URL;

type PostPage =
  | {
      data: PostSummary[];
    }
  | PostSummary[];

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

  const body: PostPage = await res.json();
  // BE đang trả { total, page, pageSize, data }
  return Array.isArray(body) ? body : body.data;
}
