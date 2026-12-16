"""CleanPDF Enterprise Scenario — Properties, AcroForm Field & Native Cancel/Veto Events."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleanpdf import PdfDocumentBuilder

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with PdfDocumentBuilder(lib_path) as doc:
        doc.on("page_adding", lambda e: False if doc.page_count >= 1 else True)
        doc.on("page_added", lambda e: events.append("page_added"))
        doc.on("after_build", lambda e: events.append("after_build"))
        doc.title = "Enterprise Invoice 2026"
        doc.author = "RenderLabels Suite"
        p0 = doc.add_page()
        doc.add_page()  # vetoed because page_count >= 1
        doc.draw_text(p0, "INVOICE 2026-1042", 72, 760)
        doc.add_text_field(p0, "approver", 72, 700, 300, 724, "Approved")
        pdf = doc.build(compressed_xref=True)
        assert pdf.startswith(b"%PDF-") and doc.page_count == 1 and len(events) >= 2
        print(f"PASS cleanpdf enterprise: pages={doc.page_count}, veto=OK, events={len(events)}, pdf={len(pdf)}B")

if __name__ == "__main__":
    main()
