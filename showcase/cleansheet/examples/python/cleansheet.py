"""CleanSheet Python OO SDK (Properties, Native Events, Styles, Ranges, Formulas, Validation, Render).

Zero external dependencies — wraps `cleansheet_ffi.dll` / `libcleansheet_ffi.so` via `ctypes`.
"""

from __future__ import annotations

import ctypes
import json
import os
import sys
from pathlib import Path
from typing import Any, Callable, Optional


class CsBytes(ctypes.Structure):
    _fields_ = [("ptr", ctypes.POINTER(ctypes.c_uint8)), ("len", ctypes.c_size_t)]


CS_EVENT_CALLBACK = ctypes.CFUNCTYPE(
    ctypes.c_int,
    ctypes.c_uint64,
    ctypes.c_uint32,
    ctypes.c_char_p,
    ctypes.c_void_p,
)

# Native Event IDs
CS_EVT_CELL_CHANGING = 1
CS_EVT_CELL_CHANGED = 2
CS_EVT_STYLE_CHANGED = 3
CS_EVT_SHEET_ADDED = 4
CS_EVT_SHEET_RENAMED = 5
CS_EVT_SHEET_DELETED = 6
CS_EVT_BEFORE_RECALC = 7
CS_EVT_AFTER_RECALC = 8
CS_EVT_BEFORE_SAVE = 9
CS_EVT_AFTER_SAVE = 10
CS_EVT_PROPERTY_CHANGED = 11
CS_EVT_VALIDATION_FAILED = 12
CS_EVT_ROW_COL_CHANGED = 13
CS_EVT_UNDO_REDO = 14
CS_EVT_WARNING = 15

_EVENT_NAMES = {
    CS_EVT_CELL_CHANGING: "cell_changing",
    CS_EVT_CELL_CHANGED: "cell_changed",
    CS_EVT_STYLE_CHANGED: "style_changed",
    CS_EVT_SHEET_ADDED: "sheet_added",
    CS_EVT_SHEET_RENAMED: "sheet_renamed",
    CS_EVT_SHEET_DELETED: "sheet_deleted",
    CS_EVT_BEFORE_RECALC: "before_recalc",
    CS_EVT_AFTER_RECALC: "after_recalc",
    CS_EVT_BEFORE_SAVE: "before_save",
    CS_EVT_AFTER_SAVE: "after_save",
    CS_EVT_PROPERTY_CHANGED: "property_changed",
    CS_EVT_VALIDATION_FAILED: "validation_failed",
    CS_EVT_ROW_COL_CHANGED: "row_col_changed",
    CS_EVT_UNDO_REDO: "undo_redo",
    CS_EVT_WARNING: "warning",
}


CS_UDF_CALLBACK = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_char_p, ctypes.c_char_p, ctypes.c_void_p, ctypes.c_size_t, ctypes.c_void_p)


