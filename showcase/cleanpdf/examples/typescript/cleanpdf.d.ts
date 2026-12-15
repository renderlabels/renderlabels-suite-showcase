/** CleanPDF TypeScript / WASM API Definitions */
export type CleanPdfEventName =
  | "page_adding"
  | "page_added"
  | "property_changed"
  | "field_added"
  | "attachment_added"
  | "before_build"
  | "after_build";

export interface CleanPdfEventPayload {
  [key: string]: unknown;
}

export type CleanPdfEventHandler = (payload: CleanPdfEventPayload) => boolean | void;

export interface PdfDocumentBuilder {
  readonly version: string;
  title: string;
  author: string;
  subject: string;
  readonly pageCount: number;
  on(event: CleanPdfEventName, handler: CleanPdfEventHandler): void;
  addPage(widthPt?: number, heightPt?: number): number;
  fillRect(page: number, x: number, y: number, w: number, h: number, r: number, g: number, b: number): void;
  drawText(page: number, text: string, x: number, y: number, font?: string, size?: number): void;
  addTextField(page: number, name: string, x0: number, y0: number, x1: number, y1: number, value?: string): void;
  build(compressedXref?: boolean): Uint8Array;
  close(): void;
}
