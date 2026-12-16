"""RenderCode Quickstart — Real QR & Code128 SVG/PNG barcode generation."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from rendercode import BarcodeSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with BarcodeSession(lib_path) as bc:
        bc.set_property("symbology", "qr")
        bc.set_property("data", "https://renderlabels.com")
        svg = bc.render_svg()
        png = bc.render_png()
        assert "<svg" in svg and png.startswith(b"\x89PNG")
        print(f"PASS rendercode quickstart: svg={len(svg)}B, png={len(png)}B")

if __name__ == "__main__":
    main()
