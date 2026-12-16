"""CleanXML Enterprise Scenario — Budget Properties, Native Events & Multi-Query XPath 3.1."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleanxml import XmlSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    events = []
    with XmlSession(lib_path) as xs:
        xs.on("document_loaded", lambda e: events.append("loaded"))
        xs.on("xpath_evaluated", lambda e: events.append("xpath"))
        xs.set_property("max_depth", "64")
        xs.load("<invoice><line price='19.50'/><line price='22.50'/></invoice>")
        xp = xs.xpath("count(//line)")
        assert "2" in xp and len(events) >= 2
        print(f"PASS cleanxml enterprise: events={len(events)}, xpath={xp[:48]}")

if __name__ == "__main__":
    main()
