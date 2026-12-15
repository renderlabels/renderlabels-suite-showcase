"""CleanXML Python OO SDK with Properties & Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

XML_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {1: "document_loaded", 2: "xpath_evaluated", 3: "property_changed", 4: "security_warning"}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleanxml_ffi.dll" if os.name == "nt" else "libcleanxml_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u64, sz = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint64, ctypes.c_size_t
    lib.cleanxml_version.restype = cs
    lib.cleanxml_free_string.argtypes = [vp]
    lib.cleanxml_session_new.restype = u64
    lib.cleanxml_session_close.argtypes = [u64]
    lib.cleanxml_session_close.restype = i32
    lib.cleanxml_session_set_event_callback.argtypes = [u64, XML_EVENT_CB, vp]
    lib.cleanxml_session_set_event_callback.restype = i32
    lib.cleanxml_session_set_property.argtypes = [u64, cs, cs]
    lib.cleanxml_session_set_property.restype = i32
    lib.cleanxml_session_load.argtypes = [u64, cs, sz]
    lib.cleanxml_session_load.restype = vp
    lib.cleanxml_session_xpath.argtypes = [u64, cs, sz]
    lib.cleanxml_session_xpath.restype = vp
    return lib

def _take_str(lib, ptr: int) -> str:
    if not ptr: return ""
    try:
        return ctypes.cast(ptr, ctypes.c_char_p).value.decode("utf-8")
    finally:
        lib.cleanxml_free_string(ptr)

class XmlSession:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.cleanxml_session_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = XML_EVENT_CB(self._dispatch)
        self._lib.cleanxml_session_set_event_callback(self._h, self._cb_ref, None)

    def _dispatch(self, _h: int, ev_type: int, payload_ptr: bytes, _ud: Any) -> int:
        ev = _EVENTS.get(ev_type, "")
        payload = json.loads(payload_ptr.decode("utf-8")) if payload_ptr else {}
        for cb in self._handlers.get(ev, []):
            cb(payload)
        return 0

    def on(self, event_name: str, cb: Callable[[dict[str, Any]], Any]) -> None:
        self._handlers.setdefault(event_name, []).append(cb)

    @property
    def version(self) -> str: return self._lib.cleanxml_version().decode("utf-8")

    def set_property(self, key: str, value: str) -> None:
        self._lib.cleanxml_session_set_property(self._h, key.encode(), value.encode())

    def load(self, xml_text: str) -> str:
        raw = xml_text.encode("utf-8")
        return _take_str(self._lib, self._lib.cleanxml_session_load(self._h, raw, len(raw)))

    def xpath(self, expr: str) -> str:
        raw = expr.encode("utf-8")
        return _take_str(self._lib, self._lib.cleanxml_session_xpath(self._h, raw, len(raw)))

    def close(self) -> None:
        if self._h:
            self._lib.cleanxml_session_close(self._h)
            self._h = 0

    def __enter__(self) -> "XmlSession": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    events: list[str] = []
    with XmlSession(lib_arg) as xs:
        for ev in _EVENTS.values():
            xs.on(ev, lambda p, e=ev: events.append(e))
        xs.set_property("max_depth", "64")
        res = xs.load("<order><item id='1'>Widget</item></order>")
        xp = xs.xpath("//item/text()")
        assert "Widget" in xp and len(events) >= 2
        print(f"CleanXML Python OO PASS (version={xs.version}, events={len(events)}, xpath={xp[:40]})")
