import { z } from "zod";

const HEX_COLOR_REGEX = /^#[0-9A-Fa-f]{6}$/;
const SLUG_REGEX = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

export const createCategorySchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, "Tên chuyên mục bắt buộc nhập!")
    .min(2, "Tên chuyên mục tối thiểu 2 ký tự!")
    .max(100, "Tên chuyên mục tối đa 100 ký tự!"),
  slug: z
    .string()
    .trim()
    .toLowerCase()
    .min(1, "Slug bắt buộc nhập!")
    .min(2, "Slug tối thiểu 2 ký tự!")
    .max(100, "Slug tối đa 100 ký tự!")
    .regex(
      SLUG_REGEX,
      "Slug chỉ chứa chữ thường (a-z), số (0-9) và dấu gạch ngang (-), không ở đầu/cuối!"
    ),
  description: z
    .string()
    .trim()
    .max(500, "Mô tả tối đa 500 ký tự!")
    .optional()
    .or(z.literal("")),
  icon: z
    .string()
    .trim()
    .max(50, "Tên icon tối đa 50 ký tự!")
    .optional()
    .or(z.literal("")),
  color: z
    .string()
    .trim()
    .refine((val) => val === "" || HEX_COLOR_REGEX.test(val), {
      message: "Mã màu phải đúng định dạng Hex 6 ký tự (ví dụ: #4F46E5)!",
    })
    .optional()
    .or(z.literal("")),
  displayOrder: z
    .number({ message: "Thứ tự hiển thị phải là số nguyên!" })
    .int("Thứ tự hiển thị phải là số nguyên!")
    .min(0, "Thứ tự hiển thị tối thiểu là 0!")
    .max(32767, "Thứ tự hiển thị tối đa là 32767!"),
});

export type CreateCategoryFormData = z.infer<typeof createCategorySchema>;

export function slugifyCategoryName(value: string): string {
  return value
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/đ/g, "d")
    .replace(/Đ/g, "d")
    .toLowerCase()
    .trim()
    .replace(/[^a-z0-9\s-]/g, "")
    .replace(/\s+/g, "-")
    .replace(/-+/g, "-")
    .replace(/^-|-$/g, "");
}
