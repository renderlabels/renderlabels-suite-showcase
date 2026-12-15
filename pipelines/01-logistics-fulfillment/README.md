# Logistics & Fulfillment Pipeline (CleanEDI -> ZPL-Render + RenderCode -> CleanPDF)

> **DE:** Logistik- & Fulfillment-Pipeline (CleanEDI -> ZPL-Render + RenderCode -> CleanPDF)

Ingests UN/EDIFACT DESADV/ORDERS, generates 4x6" thermal ZPL shipping labels & GS1-128 SSCC barcodes, and archives a PDF/A-3b packing slip.

**Composed SDKs:** `cleanedi`, `zpl-render`, `rendercode`, `cleanpdf`

```bash
python pipelines/01-logistics-fulfillment/run_pipeline.py
```
