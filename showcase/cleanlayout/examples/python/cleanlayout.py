"""CleanLayout Python OO SDK with Properties, Undo/Redo & Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

CL_EVENT_CB = ctypes.CFUNCTYPE(None, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleanlayout_ffi.dll" if os.name == "nt" else "libcleanlayout_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u64, f64 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint64, ctypes.c_double
    lib.cl_api_version.restype = cs
    lib.cl_free_string.argtypes = [vp]
    lib.cl_session_create.argtypes = [cs]
    lib.cl_session_create.restype = vp
    lib.cl_session_destroy.argtypes = [vp]
    lib.cl_session_set_event_callback.argtypes = [vp, CL_EVENT_CB, vp]
    lib.cl_session_set_event_callback.restype = i32
    lib.cl_session_set_property.argtypes = [vp, cs, cs, cs, cs]
    lib.cl_session_set_property.restype = i32
    lib.cl_session_get_property.argtypes = [vp, cs, cs, cs]
    lib.cl_session_get_property.restype = vp
    lib.cl_session_move_node.argtypes = [vp, cs, f64, f64]
    lib.cl_session_move_node.restype = i32
    lib.cl_session_undo.argtypes = [vp]
    lib.cl_session_undo.restype = i32
    lib.cl_session_redo.argtypes = [vp]
    lib.cl_session_redo.restype = i32
    lib.cl_session_revision.argtypes = [vp]
    lib.cl_session_revision.restype = u64
    lib.cl_session_render_svg.argtypes = [vp]
    lib.cl_session_render_svg.restype = vp
    lib.cl_session_export_graphml.argtypes = [vp]
    lib.cl_session_export_graphml.restype = vp
    lib.cl_session_export_dot.argtypes = [vp]
    lib.cl_session_export_dot.restype = vp
    return lib

def _take_str(lib, ptr: int) -> str:
    if not ptr:
        return ""
    try:
        return ctypes.cast(ptr, ctypes.c_char_p).value.decode("utf-8")
    finally:
        lib.cl_free_string(ptr)

class LayoutSession:
    def __init__(self, graph_json: str, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.cl_session_create(graph_json.encode("utf-8"))
        if not self._h:
            raise ValueError("Failed to create CleanLayout session")
        self._handlers: list[Callable[[int, dict[str, Any]], None]] = []
        self._cb_ref = CL_EVENT_CB(self._dispatch)
        self._lib.cl_session_set_event_callback(self._h, self._cb_ref, None)

    def _dispatch(self, ev_code: int, payload_ptr: bytes, _ud: Any) -> None:
        payload = json.loads(payload_ptr.decode("utf-8")) if payload_ptr else {}
        for cb in self._handlers:
            cb(ev_code, payload)

    def on_event(self, cb: Callable[[int, dict[str, Any]], None]) -> None:
        self._handlers.append(cb)

    @property
    def version(self) -> str:
        return self._lib.cl_api_version().decode("utf-8")

    @property
    def revision(self) -> int:
        return int(self._lib.cl_session_revision(self._h))

    def set_property(self, target_type: str, target_id: str, key: str, value: str) -> None:
        self._lib.cl_session_set_property(self._h, target_type.encode(), target_id.encode(), key.encode(), value.encode())

    def get_property(self, target_type: str, target_id: str, key: str) -> str:
        return _take_str(self._lib, self._lib.cl_session_get_property(self._h, target_type.encode(), target_id.encode(), key.encode()))

    def move_node(self, node_id: str, x: float, y: float) -> None:
        self._lib.cl_session_move_node(self._h, node_id.encode(), x, y)

    def undo(self) -> None: self._lib.cl_session_undo(self._h)
    def redo(self) -> None: self._lib.cl_session_redo(self._h)
    def render_svg(self) -> str: return _take_str(self._lib, self._lib.cl_session_render_svg(self._h))
    def export_graphml(self) -> str: return _take_str(self._lib, self._lib.cl_session_export_graphml(self._h))
    def export_dot(self) -> str: return _take_str(self._lib, self._lib.cl_session_export_dot(self._h))

    def close(self) -> None:
        if self._h:
            self._lib.cl_session_destroy(self._h)
            self._h = None

    def __enter__(self) -> "LayoutSession": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    graph = json.dumps({
        "algorithm": "hierarchical",
        "direction": "TB",
        "nodes": [{"id": "a", "label": "Start", "width": 100, "height": 40}, {"id": "b", "label": "End", "width": 100, "height": 40}],
        "edges": [{"source": "a", "target": "b"}],
    })
    events: list[int] = []
    with LayoutSession(graph, lib_arg) as sess:
        sess.on_event(lambda code, _p: events.append(code))
        sess.set_property("node", "a", "label", "Entry")
        sess.move_node("b", 220.0, 140.0)
        sess.undo()
        sess.redo()
        svg = sess.render_svg()
        assert "<svg" in svg
        assert len(events) >= 3
        print(f"CleanLayout Python OO PASS (version={sess.version}, rev={sess.revision}, events={len(events)}, svg={len(svg)}B)")
