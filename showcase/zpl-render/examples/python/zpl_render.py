"""ZPL-Render Python OO SDK with Properties & Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

ZPL_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {1: "field_adding", 2: "field_added", 3: "property_changed", 4: "before_render", 5: "after_render"}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "zpl_render.dll" if os.name == "nt" else "libzpl_render.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u32, u64, sz = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint32, ctypes.c_uint64, ctypes.c_size_t
    lib.rl_zpl_version.restype = cs
    lib.rl_zpl_free_bytes.argtypes = [vp, sz]
    lib.rl_zpl_builder_new.restype = u64
    lib.rl_zpl_builder_close.argtypes = [u64]
    lib.rl_zpl_builder_close.restype = i32
    lib.rl_zpl_builder_set_event_callback.argtypes = [u64, ZPL_EVENT_CB, vp]
    lib.rl_zpl_builder_set_event_callback.restype = i32
    lib.rl_zpl_builder_set_property.argtypes = [u64, cs, cs]
    lib.rl_zpl_builder_set_property.restype = i32
    lib.rl_zpl_builder_add_text.argtypes = [u64, u32, u32, u32, u32, cs]
    lib.rl_zpl_builder_add_text.restype = i32
    lib.rl_zpl_builder_add_box.argtypes = [u64, u32, u32, u32, u32, u32]
    lib.rl_zpl_builder_add_box.restype = i32
    lib.rl_zpl_builder_add_barcode128.argtypes = [u64, u32, u32, u32, cs]
    lib.rl_zpl_builder_add_barcode128.restype = i32
    lib.rl_zpl_builder_add_qrcode.argtypes = [u64, u32, u32, u32, cs]
    lib.rl_zpl_builder_add_qrcode.restype = i32
    lib.rl_zpl_builder_to_zpl.argtypes = [u64, ctypes.POINTER(vp), ctypes.POINTER(sz)]
    lib.rl_zpl_builder_to_zpl.restype = i32
    lib.rl_zpl_builder_render_png.argtypes = [u64, ctypes.POINTER(vp), ctypes.POINTER(sz)]
    lib.rl_zpl_builder_render_png.restype = i32
    return lib

class ZplLabelBuilder:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.rl_zpl_builder_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = ZPL_EVENT_CB(self._dispatch)
        self._lib.rl_zpl_builder_set_event_callback(self._h, self._cb_ref, None)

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
    def version(self) -> str: return self._lib.rl_zpl_version().decode("utf-8")

    def set_property(self, key: str, value: str) -> None:
        self._lib.rl_zpl_builder_set_property(self._h, key.encode(), value.encode())

    def add_text(self, x: int, y: int, text: str, height: int = 36, width: int = 36) -> None:
        self._lib.rl_zpl_builder_add_text(self._h, x, y, height, width, text.encode())

    def add_box(self, x: int, y: int, w: int, h: int, thickness: int = 3) -> None:
        self._lib.rl_zpl_builder_add_box(self._h, x, y, w, h, thickness)

    def add_barcode128(self, x: int, y: int, height: int, data: str) -> None:
        self._lib.rl_zpl_builder_add_barcode128(self._h, x, y, height, data.encode())

    def add_qrcode(self, x: int, y: int, mag: int, data: str) -> None:
        self._lib.rl_zpl_builder_add_qrcode(self._h, x, y, mag, data.encode())

    def to_zpl(self) -> str:
        ptr, ln = ctypes.c_void_p(), ctypes.c_size_t()
        self._lib.rl_zpl_builder_to_zpl(self._h, ctypes.byref(ptr), ctypes.byref(ln))
        try:
            return ctypes.string_at(ptr.value, ln.value).decode("utf-8") if ptr.value else ""
        finally:
            if ptr.value: self._lib.rl_zpl_free_bytes(ptr, ln)

    def render_png(self) -> bytes:
        ptr, ln = ctypes.c_void_p(), ctypes.c_size_t()
        self._lib.rl_zpl_builder_render_png(self._h, ctypes.byref(ptr), ctypes.byref(ln))
        try:
            return ctypes.string_at(ptr.value, ln.value) if ptr.value else b""
        finally:
            if ptr.value: self._lib.rl_zpl_free_bytes(ptr, ln)

    def close(self) -> None:
        if self._h:
            self._lib.rl_zpl_builder_close(self._h)
            self._h = 0

    def __enter__(self) -> "ZplLabelBuilder": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    events: list[str] = []
    with ZplLabelBuilder(lib_arg) as lbl:
        for ev in _EVENTS.values():
            lbl.on(ev, lambda p, e=ev: events.append(e))
        lbl.set_property("dpi", "203")
        lbl.add_text(40, 40, "RenderLabels ZPL Python OO")
        lbl.add_barcode128(40, 100, 80, "RL-2026-0001")
        zpl = lbl.to_zpl()
        png = lbl.render_png()
        assert "^XA" in zpl and png.startswith(b"\x89PNG")
        assert len(events) >= 5
        print(f"ZPL-Render Python OO PASS (version={lbl.version}, events={len(events)}, zpl={len(zpl)}B, png={len(png)}B)")
