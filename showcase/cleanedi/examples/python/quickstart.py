"""CleanEDI Quickstart — Real UN/EDIFACT message builder."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleanedi import EdiSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with EdiSession(lib_path) as edi:
        edi.set_property("sender_id", "SENDER01")
        edi.add_segment("BGM+380+INV-2026+9")
        msg = edi.to_edifact()
        assert "BGM+380+INV-2026+9" in msg
        print(f"PASS cleanedi quickstart: edifact={len(msg)}B")

if __name__ == "__main__":
    main()
