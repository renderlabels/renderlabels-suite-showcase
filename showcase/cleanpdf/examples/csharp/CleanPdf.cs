using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace CleanPdf;

[StructLayout(LayoutKind.Sequential)]
internal struct CleanPdfBuffer
{
    public IntPtr Data;
    public UIntPtr Len;
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate int CleanPdfNativeEventCallback(uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeMethods
{
    private const string Lib = "cleanpdf_ffi";

    public const uint CPDF_EVT_PAGE_ADDING = 1;
    public const uint CPDF_EVT_PAGE_ADDED = 2;
    public const uint CPDF_EVT_PROPERTY_CHANGED = 3;
    public const uint CPDF_EVT_FIELD_ADDED = 4;
    public const uint CPDF_EVT_ATTACHMENT_ADDED = 5;
    public const uint CPDF_EVT_BEFORE_BUILD = 6;
    public const uint CPDF_EVT_AFTER_BUILD = 7;

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanpdf_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanpdf_last_error();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanpdf_free_buffer(CleanPdfBuffer buf);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanpdf_builder_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanpdf_builder_free(IntPtr builder);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_set_event_callback(IntPtr builder, CleanPdfNativeEventCallback? cb, IntPtr userData);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_set_property(IntPtr builder, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanPdfBuffer cleanpdf_builder_get_property(IntPtr builder, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_page_count(IntPtr builder);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_add_page(IntPtr builder, double widthPt, double heightPt);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_fill_rect(IntPtr builder, int pageIndex, double x, double y, double w, double h, double r, double g, double b);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_stroke_line(IntPtr builder, int pageIndex, double x1, double y1, double x2, double y2, double lineWidth, double r, double g, double b);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_draw_text(IntPtr builder, int pageIndex, [MarshalAs(UnmanagedType.LPUTF8Str)] string fontName, double fontSize, double x, double y, double r, double g, double b, [MarshalAs(UnmanagedType.LPUTF8Str)] string text);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_add_outline(IntPtr builder, int pageIndex, [MarshalAs(UnmanagedType.LPUTF8Str)] string title);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_add_text_field(IntPtr builder, int pageIndex, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, double x0, double y0, double x1, double y1, [MarshalAs(UnmanagedType.LPUTF8Str)] string value, double fontSize);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_add_checkbox(IntPtr builder, int pageIndex, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, double x0, double y0, double x1, double y1, int isChecked);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_set_encrypt_r6(IntPtr builder, [MarshalAs(UnmanagedType.LPUTF8Str)] string userPw, [MarshalAs(UnmanagedType.LPUTF8Str)] string ownerPw);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanPdfBuffer cleanpdf_builder_build(IntPtr builder, int compressedXref);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanpdf_open(byte[] data, UIntPtr len, [MarshalAs(UnmanagedType.LPUTF8Str)] string? password);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanpdf_doc_free(IntPtr doc);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_page_count(IntPtr doc);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanPdfBuffer cleanpdf_validate_json(IntPtr doc);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanPdfBuffer cleanpdf_extract_text_json(IntPtr doc);

    public static byte[] TakeBytes(CleanPdfBuffer buf)
    {
        if (buf.Data == IntPtr.Zero || buf.Len == UIntPtr.Zero) return Array.Empty<byte>();
        try
        {
            int len = checked((int)buf.Len.ToUInt64());
            var arr = new byte[len];
            Marshal.Copy(buf.Data, arr, 0, len);
            return arr;
        }
        finally { cleanpdf_free_buffer(buf); }
    }

    public static string TakeUtf8(CleanPdfBuffer buf) => Encoding.UTF8.GetString(TakeBytes(buf));
}

public sealed class PdfPageAddingEventArgs : CancelEventArgs
{
    public double WidthPt { get; init; }
    public double HeightPt { get; init; }
}

public sealed class PdfPropertyChangedEventArgs : EventArgs
{
    public string Key { get; init; } = "";
    public string NewValue { get; init; } = "";
}

public sealed class PdfBuildEventArgs : CancelEventArgs
{
    public int PageCount { get; init; }
    public long ByteCount { get; init; }
}

public sealed class CustomPropertyCollection
{
    private readonly CleanPdfDocumentBuilder _b;
    internal CustomPropertyCollection(CleanPdfDocumentBuilder b) => _b = b;
    public string this[string key] { get => _b.GetProp($"custom:{key}"); set => _b.SetProp($"custom:{key}", value); }
}

public sealed class CleanPdfDocumentBuilder : IDisposable, INotifyPropertyChanged
{
    private IntPtr _handle;
    private readonly CleanPdfNativeEventCallback _nativeCb;
    private bool _disposed;

    public static string EngineVersion => Marshal.PtrToStringUTF8(NativeMethods.cleanpdf_version()) ?? "";

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<PdfPageAddingEventArgs>? PageAdding;
    public event EventHandler<int>? PageAdded;
    public event EventHandler<PdfPropertyChangedEventArgs>? PdfPropertyChanged;
    public event EventHandler<PdfBuildEventArgs>? BeforeBuild;
    public event EventHandler<PdfBuildEventArgs>? AfterBuild;

    public CustomPropertyCollection CustomProperties { get; }

    public CleanPdfDocumentBuilder()
    {
        _handle = NativeMethods.cleanpdf_builder_new();
        if (_handle == IntPtr.Zero) throw new InvalidOperationException("Failed to create CleanPDF builder.");
        _nativeCb = OnNativeEvent;
        NativeMethods.cleanpdf_builder_set_event_callback(_handle, _nativeCb, IntPtr.Zero);
        CustomProperties = new CustomPropertyCollection(this);
    }

    private IntPtr Handle => _disposed ? throw new ObjectDisposedException(nameof(CleanPdfDocumentBuilder)) : _handle;
    internal string GetProp(string k) => NativeMethods.TakeUtf8(NativeMethods.cleanpdf_builder_get_property(Handle, k));
    internal void SetProp(string k, string v, string? clrProp = null)
    {
        if (NativeMethods.cleanpdf_builder_set_property(Handle, k, v) != 0)
            throw new ArgumentException($"Failed to set CleanPDF property '{k}'.");
        if (clrProp is not null) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clrProp));
    }

    public string Title { get => GetProp("title"); set => SetProp("title", value, nameof(Title)); }
    public string Author { get => GetProp("author"); set => SetProp("author", value, nameof(Author)); }
    public string Subject { get => GetProp("subject"); set => SetProp("subject", value, nameof(Subject)); }
    public string Keywords { get => GetProp("keywords"); set => SetProp("keywords", value, nameof(Keywords)); }
    public string Producer { get => GetProp("producer"); set => SetProp("producer", value, nameof(Producer)); }
    public bool PdfA3b { get => GetProp("pdfa3b") == "true"; set => SetProp("pdfa3b", value ? "true" : "false", nameof(PdfA3b)); }
    public bool PdfUa1 { get => GetProp("pdfua1") == "true"; set => SetProp("pdfua1", value ? "true" : "false", nameof(PdfUa1)); }
    public int PageCount => NativeMethods.cleanpdf_builder_page_count(Handle);

    public int AddPage(double widthPt = 0, double heightPt = 0) => NativeMethods.cleanpdf_builder_add_page(Handle, widthPt, heightPt);
    public void FillRect(int pageIndex, double x, double y, double w, double h, double r, double g, double b) => NativeMethods.cleanpdf_builder_fill_rect(Handle, pageIndex, x, y, w, h, r, g, b);
    public void StrokeLine(int pageIndex, double x1, double y1, double x2, double y2, double lineWidth, double r, double g, double b) => NativeMethods.cleanpdf_builder_stroke_line(Handle, pageIndex, x1, y1, x2, y2, lineWidth, r, g, b);
    public void DrawText(int pageIndex, string fontName, double fontSize, double x, double y, double r, double g, double b, string text) => NativeMethods.cleanpdf_builder_draw_text(Handle, pageIndex, fontName, fontSize, x, y, r, g, b, text);
    public void AddOutline(int pageIndex, string title) => NativeMethods.cleanpdf_builder_add_outline(Handle, pageIndex, title);
    public void AddTextField(int pageIndex, string name, double x0, double y0, double x1, double y1, string value = "", double fontSize = 11) => NativeMethods.cleanpdf_builder_add_text_field(Handle, pageIndex, name, x0, y0, x1, y1, value, fontSize);
    public void AddCheckbox(int pageIndex, string name, double x0, double y0, double x1, double y1, bool isChecked = false) => NativeMethods.cleanpdf_builder_add_checkbox(Handle, pageIndex, name, x0, y0, x1, y1, isChecked ? 1 : 0);
    public void SetEncryptAes256(string userPassword, string ownerPassword) => NativeMethods.cleanpdf_builder_set_encrypt_r6(Handle, userPassword, ownerPassword);

    public byte[] Build(bool compressedXref = true) => NativeMethods.TakeBytes(NativeMethods.cleanpdf_builder_build(Handle, compressedXref ? 1 : 0));

    private int OnNativeEvent(uint eventType, IntPtr payloadPtr, IntPtr userData)
    {
        string json = payloadPtr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(payloadPtr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            static string S(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : "";
            static int I(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.TryGetInt32(out var n) ? n : 0;
            static double D(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.TryGetDouble(out var n) ? n : 0.0;

            switch (eventType)
            {
                case NativeMethods.CPDF_EVT_PAGE_ADDING:
                {
                    var a = new PdfPageAddingEventArgs { WidthPt = D(r, "width_pt"), HeightPt = D(r, "height_pt") };
                    PageAdding?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CPDF_EVT_PAGE_ADDED:
                    PageAdded?.Invoke(this, I(r, "page_index"));
                    return 0;
                case NativeMethods.CPDF_EVT_PROPERTY_CHANGED:
                    PdfPropertyChanged?.Invoke(this, new PdfPropertyChangedEventArgs { Key = S(r, "key"), NewValue = S(r, "new_value") });
                    return 0;
                case NativeMethods.CPDF_EVT_BEFORE_BUILD:
                {
                    var a = new PdfBuildEventArgs { PageCount = I(r, "pages") };
                    BeforeBuild?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CPDF_EVT_AFTER_BUILD:
                    AfterBuild?.Invoke(this, new PdfBuildEventArgs { PageCount = I(r, "pages"), ByteCount = r.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0 });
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
        if (_handle != IntPtr.Zero)
        {
            NativeMethods.cleanpdf_builder_set_event_callback(_handle, null, IntPtr.Zero);
            NativeMethods.cleanpdf_builder_free(_handle);
            _handle = IntPtr.Zero;
        }
        GC.SuppressFinalize(this);
    }

    ~CleanPdfDocumentBuilder() => Dispose();
}

public sealed class CleanPdfDocument : IDisposable
{
    private IntPtr _doc;
    private bool _disposed;

    private CleanPdfDocument(IntPtr doc) => _doc = doc;

    public static CleanPdfDocument Open(byte[] bytes, string? password = null)
    {
        IntPtr d = NativeMethods.cleanpdf_open(bytes, (UIntPtr)bytes.Length, password);
        if (d == IntPtr.Zero) throw new InvalidDataException("Failed to open PDF document.");
        return new CleanPdfDocument(d);
    }

    public int PageCount => NativeMethods.cleanpdf_page_count(_doc);
    public string ValidateJson() => NativeMethods.TakeUtf8(NativeMethods.cleanpdf_validate_json(_doc));
    public string ExtractTextJson() => NativeMethods.TakeUtf8(NativeMethods.cleanpdf_extract_text_json(_doc));

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_doc != IntPtr.Zero) { NativeMethods.cleanpdf_doc_free(_doc); _doc = IntPtr.Zero; }
        GC.SuppressFinalize(this);
    }
}
