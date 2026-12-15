/** CleanCharts TypeScript / WASM API Definitions */
export type CleanChartsEventName =
  | "series_adding"
  | "series_added"
  | "point_appended"
  | "property_changed"
  | "before_render"
  | "after_render"
  | "audit_completed";

export interface CleanChart {
  readonly version: string;
  title: string;
  chartType: "bar" | "line" | "pie" | "area" | "scatter" | string;
  on(event: CleanChartsEventName, handler: (payload: Record<string, unknown>) => boolean | void): void;
  addSeries(name: string, values: number[]): void;
  renderSvg(): string;
  auditJson(): string;
  close(): void;
}