def load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleansheet_ffi.dll" if os.name == "nt" else "libcleansheet_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)

    c_str = ctypes.c_char_p
    u64 = ctypes.c_uint64
    u32 = ctypes.c_uint32
    i32 = ctypes.c_int
    f64 = ctypes.c_double
    vp = ctypes.c_void_p

    lib.cleansheet_version.restype = vp
    lib.cleansheet_free_str.argtypes = [vp]
    lib.cleansheet_free_bytes.argtypes = [CsBytes]
    lib.cleansheet_validate_json.argtypes = [c_str, ctypes.c_size_t]
    lib.cleansheet_validate_json.restype = vp
    lib.cleansheet_inspect_json.argtypes = [c_str, ctypes.c_size_t]
    lib.cleansheet_inspect_json.restype = vp
    lib.cleansheet_render_pdf.argtypes = [c_str, ctypes.c_size_t, ctypes.POINTER(CsBytes)]
    lib.cleansheet_render_pdf.restype = i32

    lib.cleansheet_wb_new.restype = u64
    lib.cleansheet_wb_open.argtypes = [c_str, ctypes.c_size_t]
    lib.cleansheet_wb_open.restype = u64
    lib.cleansheet_wb_close.argtypes = [u64]
    lib.cleansheet_wb_close.restype = i32
    lib.cleansheet_wb_set_event_callback.argtypes = [u64, CS_EVENT_CALLBACK, vp]
    lib.cleansheet_wb_set_event_callback.restype = i32
    lib.cleansheet_wb_clear_event_callback.argtypes = [u64]
    lib.cleansheet_wb_clear_event_callback.restype = i32

    lib.cleansheet_wb_get_property.argtypes = [u64, c_str]
    lib.cleansheet_wb_get_property.restype = vp
    lib.cleansheet_wb_set_property.argtypes = [u64, c_str, c_str]
    lib.cleansheet_wb_set_property.restype = i32
    lib.cleansheet_wb_get_properties_json.argtypes = [u64]
    lib.cleansheet_wb_get_properties_json.restype = vp

    lib.cleansheet_wb_sheet_count.argtypes = [u64]
    lib.cleansheet_wb_sheet_count.restype = i32
    lib.cleansheet_wb_sheet_name.argtypes = [u64, u32]
    lib.cleansheet_wb_sheet_name.restype = vp
    lib.cleansheet_wb_add_sheet.argtypes = [u64, c_str]
    lib.cleansheet_wb_add_sheet.restype = i32
    lib.cleansheet_wb_rename_sheet.argtypes = [u64, u32, c_str]
    lib.cleansheet_wb_rename_sheet.restype = i32
    lib.cleansheet_wb_delete_sheet.argtypes = [u64, u32]
    lib.cleansheet_wb_delete_sheet.restype = i32
    lib.cleansheet_wb_get_sheet_property.argtypes = [u64, u32, c_str]
    lib.cleansheet_wb_get_sheet_property.restype = vp
    lib.cleansheet_wb_set_sheet_property.argtypes = [u64, u32, c_str, c_str]
    lib.cleansheet_wb_set_sheet_property.restype = i32

    lib.cleansheet_wb_set_cell.argtypes = [u64, u32, c_str, c_str]
    lib.cleansheet_wb_set_cell.restype = i32
    lib.cleansheet_wb_get_cell.argtypes = [u64, u32, c_str]
    lib.cleansheet_wb_get_cell.restype = vp
    lib.cleansheet_wb_get_cell_json.argtypes = [u64, u32, c_str]
    lib.cleansheet_wb_get_cell_json.restype = vp
    lib.cleansheet_wb_set_cell_style_json.argtypes = [u64, u32, c_str, c_str]
    lib.cleansheet_wb_set_cell_style_json.restype = i32
    lib.cleansheet_wb_set_cell_comment.argtypes = [u64, u32, c_str, c_str]
    lib.cleansheet_wb_set_cell_comment.restype = i32
    lib.cleansheet_wb_set_cell_hyperlink.argtypes = [u64, u32, c_str, c_str, c_str]
    lib.cleansheet_wb_set_cell_hyperlink.restype = i32
    lib.cleansheet_wb_merge_cells.argtypes = [u64, u32, c_str]
    lib.cleansheet_wb_merge_cells.restype = i32
    lib.cleansheet_wb_add_table.argtypes = [u64, u32, c_str, c_str, i32, i32]
    lib.cleansheet_wb_add_table.restype = i32
    lib.cleansheet_wb_add_data_validation.argtypes = [u64, u32, c_str, c_str, c_str, c_str, i32, c_str, c_str]
    lib.cleansheet_wb_add_data_validation.restype = i32
    lib.cleansheet_wb_add_conditional_format.argtypes = [u64, u32, c_str, c_str, c_str, c_str, u32, i32]
    lib.cleansheet_wb_add_conditional_format.restype = i32
    lib.cleansheet_wb_define_name.argtypes = [u64, c_str, c_str, i32]
    lib.cleansheet_wb_define_name.restype = i32
    lib.cleansheet_wb_insert_rows.argtypes = [u64, u32, u32, u32]
    lib.cleansheet_wb_insert_rows.restype = i32
    lib.cleansheet_wb_undo.argtypes = [u64]
    lib.cleansheet_wb_undo.restype = i32
    lib.cleansheet_wb_redo.argtypes = [u64]
    lib.cleansheet_wb_redo.restype = i32
    lib.cleansheet_wb_recalc.argtypes = [u64]
    lib.cleansheet_wb_recalc.restype = i32
    lib.cleansheet_wb_recalc_json.argtypes = [u64]
    lib.cleansheet_wb_recalc_json.restype = vp
    lib.cleansheet_wb_render_svg.argtypes = [u64, u32]
    lib.cleansheet_wb_render_svg.restype = vp
    lib.cleansheet_wb_render_pdf.argtypes = [u64, ctypes.POINTER(CsBytes)]
    lib.cleansheet_wb_render_pdf.restype = i32
    lib.cleansheet_wb_save.argtypes = [u64, c_str, ctypes.POINTER(CsBytes)]
    lib.cleansheet_wb_save.restype = i32
    lib.cleansheet_wb_goal_seek.argtypes = [u64, u32, c_str, f64, c_str, ctypes.POINTER(f64)]
    lib.cleansheet_wb_goal_seek.restype = i32
    lib.cleansheet_wb_add_chart.argtypes = [u64, u32, c_str, c_str, c_str, c_str, c_str, c_str]
    lib.cleansheet_wb_add_chart.restype = i32
    lib.cleansheet_wb_add_sparkline.argtypes = [u64, u32, c_str, c_str, c_str, c_str]
    lib.cleansheet_wb_add_sparkline.restype = i32
    lib.cleansheet_wb_register_udf.argtypes = [u64, c_str, CS_UDF_CALLBACK, vp]
    lib.cleansheet_wb_register_udf.restype = i32
    return lib


