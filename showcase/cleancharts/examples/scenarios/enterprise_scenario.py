"""CleanCharts Enterprise Scenario — Native Events, Series Veto & 5-Pillar IBCS Audit."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleancharts import CleanChart

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with CleanChart(lib_path) as ch:
        ch.on("series_adding", lambda e: False if e.get("name") == "REJECT" else True)
        ch.on("series_added", lambda e: events.append(e.get("name")))
        ch.on("after_render", lambda e: events.append("rendered"))
        ch.title = "Quarterly ARR"
        ch.chart_type = "bar"
        ch.add_series("2026", [120, 145, 180, 210])
        ch.add_series("REJECT", [1, 2, 3])
        svg = ch.render_svg()
        audit = ch.audit_json()
        assert "<svg" in svg and "REJECT" not in events and len(audit) > 10
        print(f"PASS cleancharts enterprise: events={len(events)}, svg={len(svg)}B, audit={len(audit)}B")

if __name__ == "__main__":
    main()
