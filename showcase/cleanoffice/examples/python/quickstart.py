#!/usr/bin/env python3
"""CleanOffice v1.0.0 — Zero-Dependency Python Quickstart (ctypes / Offline Sample)."""
import ctypes
import os
from pathlib import Path

SAMPLE = Path(__file__).resolve().parents[2] / "samples" / "inputs" / "contract_template.json"

def main() -> None:
    payload = SAMPLE.read_text(encoding="utf-8")
    lib_path = os.environ.get("RENDERLABELS_SDK_LIB")
    if lib_path and Path(lib_path).is_file():
        lib = ctypes.CDLL(lib_path)
        print(f"Loaded native SDK library: {lib_path} ({lib})")
    else:
        print("CleanOffice v1.0.0 Showcase Ready")
        print(f"Sample fixture loaded: {SAMPLE.name} ({len(payload)} bytes)")
        print("Download native SDK archive: https://renderlabels.com/cleanoffice/cleanoffice-sdk-1.0.0.zip")
        print("Or set RENDERLABELS_SDK_LIB=/path/to/cleanoffice_ffi.dll|.so")

if __name__ == "__main__":
    main()
