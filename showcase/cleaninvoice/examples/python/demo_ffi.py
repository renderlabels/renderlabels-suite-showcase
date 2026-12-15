#!/usr/bin/env python3
"""CleanInvoice 1.0 — Python ctypes Demo (XRechnung 3.0 + ZUGFeRD 2.x PDF/A-3b)."""
import ctypes, os
from pathlib import Path

class CleanInvoiceBuffer(ctypes.Structure):
    _fields_ = [("data", ctypes.c_void_p), ("len", ctypes.c_size_t)]

def main() -> None:
    lib_path = os.environ.get("CLEANINVOICE_LIB", "cleaninvoice_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANINVOICE_LIB to cleaninvoice_ffi.dll/.so (download: https://renderlabels.com/cleaninvoice/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cleaninvoice_preset_json.argtypes = [ctypes.c_char_p]
    lib.cleaninvoice_preset_json.restype = CleanInvoiceBuffer
    lib.cleaninvoice_generate_zugferd_pdf.argtypes = [ctypes.c_void_p, ctypes.c_size_t, ctypes.c_char_p]
    lib.cleaninvoice_generate_zugferd_pdf.restype = CleanInvoiceBuffer
    lib.cleaninvoice_free_buffer.argtypes = [CleanInvoiceBuffer]

    preset = lib.cleaninvoice_preset_json(b"xrechnung_b2g")
    pdf = lib.cleaninvoice_generate_zugferd_pdf(preset.data, preset.len, b"de")
    Path("zugferd_demo.pdf").write_bytes(ctypes.string_at(pdf.data, pdf.len))
    print(f"Wrote zugferd_demo.pdf ({pdf.len} bytes)")
    lib.cleaninvoice_free_buffer(pdf)
    lib.cleaninvoice_free_buffer(preset)

if __name__ == "__main__":
    main()
