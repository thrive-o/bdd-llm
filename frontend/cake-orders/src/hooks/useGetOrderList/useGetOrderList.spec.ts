import { cleanup } from "@testing-library/react";
import { afterEach, describe, it } from "vitest";

describe("useGetOrderList", () => {
  afterEach(cleanup);

  it.todo("should fetch data from the /v1/orders endpoint", () => {});
});

export function useGetOrderList() {
  return [];
}
