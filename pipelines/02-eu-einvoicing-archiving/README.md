# EU E-Invoicing & Long-Term Archiving (CleanSheet -> CleanInvoice -> CleanXML -> CleanCrypto)

> **DE:** EU-E-Rechnung & Langzeitarchivierung (CleanSheet -> CleanInvoice -> CleanXML -> CleanCrypto)

Transforms ERP billing spreadsheets into XRechnung 3.0 & ZUGFeRD 2.x PDF/A-3b, validates XSD/Schematron offline, and signs with ML-DSA-65 + CBOM.

**Composed SDKs:** `cleansheet`, `cleaninvoice`, `cleanxml`, `cleancrypto`

```bash
python pipelines/02-eu-einvoicing-archiving/run_pipeline.py
```
