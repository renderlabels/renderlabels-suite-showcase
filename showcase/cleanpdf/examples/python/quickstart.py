"""CleanPDF Quickstart — Real ISO 32000-2 PDF 2.0 generation."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleanpdf import PdfDocumentBuilder

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with PdfDocumentBuilder(lib_path) as doc:
        doc.title = "Quickstart PDF 2.0"
        pg = doc.add_page()
        doc.draw_text(pg, "Hello from CleanPDF!", 72, 760)
        pdf = doc.build()
        assert pdf.startswith(b"%PDF-") and doc.page_count == 1
        print(f"PASS cleanpdf quickstart: pages={doc.page_count}, pdf={len(pdf)}B")

if __name__ == "__main__":
    main()
