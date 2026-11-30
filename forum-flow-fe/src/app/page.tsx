import { CategoryCard } from "@/components/forum/category-card";
import { getCategories } from "@/lib/api/categories";

export default async function HomePage() {
  const categories = await getCategories();

  if (categories.length === 0) {
    return (
      <main className="mx-auto max-w-5xl px-4 py-10 text-muted-foreground">
        Chưa có chuyên mục nào.
      </main>
    );
  }

  return (
    <main className="mx-auto max-w-5xl px-4 py-10">
      <h1 className="mb-6 text-2xl font-bold">Chuyên mục</h1>
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {categories.map((c) => (
          <CategoryCard key={c.id} category={c} />
        ))}
      </div>
    </main>
  );
}
