import { revalidateTag } from "next/cache";
import { NextRequest, NextResponse } from "next/server";

export async function POST(request: NextRequest) {
  const secret = request.headers.get("x-revalidate-secret");
  if (secret !== process.env.REVALIDATE_SECRET) {
    return NextResponse.json({ message: "Sai secret" }, { status: 401 });
  }
  const { tag } = await request.json();
  revalidateTag(tag, "max");
  return NextResponse.json({ revalidated: true, tag });
}
