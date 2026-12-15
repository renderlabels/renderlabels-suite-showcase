using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace CleanSheet;

// ---------------------------------------------------------------------------
// Native P/Invoke Layer
// ---------------------------------------------------------------------------

[StructLayout(LayoutKind.Sequential)]
internal struct CsBytes
{
    public IntPtr Ptr;
    public UIntPtr Len;
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate int CsNativeEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeMethods
{
    private const string Lib = "cleansheet_ffi";

    public const int CS_OK = 0;
    public const int CS_ERR_INVALID_ARG = 1;
    public const int CS_ERR_PARSE = 2;
    public const int CS_ERR_HANDLE = 3;
    public const int CS_ERR_CANCELLED = 4;
    public const int CS_ERR_VALIDATION = 5;

    public const uint CS_EVT_CELL_CHANGING = 1;
    public const uint CS_EVT_CELL_CHANGED = 2;
    public const uint CS_EVT_STYLE_CHANGED = 3;
    public const uint CS_EVT_SHEET_ADDED = 4;
    public const uint CS_EVT_SHEET_RENAMED = 5;
    public const uint CS_EVT_SHEET_DELETED = 6;
    public const uint CS_EVT_BEFORE_RECALC = 7;
    public const uint CS_EVT_AFTER_RECALC = 8;
    public const uint CS_EVT_BEFORE_SAVE = 9;
    public const uint CS_EVT_AFTER_SAVE = 10;
    public const uint CS_EVT_PROPERTY_CHANGED = 11;
    public const uint CS_EVT_VALIDATION_FAILED = 12;
    public const uint CS_EVT_ROW_COL_CHANGED = 13;
    public const uint CS_EVT_UNDO_REDO = 14;
    public const uint CS_EVT_WARNING = 15;

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_version();

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern void cleansheet_free_str(IntPtr ptr);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern void cleansheet_free_bytes(CsBytes buf);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_set_license_key([MarshalAs(UnmanagedType.LPUTF8Str)] string key);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_license_status_json();

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_inspect_json(byte[] data, UIntPtr len);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_validate_json(byte[] data, UIntPtr len);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_render_chart_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong cleansheet_wb_new();

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong cleansheet_wb_open(byte[] data, UIntPtr len);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_close(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_event_callback(ulong handle, CsNativeEventCallback? cb, IntPtr userData);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_clear_event_callback(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_get_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_get_properties_json(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_sheet_count(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_sheet_name(ulong handle, uint sheetIdx);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_add_sheet(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string name);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_rename_sheet(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string newName);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_delete_sheet(ulong handle, uint sheetIdx);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_clone_sheet(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string newName);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_get_sheet_property(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_sheet_property(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_row_height(ulong handle, uint sheetIdx, uint row0, double heightPt);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_col_width(ulong handle, uint sheetIdx, uint col0, double widthChars);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_row_hidden(ulong handle, uint sheetIdx, uint row0, int hidden);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_col_hidden(ulong handle, uint sheetIdx, uint col0, int hidden);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_autofit_columns(ulong handle, uint sheetIdx);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_insert_rows(ulong handle, uint sheetIdx, uint atRow, uint count);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_delete_rows(ulong handle, uint sheetIdx, uint atRow, uint count);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_insert_cols(ulong handle, uint sheetIdx, uint atCol, uint count);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_delete_cols(ulong handle, uint sheetIdx, uint atCol, uint count);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_cell(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1, [MarshalAs(UnmanagedType.LPUTF8Str)] string val);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_cell_typed(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1, [MarshalAs(UnmanagedType.LPUTF8Str)] string kind, [MarshalAs(UnmanagedType.LPUTF8Str)] string val);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_get_cell(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_get_cell_json(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_cell_style_json(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1, [MarshalAs(UnmanagedType.LPUTF8Str)] string styleJson);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_cell_comment(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1, [MarshalAs(UnmanagedType.LPUTF8Str)] string comment);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_cell_hyperlink(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1, [MarshalAs(UnmanagedType.LPUTF8Str)] string target, [MarshalAs(UnmanagedType.LPUTF8Str)] string tooltip);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_merge_cells(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_unmerge_cells(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_clear_range(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_copy_range(ulong handle, uint srcSheet, [MarshalAs(UnmanagedType.LPUTF8Str)] string srcRangeA1, uint dstSheet, [MarshalAs(UnmanagedType.LPUTF8Str)] string dstA1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_add_table(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1, int headerRow, int totalsRow);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_set_autofilter(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_apply_autofilter(ulong handle, uint sheetIdx, uint colRel, [MarshalAs(UnmanagedType.LPUTF8Str)] string allowedCsv);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_sort_range(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1, int hasHeader, uint colRel, int ascending);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_add_data_validation(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1, [MarshalAs(UnmanagedType.LPUTF8Str)] string kind, [MarshalAs(UnmanagedType.LPUTF8Str)] string formula1, [MarshalAs(UnmanagedType.LPUTF8Str)] string formula2, int allowBlank, [MarshalAs(UnmanagedType.LPUTF8Str)] string errorTitle, [MarshalAs(UnmanagedType.LPUTF8Str)] string errorMsg);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_add_conditional_format(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string rangeA1, [MarshalAs(UnmanagedType.LPUTF8Str)] string ruleType, [MarshalAs(UnmanagedType.LPUTF8Str)] string formula, [MarshalAs(UnmanagedType.LPUTF8Str)] string fillRgb, uint priority, int stopIfTrue);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_define_name(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, [MarshalAs(UnmanagedType.LPUTF8Str)] string expr, int localSheetIdx);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_get_defined_names_json(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_refresh_pivot_json(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_goal_seek(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string targetA1, double targetVal, [MarshalAs(UnmanagedType.LPUTF8Str)] string changingA1, out double solution);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_add_chart(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string kind, [MarshalAs(UnmanagedType.LPUTF8Str)] string title, [MarshalAs(UnmanagedType.LPUTF8Str)] string dataRange, [MarshalAs(UnmanagedType.LPUTF8Str)] string categoryRange, [MarshalAs(UnmanagedType.LPUTF8Str)] string anchorFromA1, [MarshalAs(UnmanagedType.LPUTF8Str)] string anchorToA1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_add_sparkline(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string kind, [MarshalAs(UnmanagedType.LPUTF8Str)] string dataRange, [MarshalAs(UnmanagedType.LPUTF8Str)] string locationA1, [MarshalAs(UnmanagedType.LPUTF8Str)] string colorRgb);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int CsNativeUdfCallback(IntPtr funcName, IntPtr argsJson, IntPtr outBuf, UIntPtr outCap, IntPtr userData);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_register_udf(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string funcName, CsNativeUdfCallback? cb, IntPtr userData);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_apply_template_json(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string dataJson);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_recalc(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_recalc_json(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_trace_precedents_json(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_trace_dependents_json(ulong handle, uint sheetIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_undo(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_redo(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr cleansheet_wb_render_svg(ulong handle, uint sheetIdx);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_render_pdf(ulong handle, out CsBytes outBytes);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_render_png(ulong handle, uint sheetIdx, uint width, uint height, out CsBytes outBytes);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    public static extern int cleansheet_wb_save(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string formatName, out CsBytes outBytes);

    public static string TakeStr(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return "";
        try { return Marshal.PtrToStringUTF8(ptr) ?? ""; }
        finally { cleansheet_free_str(ptr); }
    }

    public static byte[] TakeBytes(CsBytes buf)
    {
        if (buf.Ptr == IntPtr.Zero || buf.Len == UIntPtr.Zero) return Array.Empty<byte>();
        try
        {
            int len = checked((int)buf.Len.ToUInt64());
            var arr = new byte[len];
            Marshal.Copy(buf.Ptr, arr, 0, len);
            return arr;
        }
        finally
        {
            cleansheet_free_bytes(buf);
        }
    }
}

// ---------------------------------------------------------------------------
// Enums & Event Arguments
// ---------------------------------------------------------------------------

public enum CalcMode { Automatic, AutoExceptTables, Manual }
public enum DateSystem { Epoch1900, Epoch1904 }
public enum SheetVisibility { Visible, Hidden, VeryHidden }
public enum PageOrientation { Portrait, Landscape }

public sealed class CellChangingEventArgs : CancelEventArgs
{
    public uint SheetIndex { get; init; }
    public string Address { get; init; } = "";
    public uint Row { get; init; }
    public uint Column { get; init; }
    public string OldValue { get; init; } = "";
    public string NewValue { get; init; } = "";
}

public sealed class CellChangedEventArgs : EventArgs
{
    public uint SheetIndex { get; init; }
    public string Address { get; init; } = "";
    public uint Row { get; init; }
    public uint Column { get; init; }
    public string OldValue { get; init; } = "";
    public string NewValue { get; init; } = "";
    public string Formula { get; init; } = "";
}

public sealed class StyleChangedEventArgs : EventArgs
{
    public uint SheetIndex { get; init; }
    public string Range { get; init; } = "";
    public int CellsStyled { get; init; }
}

public sealed class SheetEventArgs : EventArgs
{
    public int SheetIndex { get; init; }
    public string Name { get; init; } = "";
}

public sealed class SheetRenamedEventArgs : EventArgs
{
    public uint SheetIndex { get; init; }
    public string OldName { get; init; } = "";
    public string NewName { get; init; } = "";
}

public sealed class RecalculatedEventArgs : EventArgs
{
    public int EvaluatedCells { get; init; }
    public int CircularReferences { get; init; }
    public int Iterations { get; init; }
}

public sealed class BeforeSaveEventArgs : CancelEventArgs
{
    public string Format { get; init; } = "";
}

public sealed class AfterSaveEventArgs : EventArgs
{
    public string Format { get; init; } = "";
    public long ByteCount { get; init; }
}

public sealed class WorkbookPropertyChangedEventArgs : EventArgs
{
    public string Scope { get; init; } = "";
    public int? SheetIndex { get; init; }
    public string PropertyName { get; init; } = "";
    public string OldValue { get; init; } = "";
    public string NewValue { get; init; } = "";
}

public sealed class ValidationFailedEventArgs : CancelEventArgs
{
    public uint SheetIndex { get; init; }
    public string Address { get; init; } = "";
    public string AttemptedValue { get; init; } = "";
    public string ErrorTitle { get; init; } = "";
    public string ErrorMessage { get; init; } = "";
}

public sealed class RowColChangedEventArgs : EventArgs
{
    public uint SheetIndex { get; init; }
    public string Axis { get; init; } = "";
    public string Operation { get; init; } = "";
    public uint Index { get; init; }
    public uint Count { get; init; }
}

public sealed class UndoRedoEventArgs : EventArgs
{
    public string Operation { get; init; } = "";
}

public sealed class CellRef
{
    public int SheetIndex { get; init; }
    public string Address { get; init; } = "";
}

// ---------------------------------------------------------------------------
// Fluent CellStyle Builder
// ---------------------------------------------------------------------------

public sealed class CellStyle
{
    public string? FontName { get; set; }
    public double? FontSize { get; set; }
    public bool? Bold { get; set; }
    public bool? Italic { get; set; }
    public bool? Underline { get; set; }
    public bool? Strikethrough { get; set; }
    public string? FontColor { get; set; }
    public string? FillPattern { get; set; }
    public string? FillColor { get; set; }
    public string? BorderAll { get; set; }
    public string? BorderLeft { get; set; }
    public string? BorderRight { get; set; }
    public string? BorderTop { get; set; }
    public string? BorderBottom { get; set; }
    public string? BorderColor { get; set; }
    public string? Horizontal { get; set; }
    public string? Vertical { get; set; }
    public bool? WrapText { get; set; }
    public bool? ShrinkToFit { get; set; }
    public int? TextRotation { get; set; }
    public int? Indent { get; set; }
    public string? NumberFormat { get; set; }
    public bool? Locked { get; set; }
    public bool? HiddenFormula { get; set; }

    internal string ToJson()
    {
        var dict = new Dictionary<string, object?>();
        if (FontName is not null) dict["font_name"] = FontName;
        if (FontSize is not null) dict["font_size"] = FontSize;
        if (Bold is not null) dict["bold"] = Bold;
        if (Italic is not null) dict["italic"] = Italic;
        if (Underline is not null) dict["underline"] = Underline;
        if (Strikethrough is not null) dict["strikethrough"] = Strikethrough;
        if (FontColor is not null) dict["font_color"] = FontColor;
        if (FillPattern is not null) dict["fill_pattern"] = FillPattern;
        if (FillColor is not null) dict["fill_color"] = FillColor;
        if (BorderAll is not null) dict["border_all"] = BorderAll;
        if (BorderLeft is not null) dict["border_left"] = BorderLeft;
        if (BorderRight is not null) dict["border_right"] = BorderRight;
        if (BorderTop is not null) dict["border_top"] = BorderTop;
        if (BorderBottom is not null) dict["border_bottom"] = BorderBottom;
        if (BorderColor is not null) dict["border_color"] = BorderColor;
        if (Horizontal is not null) dict["horizontal"] = Horizontal;
        if (Vertical is not null) dict["vertical"] = Vertical;
        if (WrapText is not null) dict["wrap_text"] = WrapText;
        if (ShrinkToFit is not null) dict["shrink_to_fit"] = ShrinkToFit;
        if (TextRotation is not null) dict["text_rotation"] = TextRotation;
        if (Indent is not null) dict["indent"] = Indent;
        if (NumberFormat is not null) dict["number_format"] = NumberFormat;
        if (Locked is not null) dict["locked"] = Locked;
        if (HiddenFormula is not null) dict["hidden_formula"] = HiddenFormula;
        return JsonSerializer.Serialize(dict);
    }
}

// ---------------------------------------------------------------------------
// CleanSheetWorkbook (Main Entry Point with Properties + Native Events)
// ---------------------------------------------------------------------------

public sealed class CleanSheetWorkbook : IDisposable, INotifyPropertyChanged
{
    private ulong _handle;
    private readonly CsNativeEventCallback _nativeCallback;
    private bool _disposed;

    public static string EngineVersion => NativeMethods.TakeStr(NativeMethods.cleansheet_version());

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler<CellChangingEventArgs>? CellChanging;
    public event EventHandler<CellChangedEventArgs>? CellChanged;
    public event EventHandler<StyleChangedEventArgs>? StyleChanged;
    public event EventHandler<SheetEventArgs>? SheetAdded;
    public event EventHandler<SheetRenamedEventArgs>? SheetRenamed;
    public event EventHandler<SheetEventArgs>? SheetDeleted;
    public event EventHandler<CancelEventArgs>? BeforeRecalculate;
    public event EventHandler<RecalculatedEventArgs>? AfterRecalculate;
    public event EventHandler<BeforeSaveEventArgs>? BeforeSave;
    public event EventHandler<AfterSaveEventArgs>? AfterSave;
    public event EventHandler<WorkbookPropertyChangedEventArgs>? WorkbookPropertyChanged;
    public event EventHandler<ValidationFailedEventArgs>? ValidationFailed;
    public event EventHandler<RowColChangedEventArgs>? RowColChanged;
    public event EventHandler<UndoRedoEventArgs>? UndoRedoPerformed;

    public WorksheetCollection Worksheets { get; }
    public CustomPropertyCollection CustomProperties { get; }

    public CleanSheetWorkbook()
    {
        _handle = NativeMethods.cleansheet_wb_new();
        if (_handle == 0) throw new InvalidOperationException("Failed to create CleanSheet workbook.");
        _nativeCallback = OnNativeEvent;
        NativeMethods.cleansheet_wb_set_event_callback(_handle, _nativeCallback, IntPtr.Zero);
        Worksheets = new WorksheetCollection(this);
        CustomProperties = new CustomPropertyCollection(this);
    }

    private CleanSheetWorkbook(ulong handle)
    {
        _handle = handle;
        _nativeCallback = OnNativeEvent;
        NativeMethods.cleansheet_wb_set_event_callback(_handle, _nativeCallback, IntPtr.Zero);
        Worksheets = new WorksheetCollection(this);
        CustomProperties = new CustomPropertyCollection(this);
    }

    public static CleanSheetWorkbook Open(byte[] bytes)
    {
        ulong h = NativeMethods.cleansheet_wb_open(bytes, (UIntPtr)bytes.Length);
        if (h == 0) throw new InvalidDataException("Failed to open spreadsheet bytes.");
        return new CleanSheetWorkbook(h);
    }

    public static CleanSheetWorkbook OpenFile(string path) => Open(File.ReadAllBytes(path));

    public static string ValidateBytes(byte[] data) =>
        NativeMethods.TakeStr(NativeMethods.cleansheet_validate_json(data, (UIntPtr)data.Length));

    public static string InspectBytes(byte[] data) =>
        NativeMethods.TakeStr(NativeMethods.cleansheet_inspect_json(data, (UIntPtr)data.Length));

    public static string RenderChartSvg(string title, string kind, string[] categories, string seriesName, double[] values, int width = 520, int height = 300)
    {
        var spec = new
        {
            title,
            kind,
            width,
            height,
            categories,
            series_name = seriesName,
            values = Array.ConvertAll(values, v => v.ToString(CultureInfo.InvariantCulture))
        };
        return NativeMethods.TakeStr(NativeMethods.cleansheet_render_chart_svg(JsonSerializer.Serialize(spec)));
    }

    internal ulong Handle
    {
        get
        {
            if (_disposed) throw new ObjectDisposedException(nameof(CleanSheetWorkbook));
            return _handle;
        }
    }

    // --- Workbook Properties ---

    internal string GetProp(string key) => NativeMethods.TakeStr(NativeMethods.cleansheet_wb_get_property(Handle, key));

    internal void SetProp(string key, string value, string? clrPropName = null)
    {
        int rc = NativeMethods.cleansheet_wb_set_property(Handle, key, value);
        if (rc != NativeMethods.CS_OK) throw new ArgumentException($"Failed to set workbook property '{key}'.");
        if (clrPropName is not null) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clrPropName));
    }

    public string Title { get => GetProp("title"); set => SetProp("title", value, nameof(Title)); }
    public string Author { get => GetProp("creator"); set => SetProp("creator", value, nameof(Author)); }
    public string Subject { get => GetProp("subject"); set => SetProp("subject", value, nameof(Subject)); }
    public string Description { get => GetProp("description"); set => SetProp("description", value, nameof(Description)); }
    public string Keywords { get => GetProp("keywords"); set => SetProp("keywords", value, nameof(Keywords)); }
    public string Category { get => GetProp("category"); set => SetProp("category", value, nameof(Category)); }
    public string Company { get => GetProp("company"); set => SetProp("company", value, nameof(Company)); }
    public string Manager { get => GetProp("manager"); set => SetProp("manager", value, nameof(Manager)); }
    public string LastModifiedBy { get => GetProp("last_modified_by"); set => SetProp("last_modified_by", value, nameof(LastModifiedBy)); }

    public CalcMode CalcMode
    {
        get => GetProp("calc_mode") switch
        {
            "manual" => CalcMode.Manual,
            "auto_except_tables" => CalcMode.AutoExceptTables,
            _ => CalcMode.Automatic
        };
        set => SetProp("calc_mode", value switch
        {
            CalcMode.Manual => "manual",
            CalcMode.AutoExceptTables => "auto_except_tables",
            _ => "automatic"
        }, nameof(CalcMode));
    }

    public DateSystem DateSystem
    {
        get => GetProp("date_system") == "1904" ? DateSystem.Epoch1904 : DateSystem.Epoch1900;
        set => SetProp("date_system", value == DateSystem.Epoch1904 ? "1904" : "1900", nameof(DateSystem));
    }

    public bool FullCalcOnLoad
    {
        get => GetProp("full_calc_on_load") == "true";
        set => SetProp("full_calc_on_load", value ? "true" : "false", nameof(FullCalcOnLoad));
    }

    public string GetPropertiesJson() => NativeMethods.TakeStr(NativeMethods.cleansheet_wb_get_properties_json(Handle));

    // --- Workbook Operations ---

    public RecalculatedEventArgs Recalculate()
    {
        string json = NativeMethods.TakeStr(NativeMethods.cleansheet_wb_recalc_json(Handle));
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        return new RecalculatedEventArgs
        {
            EvaluatedCells = root.TryGetProperty("evaluated_cells", out var ec) ? ec.GetInt32() : 0,
            CircularReferences = root.TryGetProperty("circular_refs", out var cr) ? cr.GetInt32() : 0,
            Iterations = root.TryGetProperty("iterations", out var it) ? it.GetInt32() : 0
        };
    }

    public void DefineName(string name, string formulaOrRange, int? localSheetIndex = null)
    {
        int rc = NativeMethods.cleansheet_wb_define_name(Handle, name, formulaOrRange, localSheetIndex ?? -1);
        if (rc != NativeMethods.CS_OK) throw new ArgumentException($"Failed to define name '{name}'.");
    }

    public string GetDefinedNamesJson() => NativeMethods.TakeStr(NativeMethods.cleansheet_wb_get_defined_names_json(Handle));

    public string RefreshPivot(string name, string sourceSheet, string sourceRange, string destSheet, string destCell, string[] rowFields, string valueField, string aggregation = "sum")
    {
        var spec = new
        {
            name,
            source_sheet = sourceSheet,
            source_range = sourceRange,
            dest_sheet = destSheet,
            dest_cell = destCell,
            row_fields = rowFields,
            value_field = valueField,
            aggregation
        };
        return NativeMethods.TakeStr(NativeMethods.cleansheet_wb_refresh_pivot_json(Handle, JsonSerializer.Serialize(spec)));
    }

    private readonly Dictionary<string, NativeMethods.CsNativeUdfCallback> _udfDelegates = new(StringComparer.OrdinalIgnoreCase);

    public void RegisterUdf(string name, Func<JsonElement[], string> handler)
    {
        NativeMethods.CsNativeUdfCallback cb = (fnPtr, argsPtr, outBuf, outCap, _) =>
        {
            try
            {
                string argsJson = Marshal.PtrToStringUTF8(argsPtr) ?? "[]";
                using var doc = JsonDocument.Parse(argsJson);
                var arr = doc.RootElement.EnumerateArray().ToArray();
                string res = handler(arr) ?? "";
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(res);
                int maxLen = (int)Math.Min((ulong)bytes.Length, Math.Max(1UL, (ulong)outCap) - 1UL);
                if (maxLen > 0) Marshal.Copy(bytes, 0, outBuf, maxLen);
                Marshal.WriteByte(outBuf, maxLen, 0);
                return 0;
            }
            catch { return 1; }
        };
        _udfDelegates[name] = cb;
        int rc = NativeMethods.cleansheet_wb_register_udf(Handle, name, cb, IntPtr.Zero);
        if (rc != NativeMethods.CS_OK) throw new ArgumentException($"Failed to register UDF '{name}'.");
    }

    public double GoalSeek(uint sheetIndex, string targetA1, double targetValue, string changingA1)
    {
        int rc = NativeMethods.cleansheet_wb_goal_seek(Handle, sheetIndex, targetA1, targetValue, changingA1, out double sol);
        if (rc != NativeMethods.CS_OK) throw new InvalidOperationException("Goal seek failed to converge.");
        return sol;
    }

    public int ApplyTemplate(IDictionary<string, string> variables) =>
        NativeMethods.cleansheet_wb_apply_template_json(Handle, JsonSerializer.Serialize(variables));

    public bool Undo() => NativeMethods.cleansheet_wb_undo(Handle) == NativeMethods.CS_OK;
    public bool Redo() => NativeMethods.cleansheet_wb_redo(Handle) == NativeMethods.CS_OK;

    public byte[] Save(string format = "xlsx")
    {
        int rc = NativeMethods.cleansheet_wb_save(Handle, format, out CsBytes buf);
        if (rc == NativeMethods.CS_ERR_CANCELLED) return Array.Empty<byte>();
        if (rc != NativeMethods.CS_OK) throw new InvalidOperationException($"Save failed for format '{format}' (rc={rc}).");
        return NativeMethods.TakeBytes(buf);
    }

    public void SaveAs(string path, string format = "xlsx")
    {
        var bytes = Save(format);
        if (bytes.Length > 0) File.WriteAllBytes(path, bytes);
    }

    public byte[] ToPdf()
    {
        int rc = NativeMethods.cleansheet_wb_render_pdf(Handle, out CsBytes buf);
        if (rc != NativeMethods.CS_OK) throw new InvalidOperationException($"PDF render failed (rc={rc}).");
        return NativeMethods.TakeBytes(buf);
    }

    // --- Native Event Dispatcher ---

    private int OnNativeEvent(ulong handle, uint eventType, IntPtr payloadPtr, IntPtr userData)
    {
        string json = payloadPtr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(payloadPtr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            static string S(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : "";
            static uint U(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.TryGetUInt32(out var n) ? n : 0;
            static int I(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.TryGetInt32(out var n) ? n : 0;

            switch (eventType)
            {
                case NativeMethods.CS_EVT_CELL_CHANGING:
                {
                    var args = new CellChangingEventArgs
                    {
                        SheetIndex = U(root, "sheet_index"),
                        Address = S(root, "a1"),
                        Row = U(root, "row"),
                        Column = U(root, "col"),
                        OldValue = S(root, "old_value"),
                        NewValue = S(root, "new_value")
                    };
                    CellChanging?.Invoke(this, args);
                    return args.Cancel ? 1 : 0;
                }
                case NativeMethods.CS_EVT_CELL_CHANGED:
                    CellChanged?.Invoke(this, new CellChangedEventArgs
                    {
                        SheetIndex = U(root, "sheet_index"),
                        Address = S(root, "a1"),
                        Row = U(root, "row"),
                        Column = U(root, "col"),
                        OldValue = S(root, "old_value"),
                        NewValue = S(root, "new_value"),
                        Formula = S(root, "formula")
                    });
                    return 0;
                case NativeMethods.CS_EVT_STYLE_CHANGED:
                    StyleChanged?.Invoke(this, new StyleChangedEventArgs
                    {
                        SheetIndex = U(root, "sheet_index"),
                        Range = S(root, "range"),
                        CellsStyled = I(root, "cells_styled")
                    });
                    return 0;
                case NativeMethods.CS_EVT_SHEET_ADDED:
                    SheetAdded?.Invoke(this, new SheetEventArgs { SheetIndex = I(root, "sheet_index"), Name = S(root, "name") });
                    return 0;
                case NativeMethods.CS_EVT_SHEET_RENAMED:
                    SheetRenamed?.Invoke(this, new SheetRenamedEventArgs
                    {
                        SheetIndex = U(root, "sheet_index"),
                        OldName = S(root, "old_name"),
                        NewName = S(root, "new_name")
                    });
                    return 0;
                case NativeMethods.CS_EVT_SHEET_DELETED:
                    SheetDeleted?.Invoke(this, new SheetEventArgs { SheetIndex = I(root, "sheet_index"), Name = S(root, "name") });
                    return 0;
                case NativeMethods.CS_EVT_BEFORE_RECALC:
                {
                    var args = new CancelEventArgs();
                    BeforeRecalculate?.Invoke(this, args);
                    return args.Cancel ? 1 : 0;
                }
                case NativeMethods.CS_EVT_AFTER_RECALC:
                    AfterRecalculate?.Invoke(this, new RecalculatedEventArgs
                    {
                        EvaluatedCells = I(root, "evaluated_cells"),
                        CircularReferences = I(root, "circular_refs"),
                        Iterations = I(root, "iterations")
                    });
                    return 0;
                case NativeMethods.CS_EVT_BEFORE_SAVE:
                {
                    var args = new BeforeSaveEventArgs { Format = S(root, "format") };
                    BeforeSave?.Invoke(this, args);
                    return args.Cancel ? 1 : 0;
                }
                case NativeMethods.CS_EVT_AFTER_SAVE:
                    AfterSave?.Invoke(this, new AfterSaveEventArgs
                    {
                        Format = S(root, "format"),
                        ByteCount = root.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0
                    });
                    return 0;
                case NativeMethods.CS_EVT_PROPERTY_CHANGED:
                    WorkbookPropertyChanged?.Invoke(this, new WorkbookPropertyChangedEventArgs
                    {
                        Scope = S(root, "scope"),
                        SheetIndex = root.TryGetProperty("sheet_index", out var si) && si.TryGetInt32(out var sidx) ? sidx : null,
                        PropertyName = S(root, "key"),
                        OldValue = S(root, "old_value"),
                        NewValue = S(root, "new_value")
                    });
                    return 0;
                case NativeMethods.CS_EVT_VALIDATION_FAILED:
                {
                    var args = new ValidationFailedEventArgs
                    {
                        SheetIndex = U(root, "sheet_index"),
                        Address = S(root, "a1"),
                        AttemptedValue = S(root, "value"),
                        ErrorTitle = S(root, "title"),
                        ErrorMessage = S(root, "message")
                    };
                    ValidationFailed?.Invoke(this, args);
                    return args.Cancel ? 1 : 0;
                }
                case NativeMethods.CS_EVT_ROW_COL_CHANGED:
                    RowColChanged?.Invoke(this, new RowColChangedEventArgs
                    {
                        SheetIndex = U(root, "sheet_index"),
                        Axis = S(root, "axis"),
                        Operation = S(root, "op"),
                        Index = U(root, "index"),
                        Count = U(root, "count")
                    });
                    return 0;
                case NativeMethods.CS_EVT_UNDO_REDO:
                    UndoRedoPerformed?.Invoke(this, new UndoRedoEventArgs { Operation = S(root, "op") });
                    return 0;
            }
        }
        catch
        {
            // Never let managed exceptions cross the native C ABI boundary.
        }
        return 0;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_handle != 0)
        {
            NativeMethods.cleansheet_wb_clear_event_callback(_handle);
            NativeMethods.cleansheet_wb_close(_handle);
            _handle = 0;
        }
        GC.SuppressFinalize(this);
    }

    ~CleanSheetWorkbook() => Dispose();
}

// ---------------------------------------------------------------------------
// Custom Properties & Worksheet Collection
// ---------------------------------------------------------------------------

public sealed class CustomPropertyCollection
{
    private readonly CleanSheetWorkbook _wb;
    internal CustomPropertyCollection(CleanSheetWorkbook wb) => _wb = wb;

    public string this[string name]
    {
        get => _wb.GetProp($"custom:{name}");
        set => _wb.SetProp($"custom:{name}", value);
    }
}

public sealed class WorksheetCollection : IEnumerable<CleanSheetWorksheet>
{
    private readonly CleanSheetWorkbook _wb;
    internal WorksheetCollection(CleanSheetWorkbook wb) => _wb = wb;

    public int Count => NativeMethods.cleansheet_wb_sheet_count(_wb.Handle);

    public CleanSheetWorksheet this[int index]
    {
        get
        {
            if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
            return new CleanSheetWorksheet(_wb, (uint)index);
        }
    }

    public CleanSheetWorksheet this[string name]
    {
        get
        {
            int n = Count;
            for (int i = 0; i < n; i++)
            {
                string nm = NativeMethods.TakeStr(NativeMethods.cleansheet_wb_sheet_name(_wb.Handle, (uint)i));
                if (string.Equals(nm, name, StringComparison.OrdinalIgnoreCase))
                    return new CleanSheetWorksheet(_wb, (uint)i);
            }
            throw new KeyNotFoundException($"Worksheet '{name}' not found.");
        }
    }

    public CleanSheetWorksheet Add(string name)
    {
        int idx = NativeMethods.cleansheet_wb_add_sheet(_wb.Handle, name);
        if (idx < 0) throw new ArgumentException($"Failed to add worksheet '{name}'.");
        return new CleanSheetWorksheet(_wb, (uint)idx);
    }

    public void Delete(int index)
    {
        int rc = NativeMethods.cleansheet_wb_delete_sheet(_wb.Handle, (uint)index);
        if (rc != NativeMethods.CS_OK) throw new InvalidOperationException($"Failed to delete worksheet at index {index}.");
    }

    public IEnumerator<CleanSheetWorksheet> GetEnumerator()
    {
        int n = Count;
        for (int i = 0; i < n; i++) yield return new CleanSheetWorksheet(_wb, (uint)i);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// ---------------------------------------------------------------------------
// CleanSheetWorksheet & PageSetup
// ---------------------------------------------------------------------------

public sealed class WorksheetPageSetup
{
    private readonly CleanSheetWorksheet _ws;
    internal WorksheetPageSetup(CleanSheetWorksheet ws) => _ws = ws;

    public PageOrientation Orientation
    {
        get => _ws.GetProp("orientation") == "landscape" ? PageOrientation.Landscape : PageOrientation.Portrait;
        set => _ws.SetProp("orientation", value == PageOrientation.Landscape ? "landscape" : "portrait");
    }

    public int PaperSize
    {
        get => int.TryParse(_ws.GetProp("paper_size"), out var v) ? v : 9;
        set => _ws.SetProp("paper_size", value.ToString(CultureInfo.InvariantCulture));
    }

    public int ScalePercent
    {
        get => int.TryParse(_ws.GetProp("scale_percent"), out var v) ? v : 100;
        set => _ws.SetProp("scale_percent", value.ToString(CultureInfo.InvariantCulture));
    }

    public int FitToWidth
    {
        get => int.TryParse(_ws.GetProp("fit_to_width"), out var v) ? v : 0;
        set => _ws.SetProp("fit_to_width", value.ToString(CultureInfo.InvariantCulture));
    }

    public int FitToHeight
    {
        get => int.TryParse(_ws.GetProp("fit_to_height"), out var v) ? v : 0;
        set => _ws.SetProp("fit_to_height", value.ToString(CultureInfo.InvariantCulture));
    }

    public string Header { get => _ws.GetProp("header"); set => _ws.SetProp("header", value); }
    public string Footer { get => _ws.GetProp("footer"); set => _ws.SetProp("footer", value); }
    public bool PrintGridlines { get => _ws.GetProp("print_gridlines") == "true"; set => _ws.SetProp("print_gridlines", value ? "true" : "false"); }
    public bool PrintHeadings { get => _ws.GetProp("print_headings") == "true"; set => _ws.SetProp("print_headings", value ? "true" : "false"); }
    public string PrintArea { get => _ws.GetProp("print_area"); set => _ws.SetProp("print_area", value); }
}

public sealed class CleanSheetWorksheet
{
    internal readonly CleanSheetWorkbook Workbook;
    public uint Index { get; }
    public WorksheetPageSetup PageSetup { get; }

    internal CleanSheetWorksheet(CleanSheetWorkbook wb, uint index)
    {
        Workbook = wb;
        Index = index;
        PageSetup = new WorksheetPageSetup(this);
    }

    internal string GetProp(string key) => NativeMethods.TakeStr(NativeMethods.cleansheet_wb_get_sheet_property(Workbook.Handle, Index, key));

    internal void SetProp(string key, string value)
    {
        int rc = NativeMethods.cleansheet_wb_set_sheet_property(Workbook.Handle, Index, key, value);
        if (rc != NativeMethods.CS_OK) throw new ArgumentException($"Failed to set worksheet property '{key}'='{value}'.");
    }

    public string Name { get => GetProp("name"); set => SetProp("name", value); }
    public SheetVisibility Visibility
    {
        get => GetProp("visibility") switch
        {
            "hidden" => SheetVisibility.Hidden,
            "very_hidden" => SheetVisibility.VeryHidden,
            _ => SheetVisibility.Visible
        };
        set => SetProp("visibility", value switch
        {
            SheetVisibility.Hidden => "hidden",
            SheetVisibility.VeryHidden => "very_hidden",
            _ => "visible"
        });
    }
    public string TabColor { get => GetProp("tab_color"); set => SetProp("tab_color", value); }
    public int ZoomPercent { get => int.TryParse(GetProp("zoom"), out var z) ? z : 100; set => SetProp("zoom", value.ToString(CultureInfo.InvariantCulture)); }
    public uint FreezeRow { get => uint.TryParse(GetProp("freeze_row"), out var r) ? r : 0; set => SetProp("freeze_row", value.ToString(CultureInfo.InvariantCulture)); }
    public uint FreezeCol { get => uint.TryParse(GetProp("freeze_col"), out var c) ? c : 0; set => SetProp("freeze_col", value.ToString(CultureInfo.InvariantCulture)); }
    public bool Protected { get => GetProp("protected") == "true"; set => SetProp("protected", value ? "true" : "false"); }
    public bool ShowGridlines { get => GetProp("show_gridlines") == "true"; set => SetProp("show_gridlines", value ? "true" : "false"); }
    public bool ShowHeaders { get => GetProp("show_headers") == "true"; set => SetProp("show_headers", value ? "true" : "false"); }
    public bool RightToLeft { get => GetProp("right_to_left") == "true"; set => SetProp("right_to_left", value ? "true" : "false"); }
    public double DefaultRowHeight { get => double.TryParse(GetProp("default_row_height"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 15.0; set => SetProp("default_row_height", value.ToString(CultureInfo.InvariantCulture)); }
    public double DefaultColWidth { get => double.TryParse(GetProp("default_col_width"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 8.43; set => SetProp("default_col_width", value.ToString(CultureInfo.InvariantCulture)); }
    public string ActiveCell { get => GetProp("active_cell"); set => SetProp("active_cell", value); }
    public string UsedRange => GetProp("used_range");

    public CleanSheetCell this[string a1] => new(this, a1);
    public CleanSheetCell this[int row0, int col0] => new(this, ToA1(row0, col0));
    public CleanSheetCell Cell(string a1) => new(this, a1);
    public CleanSheetRange Range(string rangeA1) => new(this, rangeA1);

    public void FreezePanes(uint rows, uint cols)
    {
        FreezeRow = rows;
        FreezeCol = cols;
    }

    public void SetRowHeight(uint row0, double heightPt) => NativeMethods.cleansheet_wb_set_row_height(Workbook.Handle, Index, row0, heightPt);
    public void SetColumnWidth(uint col0, double widthChars) => NativeMethods.cleansheet_wb_set_col_width(Workbook.Handle, Index, col0, widthChars);
    public void HideRow(uint row0, bool hidden = true) => NativeMethods.cleansheet_wb_set_row_hidden(Workbook.Handle, Index, row0, hidden ? 1 : 0);
    public void HideColumn(uint col0, bool hidden = true) => NativeMethods.cleansheet_wb_set_col_hidden(Workbook.Handle, Index, col0, hidden ? 1 : 0);
    public void AutoFitColumns() => NativeMethods.cleansheet_wb_autofit_columns(Workbook.Handle, Index);
    public void InsertRows(uint atRow0, uint count) => NativeMethods.cleansheet_wb_insert_rows(Workbook.Handle, Index, atRow0, count);
    public void DeleteRows(uint atRow0, uint count) => NativeMethods.cleansheet_wb_delete_rows(Workbook.Handle, Index, atRow0, count);
    public void InsertColumns(uint atCol0, uint count) => NativeMethods.cleansheet_wb_insert_cols(Workbook.Handle, Index, atCol0, count);
    public void DeleteColumns(uint atCol0, uint count) => NativeMethods.cleansheet_wb_delete_cols(Workbook.Handle, Index, atCol0, count);
    public void MergeCells(string rangeA1) => NativeMethods.cleansheet_wb_merge_cells(Workbook.Handle, Index, rangeA1);
    public void UnmergeCells(string rangeA1) => NativeMethods.cleansheet_wb_unmerge_cells(Workbook.Handle, Index, rangeA1);
    public void AddTable(string name, string rangeA1, bool headerRow = true, bool totalsRow = false) =>
        NativeMethods.cleansheet_wb_add_table(Workbook.Handle, Index, name, rangeA1, headerRow ? 1 : 0, totalsRow ? 1 : 0);
    public void SetAutoFilter(string rangeA1) => NativeMethods.cleansheet_wb_set_autofilter(Workbook.Handle, Index, rangeA1);
    public int ApplyAutoFilter(uint relativeCol0, params string[] allowedValues) =>
        NativeMethods.cleansheet_wb_apply_autofilter(Workbook.Handle, Index, relativeCol0, string.Join(",", allowedValues));
    public void SortRange(string rangeA1, uint relativeCol0, bool ascending = true, bool hasHeader = true) =>
        NativeMethods.cleansheet_wb_sort_range(Workbook.Handle, Index, rangeA1, hasHeader ? 1 : 0, relativeCol0, ascending ? 1 : 0);
    public void AddDataValidation(string rangeA1, string kind, string formula1, string formula2 = "", bool allowBlank = true, string errorTitle = "", string errorMessage = "") =>
        NativeMethods.cleansheet_wb_add_data_validation(Workbook.Handle, Index, rangeA1, kind, formula1, formula2, allowBlank ? 1 : 0, errorTitle, errorMessage);
    public void AddConditionalFormat(string rangeA1, string ruleType, string formula, string fillRgb, uint priority = 1, bool stopIfTrue = false) =>
        NativeMethods.cleansheet_wb_add_conditional_format(Workbook.Handle, Index, rangeA1, ruleType, formula, fillRgb, priority, stopIfTrue ? 1 : 0);

    public void AddChart(string kind, string title, string dataRange, string anchorFromA1, string anchorToA1, string categoryRange = "") =>
        NativeMethods.cleansheet_wb_add_chart(Workbook.Handle, Index, kind, title, dataRange, categoryRange, anchorFromA1, anchorToA1);

    public void AddSparkline(string kind, string dataRange, string locationA1, string colorRgb = "#2563EB") =>
        NativeMethods.cleansheet_wb_add_sparkline(Workbook.Handle, Index, kind, dataRange, locationA1, colorRgb);

    public CleanSheetWorksheet Clone(string newName)
    {
        int idx = NativeMethods.cleansheet_wb_clone_sheet(Workbook.Handle, Index, newName);
        if (idx < 0) throw new ArgumentException($"Failed to clone sheet as '{newName}'.");
        return new CleanSheetWorksheet(Workbook, (uint)idx);
    }

    public string RenderSvg() => NativeMethods.TakeStr(NativeMethods.cleansheet_wb_render_svg(Workbook.Handle, Index));

    public byte[] RenderPng(uint width = 640, uint height = 400)
    {
        int rc = NativeMethods.cleansheet_wb_render_png(Workbook.Handle, Index, width, height, out CsBytes buf);
        if (rc != NativeMethods.CS_OK) throw new InvalidOperationException($"PNG render failed (rc={rc}).");
        return NativeMethods.TakeBytes(buf);
    }

    private static string ToA1(int row0, int col0)
    {
        int c = col0 + 1;
        string letters = "";
        while (c > 0)
        {
            int rem = (c - 1) % 26;
            letters = (char)('A' + rem) + letters;
            c = (c - 1) / 26;
        }
        return $"{letters}{row0 + 1}";
    }
}

// ---------------------------------------------------------------------------
// CleanSheetCell & CleanSheetRange
// ---------------------------------------------------------------------------

public sealed class CleanSheetCell
{
    private readonly CleanSheetWorksheet _ws;
    public string Address { get; }

    internal CleanSheetCell(CleanSheetWorksheet ws, string a1)
    {
        _ws = ws;
        Address = a1;
    }

    public string Text => NativeMethods.TakeStr(NativeMethods.cleansheet_wb_get_cell(_ws.Workbook.Handle, _ws.Index, Address));

    public string RawJson => NativeMethods.TakeStr(NativeMethods.cleansheet_wb_get_cell_json(_ws.Workbook.Handle, _ws.Index, Address));

    public object? Value
    {
        get
        {
            using var doc = JsonDocument.Parse(RawJson);
            var root = doc.RootElement;
            string kind = root.GetProperty("type").GetString() ?? "blank";
            return kind switch
            {
                "blank" => null,
                "bool" => root.GetProperty("bool").GetBoolean(),
                "number" or "date" => root.GetProperty("number").GetDouble(),
                "formula" => root.GetProperty("number").ValueKind == JsonValueKind.Number
                    ? root.GetProperty("number").GetDouble()
                    : (object?)root.GetProperty("text").GetString(),
                _ => root.GetProperty("text").GetString()
            };
        }
        set
        {
            int rc = value switch
            {
                null => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "blank", ""),
                bool b => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "bool", b ? "true" : "false"),
                int i => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "number", i.ToString(CultureInfo.InvariantCulture)),
                long l => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "number", l.ToString(CultureInfo.InvariantCulture)),
                double d => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "number", d.ToString(CultureInfo.InvariantCulture)),
                decimal m => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "number", m.ToString(CultureInfo.InvariantCulture)),
                DateTime dt => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "date", (dt - new DateTime(1899, 12, 30)).TotalDays.ToString(CultureInfo.InvariantCulture)),
                string s => NativeMethods.cleansheet_wb_set_cell(_ws.Workbook.Handle, _ws.Index, Address, s),
                _ => NativeMethods.cleansheet_wb_set_cell(_ws.Workbook.Handle, _ws.Index, Address, value.ToString() ?? "")
            };
            if (rc != NativeMethods.CS_OK && rc != NativeMethods.CS_ERR_CANCELLED && rc != NativeMethods.CS_ERR_VALIDATION)
                throw new InvalidOperationException($"Failed to set cell {Address} (rc={rc}).");
        }
    }

    public string Formula
    {
        get
        {
            using var doc = JsonDocument.Parse(RawJson);
            return doc.RootElement.GetProperty("formula").GetString() ?? "";
        }
        set => NativeMethods.cleansheet_wb_set_cell_typed(_ws.Workbook.Handle, _ws.Index, Address, "formula", value);
    }

    public string Comment
    {
        get
        {
            using var doc = JsonDocument.Parse(RawJson);
            return doc.RootElement.GetProperty("comment").GetString() ?? "";
        }
        set => NativeMethods.cleansheet_wb_set_cell_comment(_ws.Workbook.Handle, _ws.Index, Address, value ?? "");
    }

    public string Hyperlink
    {
        get
        {
            using var doc = JsonDocument.Parse(RawJson);
            return doc.RootElement.GetProperty("hyperlink").GetString() ?? "";
        }
        set => NativeMethods.cleansheet_wb_set_cell_hyperlink(_ws.Workbook.Handle, _ws.Index, Address, value ?? "", "");
    }

    public void SetHyperlink(string target, string tooltip = "") =>
        NativeMethods.cleansheet_wb_set_cell_hyperlink(_ws.Workbook.Handle, _ws.Index, Address, target, tooltip);

    public CleanSheetCell ApplyStyle(CellStyle style)
    {
        NativeMethods.cleansheet_wb_set_cell_style_json(_ws.Workbook.Handle, _ws.Index, Address, style.ToJson());
        return this;
    }

    public List<CellRef> TracePrecedents() => ParseRefs(NativeMethods.TakeStr(NativeMethods.cleansheet_wb_trace_precedents_json(_ws.Workbook.Handle, _ws.Index, Address)));
    public List<CellRef> TraceDependents() => ParseRefs(NativeMethods.TakeStr(NativeMethods.cleansheet_wb_trace_dependents_json(_ws.Workbook.Handle, _ws.Index, Address)));

    public void Clear() => NativeMethods.cleansheet_wb_clear_range(_ws.Workbook.Handle, _ws.Index, Address);
    public void CopyTo(CleanSheetWorksheet destSheet, string destA1) =>
        NativeMethods.cleansheet_wb_copy_range(_ws.Workbook.Handle, _ws.Index, Address, destSheet.Index, destA1);

    private static List<CellRef> ParseRefs(string json)
    {
        var list = new List<CellRef>();
        if (string.IsNullOrWhiteSpace(json)) return list;
        using var doc = JsonDocument.Parse(json);
        foreach (var el in doc.RootElement.EnumerateArray())
        {
            list.Add(new CellRef
            {
                SheetIndex = el.GetProperty("sheet_index").GetInt32(),
                Address = el.GetProperty("a1").GetString() ?? ""
            });
        }
        return list;
    }
}

public sealed class CleanSheetRange
{
    private readonly CleanSheetWorksheet _ws;
    public string Address { get; }

    internal CleanSheetRange(CleanSheetWorksheet ws, string rangeA1)
    {
        _ws = ws;
        Address = rangeA1;
    }

    public CleanSheetRange ApplyStyle(CellStyle style)
    {
        NativeMethods.cleansheet_wb_set_cell_style_json(_ws.Workbook.Handle, _ws.Index, Address, style.ToJson());
        return this;
    }

    public CleanSheetRange Merge() { _ws.MergeCells(Address); return this; }
    public CleanSheetRange Unmerge() { _ws.UnmergeCells(Address); return this; }
    public CleanSheetRange Clear() { NativeMethods.cleansheet_wb_clear_range(_ws.Workbook.Handle, _ws.Index, Address); return this; }
    public void CopyTo(CleanSheetWorksheet destSheet, string destA1) =>
        NativeMethods.cleansheet_wb_copy_range(_ws.Workbook.Handle, _ws.Index, Address, destSheet.Index, destA1);
    public CleanSheetRange Sort(uint relativeCol0, bool ascending = true, bool hasHeader = true) { _ws.SortRange(Address, relativeCol0, ascending, hasHeader); return this; }
    public CleanSheetRange SetAutoFilter() { _ws.SetAutoFilter(Address); return this; }
    public CleanSheetRange AddTable(string name, bool headerRow = true, bool totalsRow = false) { _ws.AddTable(name, Address, headerRow, totalsRow); return this; }
    public CleanSheetRange AddDataValidation(string kind, string formula1, string formula2 = "", bool allowBlank = true, string errorTitle = "", string errorMessage = "")
    {
        _ws.AddDataValidation(Address, kind, formula1, formula2, allowBlank, errorTitle, errorMessage);
        return this;
    }
    public CleanSheetRange AddConditionalFormat(string ruleType, string formula, string fillRgb, uint priority = 1, bool stopIfTrue = false)
    {
        _ws.AddConditionalFormat(Address, ruleType, formula, fillRgb, priority, stopIfTrue);
        return this;
    }
}
