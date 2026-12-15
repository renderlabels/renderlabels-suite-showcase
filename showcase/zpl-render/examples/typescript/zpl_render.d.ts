/** ZPL-Render TypeScript / WASM API Definitions */
export type ZplEventName = "field_adding" | "field_added" | "property_changed" | "before_render" | "after_render";

export interface ZplLabelBuilder {
  readonly version: string;
  on(event: ZplEventName, handler: (payload: Record<string, unknown>) => boolean | void): void;
  setProperty(key: string, value: string): void;
  addText(x: number, y: number, text: string, height?: number, width?: number): void;
  addBox(x: number, y: number, w: number, h: number, thickness?: number): void;
  addBarcode128(x: number, y: number, height: number, data: string): void;
  addQrCode(x: number, y: number, mag: number, data: string): void;
  toZpl(): string;
  renderPng(): Uint8Array;
  close(): void;
}
