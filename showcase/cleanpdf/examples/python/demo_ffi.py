#!/usr/bin/env python3
"""CleanPDF 1.0 — Python ctypes Demo (PDF 2.0 Builder + AES-256 R6)."""
import ctypes, os
from pathlib import Path

class CleanPdfBuffer(ctypes.Structure):
    _fields_ = [("data", ctypes.c_void_p), ("len", ctypes.c_size_t)]

def main() -> None:
    lib_path = os.environ.get("CLEANPDF_LIB", "cleanpdf_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANPDF_LIB to cleanpdf_ffi.dll/.so (download: https://renderlabels.com/cleanpdf/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cleanpdf_builder_new.restype = ctypes.c_void_p
    lib.cleanpdf_builder_add_page.argtypes = [ctypes.c_void_p, ctypes.c_double, ctypes.c_double]
    lib.cleanpdf_builder_build.argtypes = [ctypes.c_void_p, ctypes.c_int32]
    lib.cleanpdf_builder_build.restype = CleanPdfBuffer
    lib.cleanpdf_free_buffer.argtypes = [CleanPdfBuffer]
    lib.cleanpdf_builder_free.argtypes = [ctypes.c_void_p]

    b = lib.cleanpdf_builder_new()
    lib.cleanpdf_builder_add_page(b, 595.28, 841.89)
    buf = lib.cleanpdf_builder_build(b, 1)
    Path("python_demo.pdf").write_bytes(ctypes.string_at(buf.data, buf.len))
    print(f"Wrote python_demo.pdf ({buf.len} bytes)")
    lib.cleanpdf_free_buffer(buf)
    lib.cleanpdf_builder_free(b)

if __name__ == "__main__":
    main()