def take_str(lib, ptr: int) -> str:
    if not ptr:
        return ""
    try:
        return ctypes.cast(ptr, ctypes.c_char_p).value.decode("utf-8")
    finally:
        lib.cleansheet_free_str(ptr)


def take_bytes(lib, buf: CsBytes) -> bytes:
    if not buf.ptr or buf.len == 0:
        return b""
    try:
        return bytes(ctypes.cast(buf.ptr, ctypes.POINTER(ctypes.c_ubyte * buf.len)).contents)
    finally:
        lib.cleansheet_free_bytes(buf)


class Cell:
    def __init__(self, ws: "Worksheet", a1: str):
        self._ws = ws
        self.address = a1

    @property
    def value(self) -> str:
        return take_str(self._ws._wb._lib, self._ws._wb._lib.cleansheet_wb_get_cell(self._ws._wb._h, self._ws.index, self.address.encode()))

    @value.setter
    def value(self, val: Any) -> None:
        s = "" if val is None else str(val)
        self._ws._wb._lib.cleansheet_wb_set_cell(self._ws._wb._h, self._ws.index, self.address.encode(), s.encode())

    @property
    def info(self) -> dict[str, Any]:
        return json.loads(take_str(self._ws._wb._lib, self._ws._wb._lib.cleansheet_wb_get_cell_json(self._ws._wb._h, self._ws.index, self.address.encode())))

    @property
    def comment(self) -> str:
        return self.info.get("comment", "")

    @comment.setter
    def comment(self, text: str) -> None:
        self._ws._wb._lib.cleansheet_wb_set_cell_comment(self._ws._wb._h, self._ws.index, self.address.encode(), text.encode())

    def set_style(self, **style: Any) -> "Cell":
        self._ws._wb._lib.cleansheet_wb_set_cell_style_json(self._ws._wb._h, self._ws.index, self.address.encode(), json.dumps(style).encode())
        return self


class Worksheet:
    def __init__(self, wb: "Workbook", index: int):
        self._wb = wb
        self.index = index

    def _get(self, k: str) -> str:
        return take_str(self._wb._lib, self._wb._lib.cleansheet_wb_get_sheet_property(self._wb._h, self.index, k.encode()))

    def _set(self, k: str, v: str) -> None:
        self._wb._lib.cleansheet_wb_set_sheet_property(self._wb._h, self.index, k.encode(), v.encode())

    @property
    def name(self) -> str: return self._get("name")
    @name.setter
    def name(self, v: str) -> None: self._set("name", v)

    @property
    def tab_color(self) -> str: return self._get("tab_color")
    @tab_color.setter
    def tab_color(self, v: str) -> None: self._set("tab_color", v)

    @property
    def zoom(self) -> int: return int(self._get("zoom") or 100)
    @zoom.setter
    def zoom(self, v: int) -> None: self._set("zoom", str(v))

    def freeze_panes(self, row: int, col: int) -> None:
        self._set("freeze_row", str(row))
        self._set("freeze_col", str(col))

    def __getitem__(self, a1: str) -> Cell:
        return Cell(self, a1)

    def set_range_style(self, range_a1: str, **style: Any) -> None:
        self._wb._lib.cleansheet_wb_set_cell_style_json(self._wb._h, self.index, range_a1.encode(), json.dumps(style).encode())

    def add_data_validation(self, range_a1: str, kind: str, f1: str, f2: str = "", allow_blank: bool = True, title: str = "", msg: str = "") -> None:
        self._wb._lib.cleansheet_wb_add_data_validation(
            self._wb._h, self.index, range_a1.encode(), kind.encode(), f1.encode(), f2.encode(), 1 if allow_blank else 0, title.encode(), msg.encode()
        )

    def add_conditional_format(self, range_a1: str, rule_type: str, formula: str, fill_rgb: str, priority: int = 1, stop_if_true: bool = False) -> None:
        self._wb._lib.cleansheet_wb_add_conditional_format(
            self._wb._h, self.index, range_a1.encode(), rule_type.encode(), formula.encode(), fill_rgb.encode(), priority, 1 if stop_if_true else 0
        )

    def add_chart(self, kind: str, title: str, data_range: str, anchor_from: str, anchor_to: str, category_range: str = "") -> None:
        self._wb._lib.cleansheet_wb_add_chart(
            self._wb._h, self.index, kind.encode(), title.encode(), data_range.encode(), category_range.encode(), anchor_from.encode(), anchor_to.encode()
        )

    def add_sparkline(self, kind: str, data_range: str, location_a1: str, color_rgb: str = "#2563EB") -> None:
        self._wb._lib.cleansheet_wb_add_sparkline(
            self._wb._h, self.index, kind.encode(), data_range.encode(), location_a1.encode(), color_rgb.encode()
        )

    def render_svg(self) -> str:
        return take_str(self._wb._lib, self._wb._lib.cleansheet_wb_render_svg(self._wb._h, self.index))


