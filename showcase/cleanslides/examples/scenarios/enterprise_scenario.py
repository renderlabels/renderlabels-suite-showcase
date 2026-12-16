"""CleanSlides Enterprise Scenario — Native Cancel/Veto Events, Multi-Slide Deck & PDF/UA-1 Export."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from demo import Presentation

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    seen = []
    with Presentation(lib_path) as pres:
        pres.title = "Q4 Board Deck"
        pres.on("slide_adding", lambda e: False if e.get("title") == "VETO" else True)
        pres.on("slide_added", lambda e: seen.append(e["title"]))
        s0 = pres.add_slide("Executive Summary")
        pres.add_textbox(s0, "ARR +42% YoY", bold=True)
        pres.add_slide("VETO")  # vetoed
        assert pres.slide_count == 1
        pptx = pres.save("pptx")
        pdf = pres.to_pdf(2, 0)
        assert pptx.startswith(b"PK") and pdf.startswith(b"%PDF-") and len(seen) == 1
        print(f"PASS cleanslides enterprise: slides={pres.slide_count}, veto=OK, pptx={len(pptx)}B, pdf={len(pdf)}B")

if __name__ == "__main__":
    main()
