"""CleanSlides Quickstart — Real PPTX & PDF/UA-1 presentation generation."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from demo import Presentation

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with Presentation(lib_path) as pres:
        pres.title = "Quickstart Deck"
        s0 = pres.add_slide("Overview")
        pres.add_textbox(s0, "Zero-dependency Rust PPTX engine.", bold=True)
        pptx = pres.save("pptx")
        assert pptx.startswith(b"PK") and pres.slide_count == 1
        print(f"PASS cleanslides quickstart: slides={pres.slide_count}, pptx={len(pptx)}B")

if __name__ == "__main__":
    main()