class Workbook:
    """High-level Pythonic Workbook with properties and native event callbacks."""

    def __init__(self, lib_path: str | None = None, _handle: int | None = None):
        self._lib = load_lib(lib_path)
        self._h = _handle if _handle is not None else self._lib.cleansheet_wb_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._udf_refs: dict[str, Any] = {}
        self._cb_ref = CS_EVENT_CALLBACK(self._dispatch_event)
        self._lib.cleansheet_wb_set_event_callback(self._h, self._cb_ref, None)

    @classmethod
    def open_bytes(cls, data: bytes, lib_path: str | None = None) -> "Workbook":
        lib = load_lib(lib_path)
        h = lib.cleansheet_wb_open(data, len(data))
        if not h:
            raise ValueError("Failed to open workbook bytes")
        return cls(lib_path=lib_path, _handle=h)

    def _dispatch_event(self, _handle: int, event_type: int, payload_ptr: bytes, _user: Any) -> int:
        ev_name = _EVENT_NAMES.get(event_type, "")
        cbs = self._handlers.get(ev_name, [])
        if not cbs:
            return 0
        payload = json.loads(payload_ptr.decode("utf-8")) if payload_ptr else {}
        for cb in cbs:
            if cb(payload) is False:
                return 1  # cancel/veto
        return 0

    def on(self, event_name: str, callback: Callable[[dict[str, Any]], Any]) -> None:
        """Subscribe to a native event (e.g. 'cell_changing', 'cell_changed', 'validation_failed', 'after_recalc').
        Return False from a cancelable handler to veto the operation."""
        self._handlers.setdefault(event_name, []).append(callback)

    @property
    def version(self) -> str: return take_str(self._lib, self._lib.cleansheet_version())

    @property
    def title(self) -> str: return take_str(self._lib, self._lib.cleansheet_wb_get_property(self._h, b"title"))
    @title.setter
    def title(self, v: str) -> None: self._lib.cleansheet_wb_set_property(self._h, b"title", v.encode())

    @property
    def author(self) -> str: return take_str(self._lib, self._lib.cleansheet_wb_get_property(self._h, b"creator"))
    @author.setter
    def author(self, v: str) -> None: self._lib.cleansheet_wb_set_property(self._h, b"creator", v.encode())

    @property
    def company(self) -> str: return take_str(self._lib, self._lib.cleansheet_wb_get_property(self._h, b"company"))
    @company.setter
    def company(self, v: str) -> None: self._lib.cleansheet_wb_set_property(self._h, b"company", v.encode())

    def set_custom_property(self, key: str, value: str) -> None:
        self._lib.cleansheet_wb_set_property(self._h, f"custom:{key}".encode(), value.encode())

    def get_custom_property(self, key: str) -> str:
        return take_str(self._lib, self._lib.cleansheet_wb_get_property(self._h, f"custom:{key}".encode()))

    def sheet(self, idx: int) -> Worksheet:
        return Worksheet(self, idx)

    def add_sheet(self, name: str) -> Worksheet:
        idx = self._lib.cleansheet_wb_add_sheet(self._h, name.encode())
        if idx < 0:
            raise ValueError(f"Cannot add sheet '{name}'")
        return Worksheet(self, idx)

    def register_udf(self, func_name: str, fn: Callable[..., Any]) -> None:
        def _trampoline(_fn, args_ptr, out_buf, out_cap, _ud):
            try:
                args = json.loads(args_ptr.decode("utf-8")) if args_ptr else []
                res = str(fn(*args)).encode("utf-8")[: max(1, out_cap) - 1]
                ctypes.memmove(out_buf, res, len(res))
                ctypes.memset(out_buf + len(res), 0, 1)
                return 0
            except Exception:
                return 1
        cb = CS_UDF_CALLBACK(_trampoline)
        self._udf_refs[func_name.upper()] = cb
        self._lib.cleansheet_wb_register_udf(self._h, func_name.encode(), cb, None)

    def recalc(self) -> dict[str, Any]:
        return json.loads(take_str(self._lib, self._lib.cleansheet_wb_recalc_json(self._h)))

    def save(self, fmt: str = "xlsx") -> bytes:
        buf = CsBytes()
        rc = self._lib.cleansheet_wb_save(self._h, fmt.encode(), ctypes.byref(buf))
        if rc != 0:
            raise RuntimeError(f"Save failed (rc={rc})")
        return take_bytes(self._lib, buf)

    def to_pdf(self) -> bytes:
        buf = CsBytes()
        rc = self._lib.cleansheet_wb_render_pdf(self._h, ctypes.byref(buf))
        if rc != 0:
            raise RuntimeError(f"PDF render failed (rc={rc})")
        return take_bytes(self._lib, buf)

    def close(self) -> None:
        if self._h:
            self._lib.cleansheet_wb_clear_event_callback(self._h)
            self._lib.cleansheet_wb_close(self._h)
            self._h = 0

    def __enter__(self) -> "Workbook": return self
    def __exit__(self, *_args: Any) -> None: self.close()


