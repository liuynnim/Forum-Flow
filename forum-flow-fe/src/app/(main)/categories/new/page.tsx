"use client";

import { useState, useSyncExternalStore } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useForm, useWatch } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { ArrowLeft, ShieldAlert } from "lucide-react";
import {
  createCategorySchema,
  slugifyCategoryName,
  type CreateCategoryFormData,
} from "@/lib/validations/category";
import { axiosClient } from "@/lib/axios";
import { revalidateCategoryCache } from "@/app/actions/revalidate";
import { useAuthStore } from "@/store/useAuthStore";
import { Button, buttonVariants } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { cn } from "@/lib/utils";

const emptySubscribe = () => () => {};
const DEFAULT_COLOR = "#4F46E5";

export default function CreateCategoryPage() {
  const router = useRouter();
  const isClient = useSyncExternalStore(
    emptySubscribe,
    () => true,
    () => false
  );
  const user = useAuthStore((state) => state.user);
  const [serverError, setServerError] = useState<string | null>(null);
  const [isSlugTouched, setIsSlugTouched] = useState(false);

  const {
    control,
    register,
    handleSubmit,
    setValue,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<CreateCategoryFormData>({
    resolver: zodResolver(createCategorySchema),
    defaultValues: {
      name: "",
      slug: "",
      description: "",
      icon: "",
      color: DEFAULT_COLOR,
      displayOrder: 0,
    },
  });

  const watchedSlug = useWatch({ control, name: "slug" });
  const watchedColor = useWatch({ control, name: "color" });
  const colorPickerValue = /^#[0-9A-Fa-f]{6}$/.test(watchedColor ?? "")
    ? watchedColor!
    : DEFAULT_COLOR;

  const nameRegister = register("name");
  const slugRegister = register("slug");

  const onSubmit = async (data: CreateCategoryFormData) => {
    setServerError(null);

    const payload = {
      name: data.name.trim(),
      slug: data.slug.trim().toLowerCase(),
      description: data.description?.trim() ? data.description.trim() : null,
      icon: data.icon?.trim() ? data.icon.trim() : null,
      color: data.color?.trim() ? data.color.trim() : null,
      displayOrder: data.displayOrder,
    };

    try {
      await axiosClient.post("/categories", payload);
      await revalidateCategoryCache();
      router.push("/");
      router.refresh();
    } catch (err: unknown) {
      const errorObj = err as {
        response?: {
          status?: number;
          data?: {
            error?: { message?: string } | string;
            message?: string;
          };
        };
      };
      const status = errorObj.response?.status;
      const apiErr = errorObj.response?.data?.error;
      const msg =
        (typeof apiErr === "object" ? apiErr?.message : apiErr) ||
        errorObj.response?.data?.message;

      if (status === 409) {
        setError("slug", {
          type: "server",
          message: msg || "Slug chuyên mục đã tồn tại!",
        });
        return;
      }

      if (status === 403) {
        setServerError("Bạn không có quyền Admin để tạo chuyên mục.");
        return;
      }

      setServerError(msg || "Không thể tạo chuyên mục. Vui lòng thử lại!");
    }
  };

  if (!isClient) {
    return (
      <main className="mx-auto max-w-2xl px-4 py-10">
        <div className="h-96 w-full animate-pulse rounded-xl bg-muted" />
      </main>
    );
  }

  if (!user) {
    return (
      <main className="mx-auto max-w-lg px-4 py-16">
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <ShieldAlert className="size-5 text-amber-500" />
              Yêu cầu đăng nhập
            </CardTitle>
            <CardDescription>
              Bạn cần đăng nhập bằng tài khoản Quản trị viên (Admin) để tạo
              chuyên mục mới.
            </CardDescription>
          </CardHeader>
          <CardContent className="flex gap-3">
            <Link
              href="/login"
              className={cn(buttonVariants({ variant: "default" }))}
            >
              Đăng nhập
            </Link>
            <Link
              href="/"
              className={cn(buttonVariants({ variant: "outline" }))}
            >
              Về trang chủ
            </Link>
          </CardContent>
        </Card>
      </main>
    );
  }

  if (user.role?.toUpperCase() !== "ADMIN") {
    return (
      <main className="mx-auto max-w-lg px-4 py-16">
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <ShieldAlert className="size-5 text-destructive" />
              403 — Không có quyền truy cập
            </CardTitle>
            <CardDescription>
              Chỉ Quản trị viên (Admin) mới có quyền tạo chuyên mục mới.
            </CardDescription>
          </CardHeader>
          <CardContent>
            <Link
              href="/"
              className={cn(buttonVariants({ variant: "outline" }))}
            >
              Về trang chủ
            </Link>
          </CardContent>
        </Card>
      </main>
    );
  }

  return (
    <main className="mx-auto max-w-2xl space-y-6 px-4 py-10">
      <div>
        <Link
          href="/"
          className="inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground"
        >
          <ArrowLeft className="size-4" />
          Quay lại trang chủ
        </Link>
      </div>

      <Card>
        <CardHeader>
          <CardTitle className="text-xl">Tạo chuyên mục mới</CardTitle>
          <CardDescription>
            Thêm chuyên mục mới cho diễn đàn Forum-Flow (chỉ dành cho Admin).
          </CardDescription>
        </CardHeader>

        <CardContent>
          {serverError && (
            <div
              role="alert"
              className="mb-4 rounded-lg border border-destructive/30 bg-destructive/10 p-3 text-sm text-destructive"
            >
              {serverError}
            </div>
          )}

          <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
            <div className="space-y-1.5">
              <label htmlFor="name" className="block text-sm font-medium">
                Tên chuyên mục <span className="text-destructive">*</span>
              </label>
              <Input
                id="name"
                placeholder="Ví dụ: Thiết kế UI/UX"
                disabled={isSubmitting}
                aria-invalid={!!errors.name}
                {...nameRegister}
                onChange={(e) => {
                  nameRegister.onChange(e);
                  if (!isSlugTouched) {
                    setValue("slug", slugifyCategoryName(e.target.value), {
                      shouldValidate: true,
                    });
                  }
                }}
              />
              {errors.name && (
                <p className="text-xs text-destructive">
                  {errors.name.message}
                </p>
              )}
            </div>

            <div className="space-y-1.5">
              <label htmlFor="slug" className="block text-sm font-medium">
                Slug URL <span className="text-destructive">*</span>
              </label>
              <Input
                id="slug"
                placeholder="thiet-ke-ui-ux"
                disabled={isSubmitting}
                aria-invalid={!!errors.slug}
                {...slugRegister}
                onChange={(e) => {
                  setIsSlugTouched(true);
                  slugRegister.onChange(e);
                }}
              />
              <p className="text-xs text-muted-foreground">
                Đường dẫn: <code>/c/{watchedSlug || "slug-chuyen-muc"}</code>
              </p>
              {errors.slug && (
                <p className="text-xs text-destructive">
                  {errors.slug.message}
                </p>
              )}
            </div>

            <div className="space-y-1.5">
              <label
                htmlFor="description"
                className="block text-sm font-medium"
              >
                Mô tả
              </label>
              <textarea
                id="description"
                rows={3}
                placeholder="Mô tả ngắn gọn về chủ đề của chuyên mục..."
                disabled={isSubmitting}
                aria-invalid={!!errors.description}
                className="w-full min-w-0 rounded-lg border border-input bg-transparent px-2.5 py-2 text-sm transition-colors outline-none placeholder:text-muted-foreground focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:pointer-events-none disabled:opacity-50 dark:bg-input/30"
                {...register("description")}
              />
              {errors.description && (
                <p className="text-xs text-destructive">
                  {errors.description.message}
                </p>
              )}
            </div>

            <div className="grid gap-4 sm:grid-cols-3">
              <div className="space-y-1.5">
                <label htmlFor="icon" className="block text-sm font-medium">
                  Icon
                </label>
                <Input
                  id="icon"
                  placeholder="palette"
                  disabled={isSubmitting}
                  aria-invalid={!!errors.icon}
                  {...register("icon")}
                />
                {errors.icon && (
                  <p className="text-xs text-destructive">
                    {errors.icon.message}
                  </p>
                )}
              </div>

              <div className="space-y-1.5">
                <label htmlFor="color" className="block text-sm font-medium">
                  Màu đại diện (Hex)
                </label>
                <div className="flex items-center gap-2">
                  <input
                    type="color"
                    aria-label="Chọn màu đại diện"
                    value={colorPickerValue}
                    disabled={isSubmitting}
                    onChange={(e) =>
                      setValue("color", e.target.value.toUpperCase(), {
                        shouldValidate: true,
                      })
                    }
                    className="h-8 w-10 shrink-0 cursor-pointer rounded-md border border-input bg-transparent p-0.5"
                  />
                  <Input
                    id="color"
                    placeholder="#4F46E5"
                    disabled={isSubmitting}
                    aria-invalid={!!errors.color}
                    {...register("color")}
                  />
                </div>
                {errors.color && (
                  <p className="text-xs text-destructive">
                    {errors.color.message}
                  </p>
                )}
              </div>

              <div className="space-y-1.5">
                <label
                  htmlFor="displayOrder"
                  className="block text-sm font-medium"
                >
                  Thứ tự hiển thị
                </label>
                <Input
                  id="displayOrder"
                  type="number"
                  min={0}
                  max={32767}
                  disabled={isSubmitting}
                  aria-invalid={!!errors.displayOrder}
                  {...register("displayOrder", { valueAsNumber: true })}
                />
                {errors.displayOrder && (
                  <p className="text-xs text-destructive">
                    {errors.displayOrder.message}
                  </p>
                )}
              </div>
            </div>

            <div className="flex items-center justify-end gap-2 pt-2">
              <Link
                href="/"
                className={cn(buttonVariants({ variant: "outline" }))}
              >
                Hủy
              </Link>
              <Button type="submit" disabled={isSubmitting}>
                {isSubmitting ? "Đang tạo..." : "Tạo chuyên mục"}
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </main>
  );
}
