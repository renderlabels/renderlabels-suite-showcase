"""CleanPDF Python OO SDK with Properties & Reentrancy-Safe Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

class CleanPdfBuffer(ctypes.Structure):
    _fields_ = [("ptr", ctypes.c_void_p), ("len", ctypes.c_size_t)]

CPDF_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)

_EVENTS = {
    1: "page_adding",
    2: "page_added",
    3: "property_changed",
    4: "field_added",
    5: "attachment_added",
    6: "before_build",
    7: "after_build",
}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleanpdf_ffi.dll" if os.name == "nt" else "libcleanpdf_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, f64 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_double
    lib.cleanpdf_version.restype = cs
    lib.cleanpdf_free_buffer.argtypes = [CleanPdfBuffer]
    lib.cleanpdf_builder_new.restype = vp
    lib.cleanpdf_builder_free.argtypes = [vp]
    lib.cleanpdf_builder_set_event_callback.argtypes = [vp, CPDF_EVENT_CB, vp]
    lib.cleanpdf_builder_set_event_callback.restype = i32
    lib.cleanpdf_builder_set_property.argtypes = [vp, cs, cs]
    lib.cleanpdf_builder_set_property.restype = i32
    lib.cleanpdf_builder_get_property.argtypes = [vp, cs]
    lib.cleanpdf_builder_get_property.restype = CleanPdfBuffer
    lib.cleanpdf_builder_page_count.argtypes = [vp]
    lib.cleanpdf_builder_page_count.restype = i32
    lib.cleanpdf_builder_add_page.argtypes = [vp, f64, f64]
    lib.cleanpdf_builder_add_page.restype = i32
    lib.cleanpdf_builder_fill_rect.argtypes = [vp, i32, f64, f64, f64, f64, f64, f64, f64]
    lib.cleanpdf_builder_fill_rect.restype = i32
    lib.cleanpdf_builder_draw_text.argtypes = [vp, i32, cs, f64, f64, f64, f64, f64, f64, cs]
    lib.cleanpdf_builder_draw_text.restype = i32
    lib.cleanpdf_builder_add_text_field.argtypes = [vp, i32, cs, f64, f64, f64, f64, cs, f64]
    lib.cleanpdf_builder_add_text_field.restype = i32
    lib.cleanpdf_builder_build.argtypes = [vp, i32]
    lib.cleanpdf_builder_build.restype = CleanPdfBuffer
    return lib

def _take_bytes(lib, buf: CleanPdfBuffer) -> bytes:
    if not buf.ptr or buf.len == 0:
        return b""
    try:
        return ctypes.string_at(buf.ptr, buf.len)
    finally:
        lib.cleanpdf_free_buffer(buf)

class PdfDocumentBuilder:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.cleanpdf_builder_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = CPDF_EVENT_CB(self._dispatch)
        self._lib.cleanpdf_builder_set_event_callback(self._h, self._cb_ref, None)

    def _dispatch(self, ev_type: int, payload_ptr: bytes, _ud: Any) -> int:
        ev = _EVENTS.get(ev_type, "")
        payload = json.loads(payload_ptr.decode("utf-8")) if payload_ptr else {}
        for cb in self._handlers.get(ev, []):
            if cb(payload) is False:
                return 1
        return 0

    def on(self, event_name: str, cb: Callable[[dict[str, Any]], Any]) -> None:
        self._handlers.setdefault(event_name, []).append(cb)

    @property
    def version(self) -> str:
        return self._lib.cleanpdf_version().decode("utf-8")

    def _get(self, k: str) -> str:
        return _take_bytes(self._lib, self._lib.cleanpdf_builder_get_property(self._h, k.encode())).decode("utf-8")

    def _set(self, k: str, v: str) -> None:
        self._lib.cleanpdf_builder_set_property(self._h, k.encode(), v.encode())

    @property
    def title(self) -> str: return self._get("title")
    @title.setter
    def title(self, v: str) -> None: self._set("title", v)

    @property
    def author(self) -> str: return self._get("author")
    @author.setter
    def author(self, v: str) -> None: self._set("author", v)

    @property
    def page_count(self) -> int:
        return int(self._lib.cleanpdf_builder_page_count(self._h))

    def add_page(self, width_pt: float = 595.28, height_pt: float = 841.89) -> int:
        return int(self._lib.cleanpdf_builder_add_page(self._h, width_pt, height_pt))

    def draw_text(self, page: int, text: str, x: float, y: float, font: str = "Helvetica", size: float = 12.0, rgb: tuple[float, float, float] = (0.0, 0.0, 0.0)) -> None:
        self._lib.cleanpdf_builder_draw_text(self._h, page, font.encode(), size, x, y, rgb[0], rgb[1], rgb[2], text.encode())

    def add_text_field(self, page: int, name: str, x0: float, y0: float, x1: float, y1: float, value: str = "", font_size: float = 11.0) -> None:
        self._lib.cleanpdf_builder_add_text_field(self._h, page, name.encode(), x0, y0, x1, y1, value.encode(), font_size)

    def build(self, compressed_xref: bool = True) -> bytes:
        return _take_bytes(self._lib, self._lib.cleanpdf_builder_build(self._h, 1 if compressed_xref else 0))

    def close(self) -> None:
        if self._h:
            self._lib.cleanpdf_builder_free(self._h)
            self._h = None

    def __enter__(self) -> "PdfDocumentBuilder": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    events: list[str] = []
    with PdfDocumentBuilder(lib_arg) as doc:
        for ev in _EVENTS.values():
            doc.on(ev, lambda p, e=ev: events.append(e))
        doc.title = "CleanPDF Python OO Demo"
        doc.author = "RenderLabels Suite"
        p0 = doc.add_page()
        doc.draw_text(p0, "Hello from CleanPDF Python OO SDK!", 72, 760)
        doc.add_text_field(p0, "customer", 72, 700, 300, 724, "ACME GmbH")
        pdf = doc.build()
        assert pdf.startswith(b"%PDF-"), "Invalid PDF"
        assert doc.title == "CleanPDF Python OO Demo"
        assert len(events) >= 5
        print(f"CleanPDF Python OO PASS (version={doc.version}, pages={doc.page_count}, events={len(events)}, pdf={len(pdf)}B)")
