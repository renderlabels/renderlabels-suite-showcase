"""CleanOffice Python OO SDK (Properties, Native Events, Builders, MailMerge, PDF/UA-1)."""

from __future__ import annotations

import ctypes
import json
import os
import sys
from pathlib import Path
from typing import Any, Callable


class CoBytes(ctypes.Structure):
    _fields_ = [
        ("ptr", ctypes.POINTER(ctypes.c_uint8)),
        ("len", ctypes.c_size_t),
        ("cap", ctypes.c_size_t),
        ("status", ctypes.c_int),
    ]


CO_EVENT_CALLBACK = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)

_EVENTS = {
    1: "block_adding", 2: "block_added", 3: "paragraph_changing", 4: "paragraph_changed",
    5: "block_deleted", 6: "property_changed", 7: "merge_field_resolving",
    8: "before_save", 9: "after_save", 10: "before_render", 11: "after_render", 12: "revisions_processed",
}


def load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleanoffice_ffi.dll" if os.name == "nt" else "libcleanoffice_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, u64, u32, u8, i32 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_uint8, ctypes.c_int
    lib.cleanoffice_version.restype = vp
    lib.cleanoffice_free_string.argtypes = [vp]
    lib.cleanoffice_free_bytes.argtypes = [CoBytes]
    lib.cleanoffice_doc_new.restype = u64
    lib.cleanoffice_doc_close.argtypes = [u64]; lib.cleanoffice_doc_close.restype = i32
    lib.cleanoffice_doc_set_event_callback.argtypes = [u64, CO_EVENT_CALLBACK, vp]; lib.cleanoffice_doc_set_event_callback.restype = i32
    lib.cleanoffice_doc_clear_event_callback.argtypes = [u64]; lib.cleanoffice_doc_clear_event_callback.restype = i32
    lib.cleanoffice_doc_get_property.argtypes = [u64, cs]; lib.cleanoffice_doc_get_property.restype = vp
    lib.cleanoffice_doc_set_property.argtypes = [u64, cs, cs]; lib.cleanoffice_doc_set_property.restype = i32
    lib.cleanoffice_doc_block_count.argtypes = [u64]; lib.cleanoffice_doc_block_count.restype = i32
    lib.cleanoffice_doc_add_heading.argtypes = [u64, u8, cs]; lib.cleanoffice_doc_add_heading.restype = i32
    lib.cleanoffice_doc_add_paragraph.argtypes = [u64, cs]; lib.cleanoffice_doc_add_paragraph.restype = i32
    lib.cleanoffice_doc_mail_merge.argtypes = [u64, cs]; lib.cleanoffice_doc_mail_merge.restype = i32
    lib.cleanoffice_doc_plain_text.argtypes = [u64]; lib.cleanoffice_doc_plain_text.restype = vp
    lib.cleanoffice_doc_save.argtypes = [u64, cs]; lib.cleanoffice_doc_save.restype = CoBytes
    lib.cleanoffice_doc_render_pdf.argtypes = [u64, i32]; lib.cleanoffice_doc_render_pdf.restype = CoBytes
    return lib


def _take_str(lib, ptr: int) -> str:
    if not ptr: return ""
    try: return ctypes.cast(ptr, ctypes.c_char_p).value.decode("utf-8")
    finally: lib.cleanoffice_free_string(ptr)


def _take_bytes(lib, buf: CoBytes) -> bytes:
    if not buf.ptr or buf.len == 0: return b""
    try: return bytes(ctypes.cast(buf.ptr, ctypes.POINTER(ctypes.c_ubyte * buf.len)).contents)
    finally: lib.cleanoffice_free_bytes(buf)


class Document:
    def __init__(self, lib_path: str | None = None):
        self._lib = load_lib(lib_path)
        self._h = self._lib.cleanoffice_doc_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb = CO_EVENT_CALLBACK(self._dispatch)
        self._lib.cleanoffice_doc_set_event_callback(self._h, self._cb, None)

    def _dispatch(self, _h: int, ev: int, ptr: bytes, _u: Any) -> int:
        name = _EVENTS.get(ev, "")
        cbs = self._handlers.get(name, [])
        if not cbs: return 0
        payload = json.loads(ptr.decode("utf-8")) if ptr else {}
        for cb in cbs:
            if cb(payload) is False:
                return 1
        return 0

    def on(self, event_name: str, cb: Callable[[dict[str, Any]], Any]) -> None:
        self._handlers.setdefault(event_name, []).append(cb)

    @property
    def version(self) -> str: return _take_str(self._lib, self._lib.cleanoffice_version())
    @property
    def title(self) -> str: return _take_str(self._lib, self._lib.cleanoffice_doc_get_property(self._h, b"title"))
    @title.setter
    def title(self, v: str) -> None: self._lib.cleanoffice_doc_set_property(self._h, b"title", v.encode())
    @property
    def author(self) -> str: return _take_str(self._lib, self._lib.cleanoffice_doc_get_property(self._h, b"author"))
    @author.setter
    def author(self, v: str) -> None: self._lib.cleanoffice_doc_set_property(self._h, b"author", v.encode())
    @property
    def block_count(self) -> int: return self._lib.cleanoffice_doc_block_count(self._h)
    @property
    def plain_text(self) -> str: return _take_str(self._lib, self._lib.cleanoffice_doc_plain_text(self._h))

    def add_heading(self, level: int, text: str) -> int: return self._lib.cleanoffice_doc_add_heading(self._h, level, text.encode())
    def add_paragraph(self, text: str) -> int: return self._lib.cleanoffice_doc_add_paragraph(self._h, text.encode())
    def mail_merge(self, values: dict[str, str]) -> int: return self._lib.cleanoffice_doc_mail_merge(self._h, json.dumps(values).encode())
    def save(self, fmt: str = "docx") -> bytes: return _take_bytes(self._lib, self._lib.cleanoffice_doc_save(self._h, fmt.encode()))
    def to_pdf(self, profile: int = 2) -> bytes: return _take_bytes(self._lib, self._lib.cleanoffice_doc_render_pdf(self._h, profile))

    def close(self) -> None:
        if self._h:
            self._lib.cleanoffice_doc_clear_event_callback(self._h)
            self._lib.cleanoffice_doc_close(self._h)
            self._h = 0

    def __enter__(self) -> "Document": return self
    def __exit__(self, *_a: Any) -> None: self.close()


def main():
    seen = []
    with Document(sys.argv[1] if len(sys.argv) > 1 else None) as doc:
        assert doc.version == "1.0.0"
        doc.on("block_adding", lambda e: False if e.get("text") == "VETO" else True)
        doc.on("block_added", lambda e: seen.append(e["kind"]))
        doc.on("after_save", lambda e: seen.append(f"save:{e['format']}"))
        doc.title = "Python CleanOffice Report"
        doc.author = "RenderLabels"
        doc.add_heading(1, "Offer for {{Client}}")
        doc.add_paragraph("VETO")
        assert doc.block_count == 1
        doc.mail_merge({"Client": "Contoso AG"})
        assert "Contoso AG" in doc.plain_text
        docx = doc.save("docx")
        pdf = doc.to_pdf(2)
        assert docx.startswith(b"PK") and pdf.startswith(b"%PDF-")
        print(f"Python CleanOffice OO SDK PASS (version={doc.version}, events={len(seen)}, docx={len(docx)}B, pdf={len(pdf)}B)")


if __name__ == "__main__":
    main()
