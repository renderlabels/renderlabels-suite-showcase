/** RenderCode TypeScript / WASM API Definitions */
export type RenderCodeEventName = "before_encode" | "after_encode" | "property_changed";

export interface BarcodeSession {
  readonly version: string;
  on(event: RenderCodeEventName, handler: (payload: Record<string, unknown>) => boolean | void): void;
  setProperty(key: "symbology" | "data" | "scale" | "margin" | string, value: string): void;
  renderSvg(): string;
  renderPng(): Uint8Array;
  close(): void;
}
