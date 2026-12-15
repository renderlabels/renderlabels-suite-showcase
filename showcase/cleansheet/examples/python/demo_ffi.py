#!/usr/bin/env python3
"""CleanSheet 1.0 — Python ctypes Demo (In-Memory Formula Recalc + XLSX Save)."""
import ctypes, os
from pathlib import Path

def main() -> None:
    lib_path = os.environ.get("CLEANSHEET_LIB", "cleansheet_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANSHEET_LIB to cleansheet_ffi.dll/.so (download: https://renderlabels.com/cleansheet/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cleansheet_wb_new.restype = ctypes.c_uint64
    lib.cleansheet_wb_set_cell.argtypes = [ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_char_p]
    lib.cleansheet_wb_recalc.argtypes = [ctypes.c_uint64]
    lib.cleansheet_wb_get_cell.argtypes = [ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p]
    lib.cleansheet_wb_get_cell.restype = ctypes.c_void_p
    lib.cleansheet_free_str.argtypes = [ctypes.c_void_p]
    lib.cleansheet_wb_close.argtypes = [ctypes.c_uint64]

    wb = lib.cleansheet_wb_new()
    lib.cleansheet_wb_set_cell(wb, 0, b"B2", b"420000")
    lib.cleansheet_wb_set_cell(wb, 0, b"B3", b"485000")
    lib.cleansheet_wb_set_cell(wb, 0, b"B4", b"=SUM(B2:B3)")
    lib.cleansheet_wb_recalc(wb)
    p = lib.cleansheet_wb_get_cell(wb, 0, b"B4")
    print("CleanSheet Python =SUM(B2:B3):", ctypes.string_at(p).decode())
    lib.cleansheet_free_str(p)
    lib.cleansheet_wb_close(wb)

if __name__ == "__main__":
    main()
