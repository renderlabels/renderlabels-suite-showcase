/** CleanEDI TypeScript / WASM API Definitions */
export type CleanEdiEventName = "segment_adding" | "segment_added" | "property_changed" | "before_serialize" | "after_serialize";

export interface EdiSession {
  readonly version: string;
  on(event: CleanEdiEventName, handler: (payload: Record<string, unknown>) => boolean | void): void;
  setProperty(key: string, value: string): void;
  addSegment(segment: string): void;
  toEdifact(): string;
  close(): void;
}
