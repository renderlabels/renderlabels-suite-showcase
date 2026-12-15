"""CleanEDI Python OO SDK with Properties & Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

EDI_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {1: "segment_adding", 2: "segment_added", 3: "property_changed", 4: "before_serialize", 5: "after_serialize"}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleanedi_ffi.dll" if os.name == "nt" else "libcleanedi_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u64 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint64
    lib.cleanedi_version.restype = cs
    lib.cleanedi_free_string.argtypes = [vp]
    lib.cleanedi_session_new.restype = u64
    lib.cleanedi_session_close.argtypes = [u64]
    lib.cleanedi_session_close.restype = i32
    lib.cleanedi_session_set_event_callback.argtypes = [u64, EDI_EVENT_CB, vp]
    lib.cleanedi_session_set_event_callback.restype = i32
    lib.cleanedi_session_set_property.argtypes = [u64, cs, cs]
    lib.cleanedi_session_set_property.restype = i32
    lib.cleanedi_session_add_segment.argtypes = [u64, cs]
    lib.cleanedi_session_add_segment.restype = i32
    lib.cleanedi_session_to_edifact.argtypes = [u64]
    lib.cleanedi_session_to_edifact.restype = vp
    return lib

class EdiSession:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.cleanedi_session_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = EDI_EVENT_CB(self._dispatch)
        self._lib.cleanedi_session_set_event_callback(self._h, self._cb_ref, None)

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
    def version(self) -> str: return self._lib.cleanedi_version().decode("utf-8")

    def set_property(self, key: str, value: str) -> None:
        self._lib.cleanedi_session_set_property(self._h, key.encode(), value.encode())

    def add_segment(self, seg: str) -> None:
        self._lib.cleanedi_session_add_segment(self._h, seg.encode())

    def to_edifact(self) -> str:
        ptr = self._lib.cleanedi_session_to_edifact(self._h)
        if not ptr: return ""
        try:
            return ctypes.cast(ptr, ctypes.c_char_p).value.decode("utf-8")
        finally:
            self._lib.cleanedi_free_string(ptr)

    def close(self) -> None:
        if self._h:
            self._lib.cleanedi_session_close(self._h)
            self._h = 0

    def __enter__(self) -> "EdiSession": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    events: list[str] = []
    with EdiSession(lib_arg) as edi:
        for ev in _EVENTS.values():
            edi.on(ev, lambda p, e=ev: events.append(e))
        edi.set_property("sender_id", "SENDER01")
        edi.add_segment("BGM+380+INV-2026+9")
        edi.add_segment("DTM+137:20261215:102")
        msg = edi.to_edifact()
        assert "BGM+380+INV-2026+9" in msg and len(events) >= 3
        print(f"CleanEDI Python OO PASS (version={edi.version}, events={len(events)}, edifact={len(msg)}B)")
