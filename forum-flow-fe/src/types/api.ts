import axios from "axios";

export interface ValidationErrorDetail {
  field: string;
  message: string;
}

export interface ApiErrorPayload {
  code: string;
  message: string;
  details?: ValidationErrorDetail[];
}

export interface PaginationMeta {
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
}

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  error?: ApiErrorPayload;
  meta?: PaginationMeta;
}

export interface AuthResponse {
  userId: string;
  username: string;
  displayName: string;
  email: string;
  role: string;
  accessToken: string;
}

export interface ParsedApiError {
  status?: number;
  code?: string;
  message: string;
  details?: ValidationErrorDetail[];
}

/**
 * Unwrap dữ liệu từ chuẩn ApiResponse<T> của Backend.
 */
export function unwrapApiResponse<T>(envelope: ApiResponse<T>): T {
  if (!envelope.success || envelope.data === undefined) {
    throw new Error(envelope.error?.message || "Phản hồi API không hợp lệ.");
  }
  return envelope.data;
}

/**
 * Trích xuất lỗi thống nhất từ AxiosError theo chuẩn ApiResponse<T>.
 */
export function extractApiError(
  err: unknown,
  fallbackMessage: string,
): ParsedApiError {
  if (axios.isAxiosError<ApiResponse<unknown>>(err)) {
    const status = err.response?.status;
    const apiError = err.response?.data?.error;

    if (apiError && typeof apiError === "object") {
      return {
        status,
        code: apiError.code,
        message: apiError.message || fallbackMessage,
        details: apiError.details,
      };
    }

    return {
      status,
      message: err.response?.data?.message || err.message || fallbackMessage,
    };
  }

  if (err instanceof Error) {
    return { message: err.message || fallbackMessage };
  }

  return { message: fallbackMessage };
}
