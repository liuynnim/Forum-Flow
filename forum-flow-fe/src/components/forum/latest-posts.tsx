import { getLatestPosts } from "@/lib/api/posts";
import { PostListItem } from "./post-list-item";

const LATEST_POSTS_LIMIT = 10;

export async function LatestPosts() {
  const posts = await getLatestPosts(LATEST_POSTS_LIMIT);

  if (posts.length === 0) {
    return <p className="text-muted-foreground">Chưa có bài viết nào.</p>;
  }

  return (
    <ul className="w-full">
      {posts.map((p) => (
        <PostListItem key={p.id} post={p} />
      ))}
    </ul>
  );
}

export function PostListSkeleton() {
  return (
    <ul className="w-full">
      {Array.from({ length: LATEST_POSTS_LIMIT }).map((_, i) => (
        <li
          key={i}
          className="flex h-20 w-full flex-col justify-center gap-2 border-b py-3 last:border-b-0"
        >
          <div className="h-5 w-2/3 animate-pulse rounded bg-muted" />
          <div className="h-4 w-1/3 animate-pulse rounded bg-muted" />
        </li>
      ))}
    </ul>
  );
}
