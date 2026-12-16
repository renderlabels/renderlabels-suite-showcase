"""CleanLayout Quickstart — Real Sugiyama hierarchical graph layout & SVG rendering."""
import json, sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleanlayout import LayoutSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    graph = json.dumps({"algorithm": "hierarchical", "direction": "TB",
        "nodes": [{"id": "a", "label": "Start", "width": 100, "height": 40}, {"id": "b", "label": "End", "width": 100, "height": 40}],
        "edges": [{"source": "a", "target": "b"}]})
    with LayoutSession(graph, lib_path) as sess:
        svg = sess.render_svg()
        assert "<svg" in svg and "Start" in svg
        print(f"PASS cleanlayout quickstart: svg={len(svg)}B")

if __name__ == "__main__":
    main()
