"""ZPL-Render Enterprise Scenario — Properties, Native Events, Box + Barcode + QR & PNG Verification."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from zpl_render import ZplLabelBuilder

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with ZplLabelBuilder(lib_path) as lbl:
        lbl.on("field_added", lambda e: events.append(e.get("kind")))
        lbl.on("after_render", lambda e: events.append("rendered"))
        lbl.set_property("dpi", "203")
        lbl.add_box(20, 20, 760, 360, 4)
        lbl.add_text(40, 45, "DHL Express — Priority", 40, 40)
        lbl.add_barcode128(40, 120, 90, "00340434161094015902")
        lbl.add_qrcode(580, 110, 5, "https://renderlabels.com")
        zpl = lbl.to_zpl()
        png = lbl.render_png()
        assert "^XA" in zpl and "^BC" in zpl and png.startswith(b"\x89PNG") and len(events) >= 4
        print(f"PASS zpl-render enterprise: events={len(events)}, zpl={len(zpl)}B, png={len(png)}B")

if __name__ == "__main__":
    main()
