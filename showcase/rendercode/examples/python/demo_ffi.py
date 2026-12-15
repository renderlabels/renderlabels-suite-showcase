#!/usr/bin/env python3
"""RenderCode 1.0 — Python ctypes Demo (GS1 DataMatrix + ISO Quality Audit + SVG/ZPL)."""
import ctypes, os
from pathlib import Path

class RenderCodeOptions(ctypes.Structure):
    _fields_ = [("ec_level", ctypes.c_uint8), ("quiet_zone", ctypes.c_int32), ("bar_height", ctypes.c_int32),
                ("row_height", ctypes.c_uint32), ("scale", ctypes.c_uint32), ("target_dpi", ctypes.c_uint32),
                ("bearer_bars", ctypes.c_uint8), ("rectangular", ctypes.c_uint8), ("show_text", ctypes.c_uint8)]

class RenderCodeBuffer(ctypes.Structure):
    _fields_ = [("ptr", ctypes.c_void_p), ("len", ctypes.c_size_t), ("width", ctypes.c_uint32),
                ("height", ctypes.c_uint32), ("stride", ctypes.c_uint32), ("status", ctypes.c_int32)]

def main() -> None:
    lib_path = os.environ.get("RENDERCODE_LIB", "rendercode.dll")
    if not Path(lib_path).is_file():
        print("Set RENDERCODE_LIB to rendercode.dll/.so (download: https://renderlabels.com/rendercode/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.rendercode_encode.argtypes = [ctypes.c_uint32, ctypes.c_char_p, ctypes.c_size_t, ctypes.POINTER(RenderCodeOptions)]
    lib.rendercode_encode.restype = ctypes.c_void_p
    lib.rendercode_render_svg.argtypes = [ctypes.c_void_p]
    lib.rendercode_render_svg.restype = RenderCodeBuffer
    lib.rendercode_free_buffer.argtypes = [RenderCodeBuffer]
    lib.rendercode_free_handle.argtypes = [ctypes.c_void_p]

    data = b"(01)04012345678901(17)281231(10)BATCH42"
    opts = RenderCodeOptions(0, -1, 0, 3, 4, 300, 0, 0, 1)
    h = lib.rendercode_encode(211, data, len(data), ctypes.byref(opts))
    try:
        buf = lib.rendercode_render_svg(h)
        svg = ctypes.string_at(buf.ptr, buf.len)
        Path("gs1_datamatrix.svg").write_bytes(svg)
        print(f"Wrote gs1_datamatrix.svg ({len(svg)} bytes)")
        lib.rendercode_free_buffer(buf)
    finally:
        lib.rendercode_free_handle(h)

if __name__ == "__main__":
    main()
