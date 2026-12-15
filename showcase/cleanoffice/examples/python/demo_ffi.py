#!/usr/bin/env python3
"""CleanOffice 1.0 — Python ctypes Demo (DOCX -> Tagged PDF/UA-1)."""
import ctypes, os
from pathlib import Path

class CoBytes(ctypes.Structure):
    _fields_ = [("ptr", ctypes.c_void_p), ("len", ctypes.c_size_t), ("cap", ctypes.c_size_t), ("status", ctypes.c_int)]

def main() -> None:
    lib_path = os.environ.get("CLEANOFFICE_LIB", "cleanoffice_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANOFFICE_LIB to cleanoffice_ffi.dll/.so (download: https://renderlabels.com/cleanoffice/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cleanoffice_create_demo_docx.restype = CoBytes
    lib.cleanoffice_render_pdf.argtypes = [ctypes.c_void_p, ctypes.c_size_t, ctypes.c_int]
    lib.cleanoffice_render_pdf.restype = CoBytes
    lib.cleanoffice_free_bytes.argtypes = [CoBytes]

    docx = lib.cleanoffice_create_demo_docx()
    pdfua = lib.cleanoffice_render_pdf(docx.ptr, docx.len, 2)
    Path("contract_pdfua1.pdf").write_bytes(ctypes.string_at(pdfua.ptr, pdfua.len))
    print(f"Wrote contract_pdfua1.pdf ({pdfua.len} bytes)")
    lib.cleanoffice_free_bytes(pdfua)
    lib.cleanoffice_free_bytes(docx)

if __name__ == "__main__":
    main()
