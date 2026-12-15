#!/usr/bin/env python3
"""RenderLabels ZPL 2.0 — Complete Python ctypes Demo (PNG, SVG & PDF 2.0 at 300 DPI)."""
import ctypes, os
from pathlib import Path

ZPL = (
    "^XA^PW812^LL1218"
    "^FO40,40^A0N,42,42^FDRENDERLABELS 3PL LOGISTICS^FS"
    "^FO40,120^BY3^BCN,120,Y,N,N^FD003401234567890123^FS"
    "^FO540,120^BQN,2,6^FDQA,https://renderlabels.com/zpl-sdk/^FS^XZ"
)

def main() -> None:
    lib_path = os.environ.get("RENDERLABELS_ZPL_LIB", "ZPL-Render.dll")
    if not Path(lib_path).is_file():
        print(f"Set RENDERLABELS_ZPL_LIB to ZPL-Render.dll/.so (download: https://renderlabels.com/zpl-sdk/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.rl_zpl_version.restype = ctypes.c_char_p
    lib.rl_zpl_render_svg.argtypes = [ctypes.c_char_p, ctypes.c_uint32, ctypes.c_uint32, ctypes.c_uint32, ctypes.c_uint32, ctypes.POINTER(ctypes.c_void_p), ctypes.POINTER(ctypes.c_size_t)]
    lib.rl_zpl_render_svg.restype = ctypes.c_int
    lib.rl_zpl_free_bytes.argtypes = [ctypes.c_void_p, ctypes.c_size_t]

    out_ptr, out_len = ctypes.c_void_p(), ctypes.c_size_t()
    if lib.rl_zpl_render_svg(ZPL.encode(), 203, 300, 812, 1218, ctypes.byref(out_ptr), ctypes.byref(out_len)) == 0:
        try:
            svg = ctypes.string_at(out_ptr.value, out_len.value)
            Path("shipping_label.svg").write_bytes(svg)
            print(f"ZPL v{lib.rl_zpl_version().decode()} -> shipping_label.svg ({len(svg)} bytes)")
        finally:
            lib.rl_zpl_free_bytes(out_ptr, out_len)

if __name__ == "__main__":
    main()
