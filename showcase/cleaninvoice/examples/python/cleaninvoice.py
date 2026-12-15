"""CleanInvoice Python OO SDK with Properties & Native Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

class CleanInvoiceBuffer(ctypes.Structure):
    _fields_ = [("ptr", ctypes.c_void_p), ("len", ctypes.c_size_t)]

CI_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {1: "line_adding", 2: "line_added", 3: "property_changed", 4: "before_export", 5: "after_export"}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleaninvoice_ffi.dll" if os.name == "nt" else "libcleaninvoice_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u64, f64 = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint64, ctypes.c_double
    lib.cleaninvoice_version.restype = cs
    lib.cleaninvoice_free_buffer.argtypes = [CleanInvoiceBuffer]
    lib.cleaninvoice_builder_new.restype = u64
    lib.cleaninvoice_builder_close.argtypes = [u64]
    lib.cleaninvoice_builder_close.restype = i32
    lib.cleaninvoice_builder_set_event_callback.argtypes = [u64, CI_EVENT_CB, vp]
    lib.cleaninvoice_builder_set_event_callback.restype = i32
    lib.cleaninvoice_builder_set_property.argtypes = [u64, cs, cs]
    lib.cleaninvoice_builder_set_property.restype = i32
    lib.cleaninvoice_builder_add_line.argtypes = [u64, cs, f64, f64, f64]
    lib.cleaninvoice_builder_add_line.restype = i32
    lib.cleaninvoice_builder_export_json.argtypes = [u64]
    lib.cleaninvoice_builder_export_json.restype = CleanInvoiceBuffer
    return lib

class InvoiceBuilder:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.cleaninvoice_builder_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = CI_EVENT_CB(self._dispatch)
        self._lib.cleaninvoice_builder_set_event_callback(self._h, self._cb_ref, None)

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
    def version(self) -> str: return self._lib.cleaninvoice_version().decode("utf-8")

    def set_property(self, key: str, value: str) -> None:
        self._lib.cleaninvoice_builder_set_property(self._h, key.encode(), value.encode())

    def add_line(self, description: str, qty: float, unit_price: float, vat_pct: float = 19.0) -> None:
        self._lib.cleaninvoice_builder_add_line(self._h, description.encode(), qty, unit_price, vat_pct)

    def export_json(self) -> str:
        buf = self._lib.cleaninvoice_builder_export_json(self._h)
        try:
            return ctypes.string_at(buf.ptr, buf.len).decode("utf-8") if buf.ptr and buf.len else ""
        finally:
            if buf.ptr: self._lib.cleaninvoice_free_buffer(buf)

    def close(self) -> None:
        if self._h:
            self._lib.cleaninvoice_builder_close(self._h)
            self._h = 0

    def __enter__(self) -> "InvoiceBuilder": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    events: list[str] = []
    with InvoiceBuilder(lib_arg) as inv:
        for ev in _EVENTS.values():
            inv.on(ev, lambda p, e=ev: events.append(e))
        inv.set_property("invoice_number", "INV-2026-100")
        inv.set_property("currency", "EUR")
        inv.add_line("Enterprise Suite License", 2.0, 499.0, 19.0)
        js = inv.export_json()
        assert "INV-2026-100" in js and len(events) >= 3
        print(f"CleanInvoice Python OO PASS (version={inv.version}, events={len(events)}, json={len(js)}B)")
