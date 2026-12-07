import { Suspense } from "react";
import {
  CategoryGrid,
  CategoryGridSkeleton,
} from "@/components/forum/category-grid";
import { CreateCategoryButton } from "@/components/forum/create-category-button";
import { LatestPosts, PostListSkeleton } from "@/components/forum/latest-posts";
import SectionErrorBoundary from "@/components/forum/section-error-boundary";

export default function HomePage() {
  return (
    <main className="mx-auto max-w-5xl space-y-12 px-4 py-10">
      <section aria-labelledby="categories-heading" className="space-y-4">
        <div className="flex items-center gap-2">
          <h2 id="categories-heading" className="text-2xl font-bold">
            Chuyên mục
          </h2>
          <CreateCategoryButton />
        </div>
        <SectionErrorBoundary message="Không tải được danh sách chuyên mục.">
          <Suspense fallback={<CategoryGridSkeleton />}>
            <CategoryGrid />
          </Suspense>
        </SectionErrorBoundary>
      </section>

      <section aria-labelledby="latest-heading" className="space-y-4">
        <h2 id="latest-heading" className="text-2xl font-bold">
          Bài viết mới nhất
        </h2>
        <SectionErrorBoundary message="Không tải được bài viết mới nhất.">
          <Suspense fallback={<PostListSkeleton />}>
            <LatestPosts />
          </Suspense>
        </SectionErrorBoundary>
      </section>
    </main>
  );
}
