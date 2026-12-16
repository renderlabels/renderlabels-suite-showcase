"""ZPL-Render Quickstart — Real ZPL-II label build & PNG rendering."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from zpl_render import ZplLabelBuilder

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with ZplLabelBuilder(lib_path) as lbl:
        lbl.add_text(40, 40, "RenderLabels Quickstart")
        lbl.add_barcode128(40, 100, 80, "RL-2026-0001")
        zpl = lbl.to_zpl()
        png = lbl.render_png()
        assert "^XA" in zpl and png.startswith(b"\x89PNG")
        print(f"PASS zpl-render quickstart: zpl={len(zpl)}B, png={len(png)}B")

if __name__ == "__main__":
    main()
