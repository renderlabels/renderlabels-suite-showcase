"""CleanOffice Enterprise Scenario — Properties, Native Cancel/Veto Events, Mail-Merge & PDF/UA-1."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleanoffice import Document

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with Document(lib_path) as doc:
        doc.title = "Master Service Agreement"
        doc.on("block_adding", lambda e: False if "FORBIDDEN" in e.get("text", "") else True)
        doc.on("block_added", lambda e: events.append(e))
        doc.add_heading(1, "Agreement")
        doc.add_paragraph("Prepared for {{customer}}.")
        doc.add_paragraph("FORBIDDEN_CLAUSE")  # vetoed
        doc.mail_merge({"customer": "ACME GmbH"})
        docx = doc.save("docx")
        pdf = doc.to_pdf()
        assert docx.startswith(b"PK") and pdf.startswith(b"%PDF-") and len(events) >= 1
        print(f"PASS cleanoffice enterprise: events={len(events)}, docx={len(docx)}B, pdf={len(pdf)}B")

if __name__ == "__main__":
    main()
