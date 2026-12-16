"""RenderCode Enterprise Scenario — Multi-Symbology Encoding with Native Events."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from rendercode import BarcodeSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with BarcodeSession(lib_path) as bc:
        bc.on("before_encode", lambda e: events.append("before"))
        bc.on("after_encode", lambda e: events.append("after"))
        bc.set_property("symbology", "code128")
        bc.set_property("data", "RENDERCODE-2026-9910")
        svg = bc.render_svg()
        png = bc.render_png()
        assert "<svg" in svg and png.startswith(b"\x89PNG") and len(events) >= 2
        print(f"PASS rendercode enterprise: events={len(events)}, svg={len(svg)}B, png={len(png)}B")

if __name__ == "__main__":
    main()
