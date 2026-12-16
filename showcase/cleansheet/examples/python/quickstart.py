"""CleanSheet Quickstart — Real formula recalculation, XLSX & PDF 2.0 export."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleansheet import Workbook

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with Workbook(lib_path) as wb:
        wb.title = "Quickstart Invoice"
        ws = wb.sheet(0)
        ws["A1"].value = "100"
        ws["A2"].value = "=A1*1.19"
        wb.recalc()
        assert ws["A2"].value == "119", f"Unexpected A2={ws['A2'].value}"
        xlsx = wb.save("xlsx")
        assert xlsx.startswith(b"PK") and len(xlsx) > 1000
        print(f"PASS cleansheet quickstart: A2={ws['A2'].value}, xlsx={len(xlsx)}B")

if __name__ == "__main__":
    main()
