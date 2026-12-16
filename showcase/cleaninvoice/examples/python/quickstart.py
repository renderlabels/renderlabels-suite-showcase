"""CleanInvoice Quickstart — Real EN 16931 invoice builder & JSON export."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleaninvoice import InvoiceBuilder

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with InvoiceBuilder(lib_path) as inv:
        inv.set_property("invoice_number", "INV-2026-001")
        inv.set_property("currency", "EUR")
        inv.add_line("Software License", 1.0, 990.0, 19.0)
        js = inv.export_json()
        assert "INV-2026-001" in js
        print(f"PASS cleaninvoice quickstart: json={len(js)}B")

if __name__ == "__main__":
    main()
