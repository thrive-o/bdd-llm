import { cleanup, render } from "@testing-library/react";
import { afterEach, beforeEach, describe, it } from "vitest";
import { TestComponent } from "../TestComponent/TestComponent";
import { OrderList } from "./OrderList";

describe("Order List", () => {
  afterEach(cleanup);

  let rendered: ReturnType<typeof render>;
  beforeEach(() => {
    rendered = render(<RenderOrderList />);
  });

  describe("View recent orders on the orders page", () => {
    it.todo("should display the order number for each order", () => {});

    it.todo("should display the date for each order", () => {});

    it.todo("should display the total amount for each order", () => {});
  });

  describe("No recent orders available", () => {
    it.todo(
      "should display a message when user has no recent orders",
      () => {}
    );

    it.todo(
      "should not display the order list when there are no orders",
      () => {}
    );
  });
});

function RenderOrderList() {
  return (
    <TestComponent>
      <OrderList />
    </TestComponent>
  );
}
