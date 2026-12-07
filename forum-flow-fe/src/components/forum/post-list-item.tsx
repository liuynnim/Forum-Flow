import { PostSummary } from "@/types/forum";
import { Badge } from "../ui/badge";
import Link from "next/link";

const nf = new Intl.NumberFormat("vi-VN");
const df = new Intl.DateTimeFormat("vi-VN", {
  dateStyle: "medium",
  timeStyle: "short",
  timeZone: "Asia/Ho_Chi_Minh",
});

export function PostListItem({ post }: { post: PostSummary }) {
  return (
    <li className="flex h-20 w-full flex-col justify-center gap-1.5 border-b py-3 last:border-b-0">
      <div className="flex min-w-0 items-center gap-2">
        {post.isPinned && (
          <Badge variant="secondary" className="shrink-0">
            📌 Ghim
          </Badge>
        )}
        <Link
          href={`/post/${post.slug}`}
          className="truncate font-medium hover:underline"
        >
          {post.title}
        </Link>
      </div>
      <div className="flex items-center gap-x-3 overflow-hidden whitespace-nowrap text-xs text-muted-foreground">
        <span className="truncate">{post.author.displayName}</span>
        <Badge variant="outline" className="shrink-0">
          {post.category.name}
        </Badge>
        <span className="shrink-0">▲ {nf.format(post.voteScore)}</span>
        <span className="shrink-0">💬 {nf.format(post.commentCount)}</span>
        <span className="shrink-0">👁 {nf.format(post.viewCount)}</span>
        <time dateTime={post.createdAt} className="shrink-0">
          {df.format(new Date(post.createdAt))}
        </time>
      </div>
    </li>
  );
}
