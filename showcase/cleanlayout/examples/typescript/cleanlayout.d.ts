/** CleanLayout TypeScript / WASM API Definitions */
export interface CleanLayoutSession {
  readonly version: string;
  readonly revision: number;
  onEvent(handler: (eventCode: number, payload: Record<string, unknown>) => void): void;
  setProperty(targetType: "graph" | "node" | "edge", targetId: string, key: string, value: string): void;
  getProperty(targetType: "graph" | "node" | "edge", targetId: string, key: string): string;
  moveNode(nodeId: string, x: number, y: number): void;
  undo(): void;
  redo(): void;
  renderSvg(): string;
  exportGraphml(): string;
  exportDot(): string;
  close(): void;
}
