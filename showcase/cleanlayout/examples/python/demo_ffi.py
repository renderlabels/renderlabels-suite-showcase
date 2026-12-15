#!/usr/bin/env python3
"""CleanLayout 1.0 — Python ctypes Demo (Multi-Port Cycle + Containers + VAL-001..VAL-012)."""
import ctypes, json, os
from pathlib import Path

def main() -> None:
    lib_path = os.environ.get("CLEANLAYOUT_LIB", "cleanlayout_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANLAYOUT_LIB to cleanlayout_ffi.dll/.so (download: https://renderlabels.com/cleanlayout/)")
        return
    lib = ctypes.CDLL(lib_path)
    for fn in ("cl_layout_json", "cl_layout_svg", "cl_validate_json"):
        getattr(lib, fn).argtypes = [ctypes.c_char_p]
        getattr(lib, fn).restype = ctypes.c_void_p
    lib.cl_free_string.argtypes = [ctypes.c_void_p]

    graph = json.dumps({
        "schemaVersion": "1.0",
        "options": {"direction": "LR", "profile": "balanced", "edgeRoutingStyle": "roundedOrthogonal"},
        "nodes": [{"id": "a", "width": 120, "height": 60}, {"id": "b", "width": 140, "height": 80}],
        "edges": [{"id": "e1", "source": "a", "target": "b", "label": "flow"}],
    }).encode()
    p_svg = lib.cl_layout_svg(graph)
    Path("cleanlayout_demo.svg").write_text(ctypes.string_at(p_svg).decode(), encoding="utf-8")
    print("Wrote cleanlayout_demo.svg")
    lib.cl_free_string(p_svg)

if __name__ == "__main__":
    main()
