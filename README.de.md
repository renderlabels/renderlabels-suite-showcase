<p align="right">
  <a href="./README.md">🇺🇸 English</a> · <strong>🇩🇪 Deutsch</strong>
</p>

# RenderLabels SDK Suite — Offizieller Public Showcase Hub (12 Native Rust & WASM SDKs)

[![RenderLabels Website](https://img.shields.io/badge/Website-renderlabels.com-0f766e)](https://renderlabels.com/de/)
[![SDKs](https://img.shields.io/badge/Suite-12%20Native%20Rust%20SDKs-0f4c81)](https://renderlabels.com/products/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/renderlabels-suite.cdx.json)
[![License](https://img.shields.io/badge/Showcase%20Code-MIT-64748b)](./LICENSE)

> **12 Zero-Copyleft Native Rust, C-ABI & WebAssembly B2B SDKs** — 100 % Air-Gap-fähig, deterministisch, Offline-Ed25519-lizenziert und mit maschinenlesbaren **BSI TR-03183-2 CycloneDX 1.6 SBOMs**.

## Schnellstart (Alle 12 Module mit einem Befehl klonen)

```bash
git clone --recurse-submodules https://github.com/renderlabels/renderlabels-suite-showcase.git
cd renderlabels-suite-showcase
```

## Architektur-Topologie (Umbrella Hub + 12 Submodule)

```mermaid
flowchart TD
    Hub["🌐 renderlabels-suite-showcase<br/>(Public Umbrella Hub + 5 Cross-SDK Pipelines + 12 Git Submodules)"]
    Hub --> M1["modules/zpl-render<br/>renderlabels-zpl-showcase"]
    Hub --> M2["modules/rendercode<br/>rendercode-barcode-showcase"]
    Hub --> M3["modules/cleanpdf<br/>cleanpdf-showcase"]
    Hub --> M4["modules/cleaninvoice<br/>cleaninvoice-showcase"]
    Hub --> M5["modules/cleanedi<br/>cleanedi-showcase"]
    Hub --> M6["modules/cleanxml<br/>cleanxml-showcase"]
    Hub --> M7["modules/cleansheet<br/>cleansheet-showcase"]
    Hub --> M8["modules/cleanoffice<br/>cleanoffice-showcase"]
    Hub --> M9["modules/cleanslides<br/>cleanslides-showcase"]
    Hub --> M10["modules/cleancrypto<br/>cleancrypto-showcase"]
    Hub --> M11["modules/cleancharts<br/>cleancharts-showcase"]
    Hub --> M12["modules/cleanlayout<br/>cleanlayout-showcase"]
```

## Master-Katalog aller 12 Public Showcase Sub-Repositories

| # | Showcase-Repository | Submodul-Pfad | Offizielle Links | Fokus |
|---|---|---|---|---|
| 1 | [**RenderLabels ZPL 2.0**](https://github.com/renderlabels/renderlabels-zpl-showcase) (`v2.0.0`) | `modules/zpl-render` | [Product](https://renderlabels.com/de/zpl-sdk/) · [Manual](https://renderlabels.com/zpl-sdk/manual.html) · [Playground](https://renderlabels.com/) | Zero-Dependency Natives Rust & WebAssembly ZPL II Thermodruck-Etiketten-SDK & Cloud REST API |
| 2 | [**RenderCode**](https://github.com/renderlabels/rendercode-barcode-showcase) (`v1.0.0`) | `modules/rendercode` | [Product](https://renderlabels.com/de/rendercode/) · [Manual](https://renderlabels.com/rendercode/manual.html) · [Playground](https://renderlabels.com/rendercode/#playground) | Clean-Room Zero-Dependency Rust 1D/2D Barcode-SDK — 73 Symbologien & GS1/EPC/Swiss-QR-Profile |
| 3 | [**CleanPDF**](https://github.com/renderlabels/cleanpdf-showcase) (`v1.0.0`) | `modules/cleanpdf` | [Product](https://renderlabels.com/de/cleanpdf/) · [Manual](https://renderlabels.com/cleanpdf/manual.html) · [Playground](https://renderlabels.com/cleanpdf/#playground) | Zero-Dependency Rust ISO 32000-2 PDF 2.0, veraPDF-geprüftes PDF/A-3b & AES-256 R6 Sicherheits-SDK |
| 4 | [**CleanInvoice**](https://github.com/renderlabels/cleaninvoice-showcase) (`v1.0.0`) | `modules/cleaninvoice` | [Product](https://renderlabels.com/de/cleaninvoice/) · [Manual](https://renderlabels.com/cleaninvoice/manual.html) · [Playground](https://renderlabels.com/cleaninvoice/#playground) | Zero-Dependency Rust EN 16931, XRechnung 3.0 & ZUGFeRD 2.x / Factur-X Hybrid-PDF/A-3b SDK |
| 5 | [**CleanEDI**](https://github.com/renderlabels/cleanedi-showcase) (`v1.0.0`) | `modules/cleanedi` | [Product](https://renderlabels.com/de/cleanedi/) · [Manual](https://renderlabels.com/cleanedi/manual.html) · [Playground](https://renderlabels.com/cleanedi/#playground) | Zero-Dependency Rust UN/EDIFACT (ISO 9735) & OpenPeppol BIS 3.0 Offline EDI-SDK |
| 6 | [**CleanXML**](https://github.com/renderlabels/cleanxml-showcase) (`v1.0.0`) | `modules/cleanxml` | [Product](https://renderlabels.com/de/cleanxml/) · [Manual](https://renderlabels.com/cleanxml/manual.html) · [Playground](https://renderlabels.com/cleanxml/#playground) | Zero-Dependency Rust XML 1.0/1.1, C14N, XSD 1.1, RELAX NG, XPath/XQuery 3.1 & XSLT 3.0 SDK |
| 7 | [**CleanSheet**](https://github.com/renderlabels/cleansheet-showcase) (`v1.0.0`) | `modules/cleansheet` | [Product](https://renderlabels.com/de/cleansheet/) · [Manual](https://renderlabels.com/cleansheet/manual.html) · [Playground](https://renderlabels.com/cleansheet/#playground) | Zero-Dependency Rust Tabellenkalkulations- & Formel-Engine (XLSX, XLSB, XLS, ODS, CSV, 162 Funktionen) |
| 8 | [**CleanOffice**](https://github.com/renderlabels/cleanoffice-showcase) (`v1.0.0`) | `modules/cleanoffice` | [Product](https://renderlabels.com/de/cleanoffice/) · [Manual](https://renderlabels.com/cleanoffice/manual.html) · [Playground](https://renderlabels.com/cleanoffice/#playground) | Zero-Dependency Rust Textverarbeitung, Serienbrief & barrierefreies PDF/UA-1 SDK (DOCX/ODT/RTF/MD) |
| 9 | [**CleanSlides**](https://github.com/renderlabels/cleanslides-showcase) (`v1.0.0`) | `modules/cleanslides` | [Product](https://renderlabels.com/de/cleanslides/) · [Manual](https://renderlabels.com/cleanslides/manual.html) · [Playground](https://renderlabels.com/cleanslides/#playground) | Zero-Dependency Rust Präsentations-, Deck-Merge- & barrierefreies PDF/UA-1 SDK (PPTX, ODP 1.4) |
| 10 | [**CleanCrypto**](https://github.com/renderlabels/cleancrypto-showcase) (`v1.0.0`) | `modules/cleancrypto` | [Product](https://renderlabels.com/de/cleancrypto/) · [Manual](https://renderlabels.com/cleancrypto/manual.html) · [Playground](https://renderlabels.com/cleancrypto/#capabilities) | Natives Rust Post-Quanten-Kryptografie- (FIPS 203/204/205), Hybrid- & CycloneDX-1.6-CBOM-SDK |
| 11 | [**CleanCharts**](https://github.com/renderlabels/cleancharts-showcase) (`v1.0.0`) | `modules/cleancharts` | [Product](https://renderlabels.com/de/cleancharts/) · [Manual](https://renderlabels.com/cleancharts/manual.html) · [Playground](https://renderlabels.com/cleancharts/#playground) | Zero-Dependency Rust Analytics, 41 ISO/DIN/IBCS-Visualtypen & 5-Säulen-Normen-Auditor-SDK |
| 12 | [**CleanLayout**](https://github.com/renderlabels/cleanlayout-showcase) (`v1.0.0`) | `modules/cleanlayout` | [Product](https://renderlabels.com/de/cleanlayout/) · [Manual](https://renderlabels.com/cleanlayout/manual.html) · [Playground](https://renderlabels.com/cleanlayout/#playground) | Zero-Dependency Rust Automatisches Graph-Layout, Constraint-Solver, A*-Hindernis-Router & Validator-SDK |

## 5 Branchenübergreifende Cross-SDK Enterprise-Pipelines

| Pipeline | Szenario | Beteiligte SDKs |
|---|---|---|
| [`pipelines/01-logistics-fulfillment`](./pipelines/01-logistics-fulfillment/README.md) | **Logistik- & Fulfillment-Pipeline (CleanEDI -> ZPL-Render + RenderCode -> CleanPDF)** | `cleanedi + zpl-render + rendercode + cleanpdf` |
| [`pipelines/02-eu-einvoicing-archiving`](./pipelines/02-eu-einvoicing-archiving/README.md) | **EU-E-Rechnung & Langzeitarchivierung (CleanSheet -> CleanInvoice -> CleanXML -> CleanCrypto)** | `cleansheet + cleaninvoice + cleanxml + cleancrypto` |
| [`pipelines/03-executive-ibcs-reporting`](./pipelines/03-executive-ibcs-reporting/README.md) | **Executive-IBCS-Reporting-Suite (CleanSheet -> CleanCharts -> CleanOffice + CleanSlides)** | `cleansheet + cleancharts + cleanoffice + cleanslides` |
| [`pipelines/04-post-quantum-cbom-audit`](./pipelines/04-post-quantum-cbom-audit/README.md) | **Post-Quanten-Kryptografie- & CBOM-Audit (CleanCrypto -> CleanCharts -> CleanPDF)** | `cleancrypto + cleancharts + cleanpdf` |
| [`pipelines/05-workflow-graph-layout-automation`](./pipelines/05-workflow-graph-layout-automation/README.md) | **Workflow- & Diagramm-Layout-Automation (CleanLayout -> CleanXML GraphML -> CleanPDF + CleanSlides)** | `cleanlayout + cleanxml + cleanpdf + cleanslides` |

## Sicherheit, IP-Grenze & Lizenzierung

- Dieses öffentliche Hub-Repository und alle 12 Sub-Repositories enthalten **ausschließlich MIT-lizenzierte Demo-Skripte, synthetische Beispieldaten und gerenderte SVG-Vorschauen**.
- Proprietärer Rust-Core-Quellcode und private Signaturschlüssel sind **niemals** Teil öffentlicher Repositories.
- **Kommerzielle Lizenzen & 14-Tage-Testkeys:** https://renderlabels.com/pricing.html
- **Trust Center & Master-SBOM:** https://renderlabels.com/trust.html

## Direkte Mehrsprachige Codebeispiele (`showcase/`)

Jedes SDK unten enthält **compiler-geprüfte** Codebeispiele in **C (C99), C++ (C++17), C# (.NET 8), VB.NET (.NET 8), Python (ctypes), PHP 8 (FFI) & Java** inklusive der echten C-ABI-Header (`include/*.h`) direkt in diesem Repository:

- **RenderLabels ZPL 2.0 (`v2.0.0`):** [`showcase/zpl-render/`](./showcase/zpl-render/README.md) — [C](./showcase/zpl-render/examples/c/demo.c) · [C++](./showcase/zpl-render/examples/cpp/demo.cpp) · [C#](./showcase/zpl-render/examples/csharp/Program.cs) · [VB.NET](./showcase/zpl-render/examples/vbnet/Program.vb) · [Python](./showcase/zpl-render/examples/python/demo_ffi.py) · [PHP](./showcase/zpl-render/examples/php/demo.php) · [Java](./showcase/zpl-render/examples/java/)
- **RenderCode (`v1.0.0`):** [`showcase/rendercode/`](./showcase/rendercode/README.md) — [C](./showcase/rendercode/examples/c/demo.c) · [C++](./showcase/rendercode/examples/cpp/demo.cpp) · [C#](./showcase/rendercode/examples/csharp/Program.cs) · [VB.NET](./showcase/rendercode/examples/vbnet/Program.vb) · [Python](./showcase/rendercode/examples/python/demo_ffi.py) · [PHP](./showcase/rendercode/examples/php/demo.php) · [Java](./showcase/rendercode/examples/java/)
- **CleanPDF (`v1.0.0`):** [`showcase/cleanpdf/`](./showcase/cleanpdf/README.md) — [C](./showcase/cleanpdf/examples/c/demo.c) · [C++](./showcase/cleanpdf/examples/cpp/demo.cpp) · [C#](./showcase/cleanpdf/examples/csharp/Program.cs) · [VB.NET](./showcase/cleanpdf/examples/vbnet/Program.vb) · [Python](./showcase/cleanpdf/examples/python/demo_ffi.py) · [PHP](./showcase/cleanpdf/examples/php/demo.php) · [Java](./showcase/cleanpdf/examples/java/)
- **CleanInvoice (`v1.0.0`):** [`showcase/cleaninvoice/`](./showcase/cleaninvoice/README.md) — [C](./showcase/cleaninvoice/examples/c/demo.c) · [C++](./showcase/cleaninvoice/examples/cpp/demo.cpp) · [C#](./showcase/cleaninvoice/examples/csharp/Program.cs) · [VB.NET](./showcase/cleaninvoice/examples/vbnet/Program.vb) · [Python](./showcase/cleaninvoice/examples/python/demo_ffi.py) · [PHP](./showcase/cleaninvoice/examples/php/demo.php) · [Java](./showcase/cleaninvoice/examples/java/)
- **CleanEDI (`v1.0.0`):** [`showcase/cleanedi/`](./showcase/cleanedi/README.md) — [C](./showcase/cleanedi/examples/c/demo.c) · [C++](./showcase/cleanedi/examples/cpp/demo.cpp) · [C#](./showcase/cleanedi/examples/csharp/Program.cs) · [VB.NET](./showcase/cleanedi/examples/vbnet/Program.vb) · [Python](./showcase/cleanedi/examples/python/demo_ffi.py) · [PHP](./showcase/cleanedi/examples/php/demo.php) · [Java](./showcase/cleanedi/examples/java/)
- **CleanXML (`v1.0.0`):** [`showcase/cleanxml/`](./showcase/cleanxml/README.md) — [C](./showcase/cleanxml/examples/c/demo.c) · [C++](./showcase/cleanxml/examples/cpp/demo.cpp) · [C#](./showcase/cleanxml/examples/csharp/Program.cs) · [VB.NET](./showcase/cleanxml/examples/vbnet/Program.vb) · [Python](./showcase/cleanxml/examples/python/demo_ffi.py) · [PHP](./showcase/cleanxml/examples/php/demo.php) · [Java](./showcase/cleanxml/examples/java/)
- **CleanSheet (`v1.0.0`):** [`showcase/cleansheet/`](./showcase/cleansheet/README.md) — [C](./showcase/cleansheet/examples/c/demo.c) · [C++](./showcase/cleansheet/examples/cpp/demo.cpp) · [C#](./showcase/cleansheet/examples/csharp/Program.cs) · [VB.NET](./showcase/cleansheet/examples/vbnet/Program.vb) · [Python](./showcase/cleansheet/examples/python/demo_ffi.py) · [PHP](./showcase/cleansheet/examples/php/demo.php) · [Java](./showcase/cleansheet/examples/java/)
- **CleanOffice (`v1.0.0`):** [`showcase/cleanoffice/`](./showcase/cleanoffice/README.md) — [C](./showcase/cleanoffice/examples/c/demo.c) · [C++](./showcase/cleanoffice/examples/cpp/demo.cpp) · [C#](./showcase/cleanoffice/examples/csharp/Program.cs) · [VB.NET](./showcase/cleanoffice/examples/vbnet/Program.vb) · [Python](./showcase/cleanoffice/examples/python/demo_ffi.py) · [PHP](./showcase/cleanoffice/examples/php/demo.php) · [Java](./showcase/cleanoffice/examples/java/)
- **CleanSlides (`v1.0.0`):** [`showcase/cleanslides/`](./showcase/cleanslides/README.md) — [C](./showcase/cleanslides/examples/c/demo.c) · [C++](./showcase/cleanslides/examples/cpp/demo.cpp) · [C#](./showcase/cleanslides/examples/csharp/Program.cs) · [VB.NET](./showcase/cleanslides/examples/vbnet/Program.vb) · [Python](./showcase/cleanslides/examples/python/demo_ffi.py) · [PHP](./showcase/cleanslides/examples/php/demo.php) · [Java](./showcase/cleanslides/examples/java/)
- **CleanCrypto (`v1.0.0`):** [`showcase/cleancrypto/`](./showcase/cleancrypto/README.md) — [C](./showcase/cleancrypto/examples/c/demo.c) · [C++](./showcase/cleancrypto/examples/cpp/demo.cpp) · [C#](./showcase/cleancrypto/examples/csharp/Program.cs) · [VB.NET](./showcase/cleancrypto/examples/vbnet/Program.vb) · [Python](./showcase/cleancrypto/examples/python/demo_ffi.py) · [PHP](./showcase/cleancrypto/examples/php/demo.php) · [Java](./showcase/cleancrypto/examples/java/)
- **CleanCharts (`v1.0.0`):** [`showcase/cleancharts/`](./showcase/cleancharts/README.md) — [C](./showcase/cleancharts/examples/c/demo.c) · [C++](./showcase/cleancharts/examples/cpp/demo.cpp) · [C#](./showcase/cleancharts/examples/csharp/Program.cs) · [VB.NET](./showcase/cleancharts/examples/vbnet/Program.vb) · [Python](./showcase/cleancharts/examples/python/demo_ffi.py) · [PHP](./showcase/cleancharts/examples/php/demo.php) · [Java](./showcase/cleancharts/examples/java/)
- **CleanLayout (`v1.0.0`):** [`showcase/cleanlayout/`](./showcase/cleanlayout/README.md) — [C](./showcase/cleanlayout/examples/c/demo.c) · [C++](./showcase/cleanlayout/examples/cpp/demo.cpp) · [C#](./showcase/cleanlayout/examples/csharp/Program.cs) · [VB.NET](./showcase/cleanlayout/examples/vbnet/Program.vb) · [Python](./showcase/cleanlayout/examples/python/demo_ffi.py) · [PHP](./showcase/cleanlayout/examples/php/demo.php) · [Java](./showcase/cleanlayout/examples/java/)
