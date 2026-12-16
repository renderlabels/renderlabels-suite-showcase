"""CleanLayout Enterprise Scenario — Interactive Node Move, Undo/Redo, Events & GraphML/DOT Export."""
import json, sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleanlayout import LayoutSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    graph = json.dumps({"algorithm": "hierarchical", "direction": "TB",
        "nodes": [{"id": "a", "label": "Ingest", "width": 110, "height": 44}, {"id": "b", "label": "Validate", "width": 110, "height": 44}],
        "edges": [{"source": "a", "target": "b"}]})
    events = []
    with LayoutSession(graph, lib_path) as sess:
        sess.on_event(lambda code, p: events.append(code))
        sess.set_property("node", "a", "label", "Ingest v2")
        sess.move_node("b", 240.0, 160.0)
        sess.undo()
        sess.redo()
        svg = sess.render_svg()
        gml = sess.export_graphml()
        dot = sess.export_dot()
        assert "<svg" in svg and "<graphml" in gml and "digraph" in dot and len(events) >= 3
        print(f"PASS cleanlayout enterprise: rev={sess.revision}, events={len(events)}, svg={len(svg)}B, graphml={len(gml)}B")

if __name__ == "__main__":
    main()
