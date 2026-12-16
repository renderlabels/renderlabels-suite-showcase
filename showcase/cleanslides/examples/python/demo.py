"""CleanSlides Python OO SDK (Properties, Native Events, Builders, Template Merge, PDF/UA-1)."""

from __future__ import annotations

import ctypes
import json
import os
from pathlib import Path
from typing import Any, Callable


class CsBytes(ctypes.Structure):
    _fields_ = [
        ("ptr", ctypes.POINTER(ctypes.c_uint8)),
        ("len", ctypes.c_size_t),
        ("err", ctypes.c_void_p),
    ]


CSL_EVENT_CALLBACK = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {
    1: "slide_adding", 2: "slide_added", 3: "slide_deleted", 4: "slide_moved",
    5: "shape_adding", 6: "shape_added", 7: "property_changed",
    8: "before_save", 9: "after_save", 10: "before_render", 11: "after_render", 12: "template_merged",
}


def load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleanslides_ffi.dll" if os.name == "nt" else "libcleanslides_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, u64, u32, i32, f64 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_int, ctypes.c_double
    lib.cleanslides_version.restype = vp
    lib.cleanslides_free_str.argtypes = [vp]
    lib.cleanslides_free_bytes.argtypes = [CsBytes]
    lib.cleanslides_pres_new.restype = u64
    lib.cleanslides_pres_close.argtypes = [u64]; lib.cleanslides_pres_close.restype = i32
    lib.cleanslides_pres_set_event_callback.argtypes = [u64, CSL_EVENT_CALLBACK, vp]; lib.cleanslides_pres_set_event_callback.restype = i32
    lib.cleanslides_pres_clear_event_callback.argtypes = [u64]; lib.cleanslides_pres_clear_event_callback.restype = i32
    lib.cleanslides_pres_get_property.argtypes = [u64, cs]; lib.cleanslides_pres_get_property.restype = vp
    lib.cleanslides_pres_set_property.argtypes = [u64, cs, cs]; lib.cleanslides_pres_set_property.restype = i32
    lib.cleanslides_pres_slide_count.argtypes = [u64]; lib.cleanslides_pres_slide_count.restype = i32
    lib.cleanslides_pres_add_slide.argtypes = [u64, cs, cs]; lib.cleanslides_pres_add_slide.restype = i32
    lib.cleanslides_pres_add_textbox.argtypes = [u64, u32, cs, f64, f64, f64, f64, f64, i32]; lib.cleanslides_pres_add_textbox.restype = i32
    lib.cleanslides_pres_save.argtypes = [u64, cs]; lib.cleanslides_pres_save.restype = CsBytes
    lib.cleanslides_pres_render_pdf.argtypes = [u64, i32, i32]; lib.cleanslides_pres_render_pdf.restype = CsBytes
    return lib


def _take_str(lib, ptr: int) -> str:
    if not ptr: return ""
    try: return ctypes.cast(ptr, ctypes.c_char_p).value.decode("utf-8")
    finally: lib.cleanslides_free_str(ptr)


def _take_bytes(lib, b: CsBytes) -> bytes:
    try:
        if not b.ptr or b.len == 0: return b""
        return bytes(ctypes.cast(b.ptr, ctypes.POINTER(ctypes.c_ubyte * b.len)).contents)
    finally:
        lib.cleanslides_free_bytes(b)


class Presentation:
    def __init__(self, lib_path: str | None = None):
        self._lib = load_lib(lib_path)
        self._h = self._lib.cleanslides_pres_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb = CSL_EVENT_CALLBACK(self._dispatch)
        self._lib.cleanslides_pres_set_event_callback(self._h, self._cb, None)

    def _dispatch(self, _h: int, ev: int, ptr: bytes, _u: Any) -> int:
        cbs = self._handlers.get(_EVENTS.get(ev, ""), [])
        if not cbs: return 0
        payload = json.loads(ptr.decode("utf-8")) if ptr else {}
        for cb in cbs:
            if cb(payload) is False: return 1
        return 0

    def on(self, event_name: str, cb: Callable[[dict[str, Any]], Any]) -> None:
        self._handlers.setdefault(event_name, []).append(cb)

    @property
    def version(self) -> str: return _take_str(self._lib, self._lib.cleanslides_version())
    @property
    def title(self) -> str: return _take_str(self._lib, self._lib.cleanslides_pres_get_property(self._h, b"title"))
    @title.setter
    def title(self, v: str) -> None: self._lib.cleanslides_pres_set_property(self._h, b"title", v.encode())
    @property
    def slide_count(self) -> int: return self._lib.cleanslides_pres_slide_count(self._h)

    def add_slide(self, title: str, layout: str = "Title and Content") -> int:
        return self._lib.cleanslides_pres_add_slide(self._h, title.encode(), layout.encode())

    def add_textbox(self, slide_idx: int, text: str, x: float = 48.0, y: float = 110.0, w: float = 860.0, h: float = 120.0, font_size: float = 18.0, bold: bool = False) -> int:
        return self._lib.cleanslides_pres_add_textbox(self._h, slide_idx, text.encode(), x, y, w, h, font_size, 1 if bold else 0)

    def save(self, fmt: str = "pptx") -> bytes: return _take_bytes(self._lib, self._lib.cleanslides_pres_save(self._h, fmt.encode()))
    def to_pdf(self, profile: int = 2, mode: int = 0) -> bytes: return _take_bytes(self._lib, self._lib.cleanslides_pres_render_pdf(self._h, profile, mode))

    def close(self) -> None:
        if self._h:
            self._lib.cleanslides_pres_clear_event_callback(self._h)
            self._lib.cleanslides_pres_close(self._h)
            self._h = 0

    def __enter__(self) -> "Presentation": return self
    def __exit__(self, *_a: Any) -> None: self.close()


if __name__ == "__main__":
    import sys
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    seen = []
    with Presentation(lib_arg) as pres:
        pres.on("slide_adding", lambda e: False if e.get("title") == "VETO" else True)
        pres.on("slide_added", lambda e: seen.append(e["title"]))
        pres.on("after_save", lambda e: seen.append(f"save:{e['format']}"))
        pres.title = "Python CleanSlides Deck"
        s0 = pres.add_slide("Executive Summary")
        pres.add_textbox(s0, "Pure Rust PPTX & PDF/UA-1", bold=True)
        pres.add_slide("VETO")
        assert pres.slide_count == 1
        pptx = pres.save("pptx")
        pdf = pres.to_pdf(2, 0)
        assert pptx.startswith(b"PK") and pdf.startswith(b"%PDF-")
        print(f"CleanSlides Python OO PASS (PYTHON_OK version={pres.version} slides={pres.slide_count} events={len(seen)} pptx={len(pptx)}B pdf={len(pdf)}B)")
