import { getCategories } from "@/lib/api/categories";
import { CategoryCard } from "./category-card";

export async function CategoryGrid() {
  const categories = await getCategories();

  if (categories.length === 0) {
    return <p className="text-muted-foreground">Chưa có chuyên mục nào.</p>;
  }

  return (
    <div className="grid w-full gap-4 sm:grid-cols-2 lg:grid-cols-3">
      {categories.map((c) => (
        <CategoryCard key={c.id} category={c} />
      ))}
    </div>
  );
}

export function CategoryGridSkeleton() {
  return (
    <div className="grid w-full gap-4 sm:grid-cols-2 lg:grid-cols-3">
      {Array.from({ length: 6 }).map((_, i) => (
        <div
          key={i}
          className="flex h-36 w-full flex-col justify-between rounded-xl border border-l-4 bg-card p-5"
        >
          <div className="space-y-2">
            <div className="h-5 w-1/2 animate-pulse rounded bg-muted" />
            <div className="h-4 w-full animate-pulse rounded bg-muted" />
            <div className="h-4 w-4/5 animate-pulse rounded bg-muted" />
          </div>
          <div className="h-3.5 w-20 animate-pulse rounded bg-muted" />
        </div>
      ))}
    </div>
  );
}
