#!/usr/bin/env python3
"""CleanLayout 1.1 — Python ctypes Live Session, Properties & Native C-ABI Event Callback Demo."""
import ctypes, json, os
from pathlib import Path

EVENT_CB = ctypes.CFUNCTYPE(None, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)

def main() -> None:
    lib_path = os.environ.get("CLEANLAYOUT_LIB", "cleanlayout_ffi.dll")
    if not Path(lib_path).is_file():
        print("Set CLEANLAYOUT_LIB to cleanlayout_ffi.dll/.so (download: https://renderlabels.com/cleanlayout/)")
        return
    lib = ctypes.CDLL(lib_path)
    lib.cl_session_create.argtypes = [ctypes.c_char_p]
    lib.cl_session_create.restype = ctypes.c_void_p
    lib.cl_session_destroy.argtypes = [ctypes.c_void_p]
    lib.cl_session_set_event_callback.argtypes = [ctypes.c_void_p, EVENT_CB, ctypes.c_void_p]
    lib.cl_session_set_property.argtypes = [ctypes.c_void_p, ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p]
    lib.cl_session_get_property.argtypes = [ctypes.c_void_p, ctypes.c_char_p, ctypes.c_char_p, ctypes.c_char_p]
    lib.cl_session_get_property.restype = ctypes.c_void_p
    lib.cl_session_move_node.argtypes = [ctypes.c_void_p, ctypes.c_char_p, ctypes.c_double, ctypes.c_double]
    lib.cl_session_render_svg.argtypes = [ctypes.c_void_p]
    lib.cl_session_render_svg.restype = ctypes.c_void_p
    lib.cl_free_string.argtypes = [ctypes.c_void_p]

    graph = json.dumps({
        "schemaVersion": "1.0",
        "options": {"direction": "LR", "profile": "balanced", "edgeRoutingStyle": "roundedOrthogonal"},
        "nodes": [{"id": "a", "label": "Start", "width": 120, "height": 60}, {"id": "b", "label": "DB", "width": 140, "height": 80}],
        "edges": [{"id": "e1", "source": "a", "target": "b", "label": "flow"}],
    }).encode()

    events_seen = []
    @EVENT_CB
    def on_event(code, payload, _ud):
        events_seen.append((code, payload.decode()))
        print(f"[Python C-ABI Event code={code}] {payload.decode()}")

    sess = lib.cl_session_create(graph)
    try:
        lib.cl_session_set_event_callback(sess, on_event, None)
        lib.cl_session_set_property(sess, b"node", b"a", b"shape", b"diamond")
        lib.cl_session_set_property(sess, b"node", b"b", b"shape", b"cylinder")
        lib.cl_session_set_property(sess, b"graph", b"graph", b"theme", b"blueprint")
        lib.cl_session_move_node(sess, b"a", 45.0, 80.0)
        p_svg = lib.cl_session_render_svg(sess)
        svg = ctypes.string_at(p_svg).decode()
        lib.cl_free_string(p_svg)
        print(f"Live C-ABI Callbacks received: {len(events_seen)} | SVG length: {len(svg)} bytes")
    finally:
        lib.cl_session_destroy(sess)

if __name__ == "__main__":
    main()
