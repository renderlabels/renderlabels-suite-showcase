#!/usr/bin/env python3
"""CleanXML 1.0 — Python ctypes Demo (XPath 3.1 + Exclusive C14N)."""
import ctypes, os
from pathlib import Path

def main() -> None:
    lib_path = os.environ.get("CLEANXML_LIB", "cleanxml_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANXML_LIB to cleanxml_ffi.dll/.so (download: https://renderlabels.com/cleanxml/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cleanxml_xpath_json.argtypes = [ctypes.c_char_p, ctypes.c_size_t, ctypes.c_char_p, ctypes.c_size_t, ctypes.c_int]
    lib.cleanxml_xpath_json.restype = ctypes.c_void_p
    lib.cleanxml_free_string.argtypes = [ctypes.c_void_p]
    xml, expr = b"<order id='ORD-2026'><item price='990.00'/></order>", b"//item/@price"
    p = lib.cleanxml_xpath_json(xml, len(xml), expr, len(expr), 31)
    print(ctypes.string_at(p).decode())
    lib.cleanxml_free_string(p)

if __name__ == "__main__":
    main()