def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    seen: list[str] = []
    with Workbook(lib_path) as wb:
        assert wb.version == "1.0.0"
        wb.on("cell_changing", lambda e: False if e["a1"] == "Z99" else True)
        wb.on("cell_changed", lambda e: seen.append(f"cell:{e['a1']}={e['new_value']}"))
        wb.on("validation_failed", lambda e: (seen.append(f"val_fail:{e['a1']}"), False)[1])
        wb.on("after_recalc", lambda e: seen.append(f"recalc:{e['evaluated_cells']}"))

        wb.title = "Python SDK Report"
        wb.author = "RenderLabels"
        wb.company = "RenderLabels"
        wb.set_custom_property("Env", "Prod")
        assert wb.title == "Python SDK Report" and wb.get_custom_property("Env") == "Prod"

        ws = wb.sheet(0)
        ws.name = "Forecast"
        ws.tab_color = "0F766E"
        ws.freeze_panes(1, 0)
        ws["A1"].value = 100
        ws["A2"].value = "=A1*1.19"
        ws["A2"].set_style(bold=True, number_format="#,##0.00", fill_color="ECFDF5")
        ws["Z99"].value = "BLOCKED"
        assert ws["Z99"].value == ""

        ws.add_data_validation("B1:B5", "whole", "1", "100", False, "Bounds", "1..100")
        ws["B1"].value = 999  # vetoed by validation_failed handler
        assert ws["B1"].value == ""
        ws["B1"].value = 50
        assert ws["B1"].value == "50"

        rep = wb.recalc()
        assert ws["A2"].value == "119", f"Unexpected A2={ws['A2'].value}"
        xlsx_bytes = wb.save("xlsx")
        pdf_bytes = wb.to_pdf()
        assert pdf_bytes.startswith(b"%PDF-")

        val_rep = json.loads(take_str(wb._lib, wb._lib.cleansheet_validate_json(xlsx_bytes, len(xlsx_bytes))))
        assert val_rep["valid"] is True
        assert any(s.startswith("val_fail:B1") for s in seen)

        print(f"Python OO SDK PASS (version={wb.version}, A2={ws['A2'].value}, events={len(seen)}, xlsx={len(xlsx_bytes)}B, pdf={len(pdf_bytes)}B)")


if __name__ == "__main__":
    main()
