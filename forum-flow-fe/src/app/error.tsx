"use client";

import { useEffect } from "react";
import { Button } from "@/components/ui/button";

export default function HomeError({
  error,
  unstable_retry,
}: {
  error: Error & { digest?: string };
  unstable_retry: () => void;
}) {
  useEffect(() => {
    console.error(error);
  }, [error]);

  return (
    <main className="mx-auto max-w-5xl space-y-4 px-4 py-10">
      <h2 className="text-xl font-semibold">Không kết nối được máy chủ</h2>
      <p className="text-muted-foreground">Vui lòng thử lại sau ít phút.</p>
      <Button onClick={() => unstable_retry()}>Thử lại</Button>
    </main>
  );
}
