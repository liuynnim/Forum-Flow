"use client";

import { unstable_catchError as catchError, type ErrorInfo } from "next/error";
import { Button } from "@/components/ui/button";

function SectionErrorFallback(
  props: { message: string },
  { unstable_retry }: ErrorInfo,
) {
  return (
    <div className="space-y-3 rounded-xl border border-dashed p-6 text-sm text-muted-foreground">
      <p>{props.message}</p>
      <Button size="sm" variant="outline" onClick={() => unstable_retry()}>
        Thử lại
      </Button>
    </div>
  );
}

export default catchError(SectionErrorFallback);
