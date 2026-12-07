import Link from "next/link";
import { Card, CardContent } from "@/components/ui/card";
import type { Category } from "@/types/forum";

const numberFormat = new Intl.NumberFormat("vi-VN");

export function CategoryCard({ category }: { category: Category }) {
  return (
    <Link href={`/c/${category.slug}`} className="group block w-full">
      <Card
        className="h-36 w-full border-l-4 py-0 transition-shadow group-hover:shadow-md"
        style={{ borderLeftColor: category.color ?? undefined }}
      >
        <CardContent className="flex h-full flex-col justify-between p-5">
          <div className="space-y-1">
            <h2 className="truncate font-semibold group-hover:underline">
              {category.name}
            </h2>
            {category.description && (
              <p className="line-clamp-2 text-sm text-muted-foreground">
                {category.description}
              </p>
            )}
          </div>
          <p className="text-xs text-muted-foreground">
            {numberFormat.format(category.postCount)} bài viết
          </p>
        </CardContent>
      </Card>
    </Link>
  );
}
