#!/usr/bin/env python3
"""CleanEDI 1.0 — Python ctypes Demo (UN/EDIFACT Parse + CONTRL Acknowledgement)."""
import ctypes, os
from pathlib import Path

def main() -> None:
    lib_path = os.environ.get("CLEANEDI_LIB", "cleanedi_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANEDI_LIB to cleanedi_ffi.dll/.so (download: https://renderlabels.com/cleanedi/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cleanedi_generate_contrl.argtypes = [ctypes.c_char_p, ctypes.c_size_t]
    lib.cleanedi_generate_contrl.restype = ctypes.c_void_p
    lib.cleanedi_free_string.argtypes = [ctypes.c_void_p]
    edi = b"UNA:+.? 'UNB+UNOC:3+4012345000009:14+4098765000001:14+261215:1030+00000001'UNH+1+DESADV:D:96A:UN'UNT+2+1'UNZ+1+00000001'"
    ptr = lib.cleanedi_generate_contrl(edi, len(edi))
    print(ctypes.string_at(ptr).decode())
    lib.cleanedi_free_string(ptr)

if __name__ == "__main__":
    main()
