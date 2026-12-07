"use client";

import { useSyncExternalStore } from "react";
import Link from "next/link";
import { Plus } from "lucide-react";
import { useAuthStore } from "@/store/useAuthStore";
import { buttonVariants } from "@/components/ui/button";
import { cn } from "@/lib/utils";

const emptySubscribe = () => () => {};

export function CreateCategoryButton() {
  const isClient = useSyncExternalStore(
    emptySubscribe,
    () => true,
    () => false
  );
  const role = useAuthStore((state) => state.user?.role);

  if (!isClient || role?.toUpperCase() !== "ADMIN") {
    return null;
  }

  return (
    <Link
      href="/categories/new"
      aria-label="Tạo chuyên mục mới"
      title="Tạo chuyên mục mới"
      className={cn(buttonVariants({ variant: "outline", size: "icon-sm" }))}
    >
      <Plus className="size-4" />
    </Link>
  );
}
