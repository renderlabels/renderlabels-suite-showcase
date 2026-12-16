"""CleanInvoice Enterprise Scenario — Multi-Line Invoice with Native Cancel/Veto Events."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleaninvoice import InvoiceBuilder

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with InvoiceBuilder(lib_path) as inv:
        inv.on("line_adding", lambda e: False if e.get("unit_price", 0) < 0 else True)
        inv.on("line_added", lambda e: events.append(e.get("description")))
        inv.set_property("invoice_number", "INV-2026-100")
        inv.set_property("currency", "EUR")
        inv.add_line("Enterprise OEM License", 2.0, 499.0, 19.0)
        inv.add_line("Invalid Negative Line", 1.0, -50.0, 19.0)  # vetoed
        js = inv.export_json()
        assert "INV-2026-100" in js and "Invalid Negative Line" not in js and len(events) >= 1
        print(f"PASS cleaninvoice enterprise: events={len(events)}, veto=OK, json={len(js)}B")

if __name__ == "__main__":
    main()
