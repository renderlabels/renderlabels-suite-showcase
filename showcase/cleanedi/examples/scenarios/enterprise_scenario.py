"""CleanEDI Enterprise Scenario — Multi-Segment EDIFACT Interchange with Segment Veto Event."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleanedi import EdiSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with EdiSession(lib_path) as edi:
        edi.on("segment_adding", lambda e: False if e.get("segment", "").startswith("BAD") else True)
        edi.on("segment_added", lambda e: events.append(e.get("segment")))
        edi.set_property("sender_id", "SENDER01")
        edi.add_segment("BGM+380+INV-2026+9")
        edi.add_segment("DTM+137:20261216:102")
        edi.add_segment("BAD+REJECTED")
        msg = edi.to_edifact()
        assert "BGM+380+INV-2026+9" in msg and "BAD+REJECTED" not in msg and len(events) == 2
        print(f"PASS cleanedi enterprise: segments={len(events)}, veto=OK, edifact={len(msg)}B")

if __name__ == "__main__":
    main()
