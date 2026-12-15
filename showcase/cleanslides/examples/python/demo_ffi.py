#!/usr/bin/env python3
"""CleanSlides 1.0 — Python ctypes Demo (PPTX -> Tagged PDF/UA-1 4-Up Handout)."""
import ctypes, os
from pathlib import Path

class CsBytes(ctypes.Structure):
    _fields_ = [("ptr", ctypes.c_void_p), ("len", ctypes.c_size_t), ("err", ctypes.c_void_p)]

def main() -> None:
    lib_path = os.environ.get("CLEANSLIDES_LIB", "cleanslides_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANSLIDES_LIB to cleanslides_ffi.dll/.so (download: https://renderlabels.com/cleanslides/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cleanslides_create_demo_pptx.restype = CsBytes
    lib.cleanslides_render_pdf.argtypes = [ctypes.c_void_p, ctypes.c_size_t, ctypes.c_int32, ctypes.c_int32]
    lib.cleanslides_render_pdf.restype = CsBytes
    lib.cleanslides_free_bytes.argtypes = [CsBytes]
    pptx = lib.cleanslides_create_demo_pptx()
    pdf = lib.cleanslides_render_pdf(pptx.ptr, pptx.len, 2, 3)
    Path("board_handout_pdfua1.pdf").write_bytes(ctypes.string_at(pdf.ptr, pdf.len))
    print(f"Wrote board_handout_pdfua1.pdf ({pdf.len} bytes)")
    lib.cleanslides_free_bytes(pdf)
    lib.cleanslides_free_bytes(pptx)

if __name__ == "__main__":
    main()
