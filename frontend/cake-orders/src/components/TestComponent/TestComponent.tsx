import { MantineProvider } from "@mantine/core";
import type { ReactNode } from "react";
import { vi } from "vitest";

Object.defineProperty(window, "matchMedia", {
  writable: true,
  value: vi.fn().mockImplementation((query) => ({
    matches: false,
    media: query,
    onchange: null,
    addListener: vi.fn(), // Deprecated
    removeListener: vi.fn(), // Deprecated
    addEventListener: vi.fn(),
    removeEventListener: vi.fn(),
    dispatchEvent: vi.fn(),
  })),
});

const { useLocationMock, useNavigateMock, useParamsMock } = vi.hoisted(() => ({
  useLocationMock: vi.fn(),
  useNavigateMock: vi.fn(),
  useParamsMock: vi.fn(),
}));

export const [useLocationExport, useNavigateExport, useParamsExport] = [
  useLocationMock,
  useNavigateMock,
  useParamsMock,
];

vi.mock("react-router", () => {
  return {
    useLocation: () => useLocationMock,
    useNavigate: () => useNavigateMock,
    useParams: () => useParamsMock,
  };
});

export type TestComponentProps = {
  /**
   * sets the component children.
   */
  children?: ReactNode;
};

export function TestComponent({ children }: TestComponentProps) {
  return <MantineProvider>{children}</MantineProvider>;
}
