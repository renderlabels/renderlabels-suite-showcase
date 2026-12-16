"""CleanOffice Quickstart — Real DOCX & Tagged PDF/UA-1 generation."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleanoffice import Document

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with Document(lib_path) as doc:
        doc.title = "Quickstart Contract"
        doc.add_heading(1, "1. Introduction")
        doc.add_paragraph("Generated offline by CleanOffice.")
        docx = doc.save("docx")
        assert docx.startswith(b"PK") and len(docx) > 1000
        print(f"PASS cleanoffice quickstart: docx={len(docx)}B")

if __name__ == "__main__":
    main()
