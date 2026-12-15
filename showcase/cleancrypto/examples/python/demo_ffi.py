#!/usr/bin/env python3
"""CleanCrypto 1.0 — Python ctypes Demo (FIPS 203 ML-KEM-768 + FIPS 204 ML-DSA-65)."""
import ctypes, os
from pathlib import Path

def main() -> None:
    lib_path = os.environ.get("CLEANCRYPTO_LIB", "cleancrypto_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANCRYPTO_LIB to cleancrypto_ffi.dll/.so (download: https://renderlabels.com/cleancrypto/)")
        return
    lib = ctypes.CDLL(lib_path)
    pk, sk, ct, ss1, ss2 = (ctypes.create_string_buffer(n) for n in (1184, 2400, 1088, 32, 32))
    assert lib.cleancrypto_mlkem768_keygen(pk, 1184, sk, 2400) == 0
    assert lib.cleancrypto_mlkem768_encapsulate(pk, 1184, ct, 1088, ss1, 32) == 0
    assert lib.cleancrypto_mlkem768_decapsulate(sk, 2400, ct, 1088, ss2, 32) == 0
    assert ss1.raw == ss2.raw
    print("FIPS 203 ML-KEM-768 Key Exchange PASS:", ss1.raw.hex()[:16] + "...")

if __name__ == "__main__":
    main()
