using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace CleanOffice;

[StructLayout(LayoutKind.Sequential)]
internal struct CoBytes
{
    public IntPtr Ptr;
    public UIntPtr Len;
    public UIntPtr Cap;
    public int Status;
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate int CoNativeEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeMethods
{
    private const string Lib = "cleanoffice_ffi";

    public const int CO_OK = 0;
    public const int CO_ERR_CANCELLED = -5;

    public const uint CO_EVT_BLOCK_ADDING = 1;
    public const uint CO_EVT_BLOCK_ADDED = 2;
    public const uint CO_EVT_PARAGRAPH_CHANGING = 3;
    public const uint CO_EVT_PARAGRAPH_CHANGED = 4;
    public const uint CO_EVT_BLOCK_DELETED = 5;
    public const uint CO_EVT_PROPERTY_CHANGED = 6;
    public const uint CO_EVT_MERGE_FIELD_RESOLVING = 7;
    public const uint CO_EVT_BEFORE_SAVE = 8;
    public const uint CO_EVT_AFTER_SAVE = 9;
    public const uint CO_EVT_BEFORE_RENDER = 10;
    public const uint CO_EVT_AFTER_RENDER = 11;
    public const uint CO_EVT_REVISIONS_PROCESSED = 12;

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanoffice_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanoffice_free_string(IntPtr ptr);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanoffice_free_bytes(CoBytes buf);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanoffice_validate(byte[] data, UIntPtr len);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanoffice_inspect(byte[] data, UIntPtr len);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleanoffice_doc_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleanoffice_doc_open(byte[] data, UIntPtr len);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_close(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_set_event_callback(ulong handle, CoNativeEventCallback? cb, IntPtr userData);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_clear_event_callback(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanoffice_doc_get_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_set_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_block_count(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_heading(ulong handle, byte level, [MarshalAs(UnmanagedType.LPUTF8Str)] string text);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_paragraph(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string text);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_styled_paragraph(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string text, [MarshalAs(UnmanagedType.LPUTF8Str)] string styleJson);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanoffice_doc_get_paragraph_text(ulong handle, uint blockIdx);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_set_paragraph_text(ulong handle, uint blockIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string newText);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_table_tsv(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string tsvRows, int hasHeader);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_page_break(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_horizontal_rule(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_toc(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string title, byte maxLevel);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_comment(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string author, [MarshalAs(UnmanagedType.LPUTF8Str)] string text, uint paraIdx);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_add_footnote(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string text);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_delete_block(ulong handle, uint blockIdx);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_replace_text(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string find, [MarshalAs(UnmanagedType.LPUTF8Str)] string replace);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_mail_merge(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string valuesJson);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_accept_all_revisions(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanoffice_doc_reject_all_revisions(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanoffice_doc_plain_text(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CoBytes cleanoffice_doc_save(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string formatName);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CoBytes cleanoffice_doc_render_pdf(ulong handle, int profileCode);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanoffice_doc_render_svg(ulong handle, UIntPtr pageIndex);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CoBytes cleanoffice_doc_render_png(ulong handle, UIntPtr pageIndex, uint dpi);

    public static string TakeStr(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return "";
        try { return Marshal.PtrToStringUTF8(ptr) ?? ""; }
        finally { cleanoffice_free_string(ptr); }
    }

    public static byte[] TakeBytes(CoBytes buf)
    {
        if (buf.Ptr == IntPtr.Zero || buf.Len == UIntPtr.Zero) return Array.Empty<byte>();
        try
        {
            int len = checked((int)buf.Len.ToUInt64());
            var arr = new byte[len];
            Marshal.Copy(buf.Ptr, arr, 0, len);
            return arr;
        }
        finally { cleanoffice_free_bytes(buf); }
    }
}

public enum PdfExportProfile { Pdf20 = 0, PdfA3b = 1, PdfUa1Tagged = 2 }

public sealed class BlockAddingEventArgs : CancelEventArgs
{
    public string Kind { get; init; } = "";
    public string Text { get; init; } = "";
}

public sealed class BlockAddedEventArgs : EventArgs
{
    public int Index { get; init; }
    public string Kind { get; init; } = "";
    public string Text { get; init; } = "";
}

public sealed class ParagraphChangingEventArgs : CancelEventArgs
{
    public int Index { get; init; }
    public string OldText { get; init; } = "";
    public string NewText { get; init; } = "";
}

public sealed class ParagraphChangedEventArgs : EventArgs
{
    public int Index { get; init; }
    public string OldText { get; init; } = "";
    public string NewText { get; init; } = "";
}

public sealed class MergeFieldResolvingEventArgs : CancelEventArgs
{
    public string FieldName { get; init; } = "";
    public string Value { get; init; } = "";
}

public sealed class DocumentPropertyChangedEventArgs : EventArgs
{
    public string Key { get; init; } = "";
    public string OldValue { get; init; } = "";
    public string NewValue { get; init; } = "";
}

public sealed class DocumentSaveEventArgs : CancelEventArgs
{
    public string Format { get; init; } = "";
    public long ByteCount { get; init; }
}

public sealed class ParagraphStyleOptions
{
    public string? FontFamily { get; set; }
    public double? FontSize { get; set; }
    public bool? Bold { get; set; }
    public bool? Italic { get; set; }
    public bool? Underline { get; set; }
    public bool? Strikethrough { get; set; }
    public string? Color { get; set; }
    public string? Alignment { get; set; }
    public double? SpaceBefore { get; set; }
    public double? SpaceAfter { get; set; }
    public string? Hyperlink { get; set; }

    internal string ToJson()
    {
        var d = new Dictionary<string, object?>();
        if (FontFamily is not null) d["font_family"] = FontFamily;
        if (FontSize is not null) d["font_size"] = FontSize;
        if (Bold is not null) d["bold"] = Bold;
        if (Italic is not null) d["italic"] = Italic;
        if (Underline is not null) d["underline"] = Underline;
        if (Strikethrough is not null) d["strikethrough"] = Strikethrough;
        if (Color is not null) d["color"] = Color;
        if (Alignment is not null) d["alignment"] = Alignment;
        if (SpaceBefore is not null) d["space_before"] = SpaceBefore;
        if (SpaceAfter is not null) d["space_after"] = SpaceAfter;
        if (Hyperlink is not null) d["hyperlink"] = Hyperlink;
        return JsonSerializer.Serialize(d);
    }
}

public sealed class DocumentSection
{
    private readonly CleanOfficeDocument _doc;
    internal DocumentSection(CleanOfficeDocument doc) => _doc = doc;

    public double PageWidthPt { get => double.TryParse(_doc.GetProp("page_width"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 595.28; set => _doc.SetProp("page_width", value.ToString(CultureInfo.InvariantCulture)); }
    public double PageHeightPt { get => double.TryParse(_doc.GetProp("page_height"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 841.89; set => _doc.SetProp("page_height", value.ToString(CultureInfo.InvariantCulture)); }
    public double MarginTopPt { get => double.TryParse(_doc.GetProp("margin_top"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 70.87; set => _doc.SetProp("margin_top", value.ToString(CultureInfo.InvariantCulture)); }
    public double MarginBottomPt { get => double.TryParse(_doc.GetProp("margin_bottom"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 70.87; set => _doc.SetProp("margin_bottom", value.ToString(CultureInfo.InvariantCulture)); }
    public double MarginLeftPt { get => double.TryParse(_doc.GetProp("margin_left"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 70.87; set => _doc.SetProp("margin_left", value.ToString(CultureInfo.InvariantCulture)); }
    public double MarginRightPt { get => double.TryParse(_doc.GetProp("margin_right"), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 70.87; set => _doc.SetProp("margin_right", value.ToString(CultureInfo.InvariantCulture)); }
    public int Columns { get => int.TryParse(_doc.GetProp("columns"), out var v) ? v : 1; set => _doc.SetProp("columns", value.ToString(CultureInfo.InvariantCulture)); }
    public bool Landscape { get => _doc.GetProp("landscape") == "true"; set => _doc.SetProp("landscape", value ? "true" : "false"); }
    public bool DifferentFirstPage { get => _doc.GetProp("different_first_page") == "true"; set => _doc.SetProp("different_first_page", value ? "true" : "false"); }
    public string HeaderText { get => _doc.GetProp("header"); set => _doc.SetProp("header", value); }
    public string FooterText { get => _doc.GetProp("footer"); set => _doc.SetProp("footer", value); }
}

public sealed class CustomPropertyCollection
{
    private readonly CleanOfficeDocument _doc;
    internal CustomPropertyCollection(CleanOfficeDocument doc) => _doc = doc;
    public string this[string key] { get => _doc.GetProp($"custom:{key}"); set => _doc.SetProp($"custom:{key}", value); }
}

public sealed class CleanOfficeDocument : IDisposable, INotifyPropertyChanged
{
    private ulong _handle;
    private readonly CoNativeEventCallback _nativeCb;
    private bool _disposed;

    public static string EngineVersion => NativeMethods.TakeStr(NativeMethods.cleanoffice_version());

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<BlockAddingEventArgs>? BlockAdding;
    public event EventHandler<BlockAddedEventArgs>? BlockAdded;
    public event EventHandler<ParagraphChangingEventArgs>? ParagraphChanging;
    public event EventHandler<ParagraphChangedEventArgs>? ParagraphChanged;
    public event EventHandler<int>? BlockDeleted;
    public event EventHandler<DocumentPropertyChangedEventArgs>? DocumentPropertyChanged;
    public event EventHandler<MergeFieldResolvingEventArgs>? MergeFieldResolving;
    public event EventHandler<DocumentSaveEventArgs>? BeforeSave;
    public event EventHandler<DocumentSaveEventArgs>? AfterSave;
    public event EventHandler<CancelEventArgs>? BeforeRender;
    public event EventHandler<long>? AfterRender;

    public DocumentSection Section { get; }
    public CustomPropertyCollection CustomProperties { get; }

    public CleanOfficeDocument()
    {
        _handle = NativeMethods.cleanoffice_doc_new();
        if (_handle == 0) throw new InvalidOperationException("Failed to create CleanOffice document.");
        _nativeCb = OnNativeEvent;
        NativeMethods.cleanoffice_doc_set_event_callback(_handle, _nativeCb, IntPtr.Zero);
        Section = new DocumentSection(this);
        CustomProperties = new CustomPropertyCollection(this);
    }

    private CleanOfficeDocument(ulong handle)
    {
        _handle = handle;
        _nativeCb = OnNativeEvent;
        NativeMethods.cleanoffice_doc_set_event_callback(_handle, _nativeCb, IntPtr.Zero);
        Section = new DocumentSection(this);
        CustomProperties = new CustomPropertyCollection(this);
    }

    public static CleanOfficeDocument Open(byte[] data)
    {
        ulong h = NativeMethods.cleanoffice_doc_open(data, (UIntPtr)data.Length);
        if (h == 0) throw new InvalidDataException("Failed to open CleanOffice document bytes.");
        return new CleanOfficeDocument(h);
    }

    public static CleanOfficeDocument OpenFile(string path) => Open(File.ReadAllBytes(path));
    public static string ValidateBytes(byte[] data) => NativeMethods.TakeStr(NativeMethods.cleanoffice_validate(data, (UIntPtr)data.Length));

    internal ulong Handle => _disposed ? throw new ObjectDisposedException(nameof(CleanOfficeDocument)) : _handle;
    internal string GetProp(string k) => NativeMethods.TakeStr(NativeMethods.cleanoffice_doc_get_property(Handle, k));
    internal void SetProp(string k, string v, string? clrProp = null)
    {
        int rc = NativeMethods.cleanoffice_doc_set_property(Handle, k, v);
        if (rc != NativeMethods.CO_OK) throw new ArgumentException($"Failed to set property '{k}'.");
        if (clrProp is not null) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clrProp));
    }

    public string Title { get => GetProp("title"); set => SetProp("title", value, nameof(Title)); }
    public string Author { get => GetProp("author"); set => SetProp("author", value, nameof(Author)); }
    public string Subject { get => GetProp("subject"); set => SetProp("subject", value, nameof(Subject)); }
    public string Description { get => GetProp("description"); set => SetProp("description", value, nameof(Description)); }
    public string Language { get => GetProp("language"); set => SetProp("language", value, nameof(Language)); }
    public string Keywords { get => GetProp("keywords"); set => SetProp("keywords", value, nameof(Keywords)); }
    public bool Protected { get => GetProp("protected") == "true"; set => SetProp("protected", value ? "true" : "false", nameof(Protected)); }
    public int BlockCount => NativeMethods.cleanoffice_doc_block_count(Handle);
    public string PlainText => NativeMethods.TakeStr(NativeMethods.cleanoffice_doc_plain_text(Handle));

    public int AddHeading(byte level, string text) => NativeMethods.cleanoffice_doc_add_heading(Handle, level, text);
    public int AddParagraph(string text) => NativeMethods.cleanoffice_doc_add_paragraph(Handle, text);
    public int AddParagraph(string text, ParagraphStyleOptions style) => NativeMethods.cleanoffice_doc_add_styled_paragraph(Handle, text, style.ToJson());
    public string GetParagraphText(int index) => NativeMethods.TakeStr(NativeMethods.cleanoffice_doc_get_paragraph_text(Handle, (uint)index));
    public bool SetParagraphText(int index, string newText) => NativeMethods.cleanoffice_doc_set_paragraph_text(Handle, (uint)index, newText) == NativeMethods.CO_OK;
    public int AddTable(string[][] rows, bool hasHeader = true)
    {
        var lines = new string[rows.Length];
        for (int i = 0; i < rows.Length; i++) lines[i] = string.Join("\t", rows[i]);
        return NativeMethods.cleanoffice_doc_add_table_tsv(Handle, string.Join("\n", lines), hasHeader ? 1 : 0);
    }
    public int AddPageBreak() => NativeMethods.cleanoffice_doc_add_page_break(Handle);
    public int AddHorizontalRule() => NativeMethods.cleanoffice_doc_add_horizontal_rule(Handle);
    public int AddTableOfContents(string title = "Table of Contents", byte maxLevel = 3) => NativeMethods.cleanoffice_doc_add_toc(Handle, title, maxLevel);
    public int AddComment(string author, string text, int paragraphIndex) => NativeMethods.cleanoffice_doc_add_comment(Handle, author, text, (uint)paragraphIndex);
    public int AddFootnote(string text) => NativeMethods.cleanoffice_doc_add_footnote(Handle, text);
    public void DeleteBlock(int index) => NativeMethods.cleanoffice_doc_delete_block(Handle, (uint)index);
    public int ReplaceText(string find, string replace) => NativeMethods.cleanoffice_doc_replace_text(Handle, find, replace);
    public int MailMerge(IDictionary<string, string> values) => NativeMethods.cleanoffice_doc_mail_merge(Handle, JsonSerializer.Serialize(values));
    public int AcceptAllRevisions() => NativeMethods.cleanoffice_doc_accept_all_revisions(Handle);
    public int RejectAllRevisions() => NativeMethods.cleanoffice_doc_reject_all_revisions(Handle);

    public byte[] Save(string format = "docx")
    {
        var buf = NativeMethods.cleanoffice_doc_save(Handle, format);
        if (buf.Status == NativeMethods.CO_ERR_CANCELLED) return Array.Empty<byte>();
        if (buf.Status != 0) throw new InvalidOperationException($"Save failed (status={buf.Status}).");
        return NativeMethods.TakeBytes(buf);
    }

    public byte[] ToPdf(PdfExportProfile profile = PdfExportProfile.PdfUa1Tagged)
    {
        var buf = NativeMethods.cleanoffice_doc_render_pdf(Handle, (int)profile);
        if (buf.Status == NativeMethods.CO_ERR_CANCELLED) return Array.Empty<byte>();
        if (buf.Status != 0) throw new InvalidOperationException($"PDF render failed (status={buf.Status}).");
        return NativeMethods.TakeBytes(buf);
    }

    public string RenderSvg(int pageIndex = 0) => NativeMethods.TakeStr(NativeMethods.cleanoffice_doc_render_svg(Handle, (UIntPtr)pageIndex));

    public byte[] RenderPng(int pageIndex = 0, uint dpi = 150)
    {
        var buf = NativeMethods.cleanoffice_doc_render_png(Handle, (UIntPtr)pageIndex, dpi);
        if (buf.Status != 0) throw new InvalidOperationException($"PNG render failed (status={buf.Status}).");
        return NativeMethods.TakeBytes(buf);
    }

    private int OnNativeEvent(ulong handle, uint eventType, IntPtr payloadPtr, IntPtr userData)
    {
        string json = payloadPtr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(payloadPtr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            static string S(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : "";
            static int I(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.TryGetInt32(out var n) ? n : 0;

            switch (eventType)
            {
                case NativeMethods.CO_EVT_BLOCK_ADDING:
                {
                    var a = new BlockAddingEventArgs { Kind = S(root, "kind"), Text = S(root, "text") };
                    BlockAdding?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CO_EVT_BLOCK_ADDED:
                    BlockAdded?.Invoke(this, new BlockAddedEventArgs { Index = I(root, "index"), Kind = S(root, "kind"), Text = S(root, "text") });
                    return 0;
                case NativeMethods.CO_EVT_PARAGRAPH_CHANGING:
                {
                    var a = new ParagraphChangingEventArgs { Index = I(root, "index"), OldText = S(root, "old_text"), NewText = S(root, "new_text") };
                    ParagraphChanging?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CO_EVT_PARAGRAPH_CHANGED:
                    ParagraphChanged?.Invoke(this, new ParagraphChangedEventArgs { Index = I(root, "index"), OldText = S(root, "old_text"), NewText = S(root, "new_text") });
                    return 0;
                case NativeMethods.CO_EVT_BLOCK_DELETED:
                    BlockDeleted?.Invoke(this, I(root, "index"));
                    return 0;
                case NativeMethods.CO_EVT_PROPERTY_CHANGED:
                    DocumentPropertyChanged?.Invoke(this, new DocumentPropertyChangedEventArgs { Key = S(root, "key"), OldValue = S(root, "old_value"), NewValue = S(root, "new_value") });
                    return 0;
                case NativeMethods.CO_EVT_MERGE_FIELD_RESOLVING:
                {
                    var a = new MergeFieldResolvingEventArgs { FieldName = S(root, "field"), Value = S(root, "value") };
                    MergeFieldResolving?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CO_EVT_BEFORE_SAVE:
                {
                    var a = new DocumentSaveEventArgs { Format = S(root, "format") };
                    BeforeSave?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CO_EVT_AFTER_SAVE:
                    AfterSave?.Invoke(this, new DocumentSaveEventArgs { Format = S(root, "format"), ByteCount = root.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0 });
                    return 0;
                case NativeMethods.CO_EVT_BEFORE_RENDER:
                {
                    var a = new CancelEventArgs();
                    BeforeRender?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CO_EVT_AFTER_RENDER:
                    AfterRender?.Invoke(this, root.TryGetProperty("bytes", out var rb) && rb.TryGetInt64(out var rn) ? rn : 0);
                    return 0;
            }
        }
        catch { }
        return 0;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_handle != 0)
        {
            NativeMethods.cleanoffice_doc_clear_event_callback(_handle);
            NativeMethods.cleanoffice_doc_close(_handle);
            _handle = 0;
        }
        GC.SuppressFinalize(this);
    }

    ~CleanOfficeDocument() => Dispose();
}
