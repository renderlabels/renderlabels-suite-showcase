"""CleanSheet Enterprise Scenario — Native Cancel/Veto Events, Custom UDF, Charts, Sparklines & Comments."""
import io, sys, zipfile
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleansheet import Workbook

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with Workbook(lib_path) as wb:
        wb.title = "Q4 Board Financials"
        wb.author = "Controlling"
        wb.on("cell_changing", lambda e: False if e.get("new_value") == "BLOCKED" else True)
        wb.on("cell_changed", lambda e: events.append(e["a1"]))
        wb.register_udf("DOUBLE_PLUS", lambda a, b: float(a) * 2.0 + float(b))
        ws = wb.sheet(0)
        ws["A1"].value = "Q1"; ws["B1"].value = "100"; ws["B1"].comment = "Audited"
        ws["A2"].value = "Q2"; ws["B2"].value = "=DOUBLE_PLUS(B1, 19)"
        ws["B3"].value = "BLOCKED"  # vetoed by event handler
        ws.add_chart("column", "Quarterly Revenue", "B1:B2", "D1", "J12", "A1:A2")
        ws.add_sparkline("line", "B1:B2", "C1", "#16A34A")
        wb.recalc()
        assert ws["B2"].value == "219", f"UDF failed: {ws['B2'].value}"
        assert ws["B3"].value == "", f"Veto failed: {ws['B3'].value}"
        xlsx = wb.save("xlsx")
        pdf = wb.to_pdf()
        with zipfile.ZipFile(io.BytesIO(xlsx)) as zf:
            names = set(zf.namelist())
            assert "xl/comments1.xml" in names and "xl/charts/chart1.xml" in names
        assert pdf.startswith(b"%PDF-") and len(events) >= 4
        print(f"PASS cleansheet enterprise: UDF=219, veto=OK, events={len(events)}, xlsx={len(xlsx)}B, pdf={len(pdf)}B")

if __name__ == "__main__":
    main()
