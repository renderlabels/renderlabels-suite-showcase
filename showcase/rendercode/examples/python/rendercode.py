"""RenderCode Python OO SDK with Properties & Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

class RenderCodeBuffer(ctypes.Structure):
    _fields_ = [("ptr", ctypes.c_void_p), ("len", ctypes.c_size_t)]

RC_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {1: "before_encode", 2: "after_encode", 3: "property_changed"}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "rendercode.dll" if os.name == "nt" else "librendercode.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u64 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint64
    lib.rendercode_version.restype = cs
    lib.rendercode_free_buffer.argtypes = [RenderCodeBuffer]
    lib.rendercode_session_new.restype = u64
    lib.rendercode_session_close.argtypes = [u64]
    lib.rendercode_session_close.restype = i32
    lib.rendercode_session_set_event_callback.argtypes = [u64, RC_EVENT_CB, vp]
    lib.rendercode_session_set_event_callback.restype = i32
    lib.rendercode_session_set_property.argtypes = [u64, cs, cs]
    lib.rendercode_session_set_property.restype = i32
    lib.rendercode_session_render_svg.argtypes = [u64]
    lib.rendercode_session_render_svg.restype = RenderCodeBuffer
    lib.rendercode_session_render_png.argtypes = [u64]
    lib.rendercode_session_render_png.restype = RenderCodeBuffer
    return lib

def _take_bytes(lib, buf: RenderCodeBuffer) -> bytes:
    if not buf.ptr or buf.len == 0:
        return b""
    try:
        return ctypes.string_at(buf.ptr, buf.len)
    finally:
        lib.rendercode_free_buffer(buf)

class BarcodeSession:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.rendercode_session_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = RC_EVENT_CB(self._dispatch)
        self._lib.rendercode_session_set_event_callback(self._h, self._cb_ref, None)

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
    def version(self) -> str: return self._lib.rendercode_version().decode("utf-8")

    def set_property(self, key: str, value: str) -> None:
        self._lib.rendercode_session_set_property(self._h, key.encode(), value.encode())

    def render_svg(self) -> str: return _take_bytes(self._lib, self._lib.rendercode_session_render_svg(self._h)).decode("utf-8")
    def render_png(self) -> bytes: return _take_bytes(self._lib, self._lib.rendercode_session_render_png(self._h))

    def close(self) -> None:
        if self._h:
            self._lib.rendercode_session_close(self._h)
            self._h = 0

    def __enter__(self) -> "BarcodeSession": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    events: list[str] = []
    with BarcodeSession(lib_arg) as bc:
        for ev in _EVENTS.values():
            bc.on(ev, lambda p, e=ev: events.append(e))
        bc.set_property("symbology", "qr")
        bc.set_property("data", "https://renderlabels.com")
        svg = bc.render_svg()
        png = bc.render_png()
        assert "<svg" in svg and png.startswith(b"\x89PNG")
        assert len(events) >= 3
        print(f"RenderCode Python OO PASS (version={bc.version}, events={len(events)}, svg={len(svg)}B, png={len(png)}B)")
