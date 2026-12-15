"""CleanCharts Python OO SDK with Properties & Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

CC_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {
    1: "series_adding",
    2: "series_added",
    3: "point_appended",
    4: "property_changed",
    5: "before_render",
    6: "after_render",
    7: "audit_completed",
}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleancharts_ffi.dll" if os.name == "nt" else "libcleancharts_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u64 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint64
    lib.cleancharts_abi_version.restype = cs
    lib.cleancharts_free_string.argtypes = [vp]
    lib.cleancharts_chart_new.restype = u64
    lib.cleancharts_chart_close.argtypes = [u64]
    lib.cleancharts_chart_close.restype = i32
    lib.cleancharts_chart_set_event_callback.argtypes = [u64, CC_EVENT_CB, vp]
    lib.cleancharts_chart_set_event_callback.restype = i32
    lib.cleancharts_chart_set_property.argtypes = [u64, cs, cs]
    lib.cleancharts_chart_set_property.restype = i32
    lib.cleancharts_chart_get_property.argtypes = [u64, cs]
    lib.cleancharts_chart_get_property.restype = vp
    lib.cleancharts_chart_add_series.argtypes = [u64, cs, cs]
    lib.cleancharts_chart_add_series.restype = i32
    lib.cleancharts_chart_render_svg.argtypes = [u64]
    lib.cleancharts_chart_render_svg.restype = vp
    lib.cleancharts_chart_audit_json.argtypes = [u64]
    lib.cleancharts_chart_audit_json.restype = vp
    return lib

def _take_str(lib, ptr: int) -> str:
    if not ptr:
        return ""
    try:
        return ctypes.cast(ptr, ctypes.c_char_p).value.decode("utf-8")
    finally:
        lib.cleancharts_free_string(ptr)

class CleanChart:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.cleancharts_chart_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = CC_EVENT_CB(self._dispatch)
        self._lib.cleancharts_chart_set_event_callback(self._h, self._cb_ref, None)

    def _dispatch(self, _h: int, ev_type: int, payload_ptr: bytes, _ud: Any) -> int:
        ev = _EVENTS.get(ev_type, "")
        payload = json.loads(payload_ptr.decode("utf-8")) if payload_ptr else {}
        for cb in self._handlers.get(ev, []):
            if cb(payload) is False:
                return 1
        return 0

    def on(self, event_name: str, cb: Callable[[dict[str, Any]], Any]) -> None:
        self._handlers.setdefault(event_name, []).append(cb)

    @property
    def version(self) -> str: return self._lib.cleancharts_abi_version().decode("utf-8")

    @property
    def title(self) -> str: return _take_str(self._lib, self._lib.cleancharts_chart_get_property(self._h, b"title"))
    @title.setter
    def title(self, v: str) -> None: self._lib.cleancharts_chart_set_property(self._h, b"title", v.encode())

    @property
    def chart_type(self) -> str: return _take_str(self._lib, self._lib.cleancharts_chart_get_property(self._h, b"chart_type"))
    @chart_type.setter
    def chart_type(self, v: str) -> None: self._lib.cleancharts_chart_set_property(self._h, b"chart_type", v.encode())

    def add_series(self, name: str, values: list[float]) -> None:
        csv = ",".join(str(v) for v in values)
        self._lib.cleancharts_chart_add_series(self._h, name.encode(), csv.encode())

    def render_svg(self) -> str: return _take_str(self._lib, self._lib.cleancharts_chart_render_svg(self._h))
    def audit_json(self) -> str: return _take_str(self._lib, self._lib.cleancharts_chart_audit_json(self._h))

    def close(self) -> None:
        if self._h:
            self._lib.cleancharts_chart_close(self._h)
            self._h = 0

    def __enter__(self) -> "CleanChart": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    events: list[str] = []
    with CleanChart(lib_arg) as ch:
        for ev in _EVENTS.values():
            ch.on(ev, lambda p, e=ev: events.append(e))
        ch.title = "Quarterly ARR"
        ch.chart_type = "bar"
        ch.add_series("2026", [120, 145, 180, 210])
        svg = ch.render_svg()
        assert "<svg" in svg
        assert len(events) >= 5
        print(f"CleanCharts Python OO PASS (version={ch.version}, title={ch.title}, events={len(events)}, svg={len(svg)}B)")
