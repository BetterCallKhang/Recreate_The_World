import { describe, expect, it } from "vitest";

import { cn } from "@/core/lib/utils";

describe("cn", () => {
  it("gop class name va bo qua gia tri falsy", () => {
    expect(cn("base", false && "hidden", "active")).toBe("base active");
  });
});
