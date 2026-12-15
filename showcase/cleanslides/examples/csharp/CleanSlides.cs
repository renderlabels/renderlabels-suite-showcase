using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace CleanSlides;

[StructLayout(LayoutKind.Sequential)]
internal struct CsBytes
{
    public IntPtr Ptr;
    public UIntPtr Len;
    public IntPtr Err;
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate int CslNativeEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeMethods
{
    private const string Lib = "cleanslides_ffi";

    public const int CSL_OK = 0;
    public const int CSL_ERR_CANCELLED = -5;

    public const uint CSL_EVT_SLIDE_ADDING = 1;
    public const uint CSL_EVT_SLIDE_ADDED = 2;
    public const uint CSL_EVT_SLIDE_DELETED = 3;
    public const uint CSL_EVT_SLIDE_MOVED = 4;
    public const uint CSL_EVT_SHAPE_ADDING = 5;
    public const uint CSL_EVT_SHAPE_ADDED = 6;
    public const uint CSL_EVT_PROPERTY_CHANGED = 7;
    public const uint CSL_EVT_BEFORE_SAVE = 8;
    public const uint CSL_EVT_AFTER_SAVE = 9;
    public const uint CSL_EVT_BEFORE_RENDER = 10;
    public const uint CSL_EVT_AFTER_RENDER = 11;
    public const uint CSL_EVT_TEMPLATE_MERGED = 12;

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanslides_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanslides_free_str(IntPtr ptr);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanslides_free_bytes(CsBytes b);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanslides_validate(byte[] data, UIntPtr len);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleanslides_pres_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleanslides_pres_open(byte[] data, UIntPtr len);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_close(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_set_event_callback(ulong handle, CslNativeEventCallback? cb, IntPtr userData);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_clear_event_callback(ulong handle);

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanslides_pres_get_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_set_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_slide_count(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_add_slide(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string title, [MarshalAs(UnmanagedType.LPUTF8Str)] string layout);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_delete_slide(ulong handle, uint slideIdx);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_move_slide(ulong handle, uint fromIdx, uint toIdx);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanslides_pres_get_slide_property(ulong handle, uint slideIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_set_slide_property(ulong handle, uint slideIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_add_textbox(ulong handle, uint slideIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string text, double x, double y, double w, double h, double fontSizePt, int bold);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_add_table_tsv(ulong handle, uint slideIdx, [MarshalAs(UnmanagedType.LPUTF8Str)] string tsvRows, double x, double y, double w, double h, int hasHeader);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanslides_pres_merge_json(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string jsonData);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CsBytes cleanslides_pres_save(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string formatName);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CsBytes cleanslides_pres_render_pdf(ulong handle, int profileCode, int modeCode);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanslides_pres_render_slide_svg(ulong handle, UIntPtr slideIdx);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CsBytes cleanslides_pres_render_slide_png(ulong handle, UIntPtr slideIdx, uint widthPx);

    public static string TakeStr(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero) return "";
        try { return Marshal.PtrToStringUTF8(ptr) ?? ""; }
        finally { cleanslides_free_str(ptr); }
    }

    public static byte[] TakeBytes(CsBytes b)
    {
        try
        {
            if (b.Err != IntPtr.Zero)
            {
                string err = Marshal.PtrToStringUTF8(b.Err) ?? "error";
                if (err == "cancelled") return Array.Empty<byte>();
                throw new InvalidOperationException(err);
            }
            if (b.Ptr == IntPtr.Zero || b.Len == UIntPtr.Zero) return Array.Empty<byte>();
            int len = checked((int)b.Len.ToUInt64());
            var arr = new byte[len];
            Marshal.Copy(b.Ptr, arr, 0, len);
            return arr;
        }
        finally { cleanslides_free_bytes(b); }
    }
}

public enum SlidePdfProfile { Pdf20 = 0, PdfA3b = 1, PdfUa1Tagged = 2 }
public enum SlidePdfMode { Slides = 0, Notes = 1, Handout2Up = 2, Handout4Up = 3, Handout6Up = 4 }

public sealed class SlideAddingEventArgs : CancelEventArgs
{
    public string Title { get; init; } = "";
    public string Layout { get; init; } = "";
}

public sealed class SlideEventArgs : EventArgs
{
    public int SlideIndex { get; init; }
    public string Title { get; init; } = "";
    public string Layout { get; init; } = "";
}

public sealed class ShapeAddingEventArgs : CancelEventArgs
{
    public int SlideIndex { get; init; }
    public string Kind { get; init; } = "";
    public string Text { get; init; } = "";
}

public sealed class SlidePropertyChangedEventArgs : EventArgs
{
    public string Scope { get; init; } = "";
    public string Key { get; init; } = "";
    public string NewValue { get; init; } = "";
}

public sealed class PresentationSaveEventArgs : CancelEventArgs
{
    public string Format { get; init; } = "";
    public long ByteCount { get; init; }
}

public sealed class CustomPropertyCollection
{
    private readonly CleanSlidesPresentation _pres;
    internal CustomPropertyCollection(CleanSlidesPresentation p) => _pres = p;
    public string this[string key] { get => _pres.GetProp($"custom:{key}"); set => _pres.SetProp($"custom:{key}", value); }
}

public sealed class SlideCollection : IEnumerable<CleanSlide>
{
    private readonly CleanSlidesPresentation _pres;
    internal SlideCollection(CleanSlidesPresentation p) => _pres = p;

    public int Count => NativeMethods.cleanslides_pres_slide_count(_pres.Handle);
    public CleanSlide this[int index] => new(_pres, (uint)index);

    public CleanSlide? Add(string title, string layout = "Title and Content")
    {
        int idx = NativeMethods.cleanslides_pres_add_slide(_pres.Handle, title, layout);
        if (idx == NativeMethods.CSL_ERR_CANCELLED) return null;
        if (idx < 0) throw new InvalidOperationException($"Failed to add slide (rc={idx}).");
        return new CleanSlide(_pres, (uint)idx);
    }

    public void Delete(int index) => NativeMethods.cleanslides_pres_delete_slide(_pres.Handle, (uint)index);
    public void Move(int fromIndex, int toIndex) => NativeMethods.cleanslides_pres_move_slide(_pres.Handle, (uint)fromIndex, (uint)toIndex);

    public IEnumerator<CleanSlide> GetEnumerator()
    {
        int n = Count;
        for (int i = 0; i < n; i++) yield return new CleanSlide(_pres, (uint)i);
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed class CleanSlide
{
    private readonly CleanSlidesPresentation _pres;
    public uint Index { get; }
    internal CleanSlide(CleanSlidesPresentation p, uint index) { _pres = p; Index = index; }

    private string GetProp(string k) => NativeMethods.TakeStr(NativeMethods.cleanslides_pres_get_slide_property(_pres.Handle, Index, k));
    private void SetProp(string k, string v) => NativeMethods.cleanslides_pres_set_slide_property(_pres.Handle, Index, k, v);

    public string Title { get => GetProp("title"); set => SetProp("title", value); }
    public string Layout { get => GetProp("layout"); set => SetProp("layout", value); }
    public bool Hidden { get => GetProp("hidden") == "true"; set => SetProp("hidden", value ? "true" : "false"); }
    public string Notes { get => GetProp("notes"); set => SetProp("notes", value); }
    public string PlainText => GetProp("plain_text");

    public int AddTextBox(string text, double x = 48, double y = 110, double w = 860, double h = 120, double fontSizePt = 18, bool bold = false) =>
        NativeMethods.cleanslides_pres_add_textbox(_pres.Handle, Index, text, x, y, w, h, fontSizePt, bold ? 1 : 0);

    public int AddTable(string[][] rows, double x = 48, double y = 140, double w = 640, double h = 240, bool hasHeader = true)
    {
        var lines = new string[rows.Length];
        for (int i = 0; i < rows.Length; i++) lines[i] = string.Join("\t", rows[i]);
        return NativeMethods.cleanslides_pres_add_table_tsv(_pres.Handle, Index, string.Join("\n", lines), x, y, w, h, hasHeader ? 1 : 0);
    }

    public string RenderSvg() => NativeMethods.TakeStr(NativeMethods.cleanslides_pres_render_slide_svg(_pres.Handle, (UIntPtr)Index));
    public byte[] RenderPng(uint widthPx = 960) => NativeMethods.TakeBytes(NativeMethods.cleanslides_pres_render_slide_png(_pres.Handle, (UIntPtr)Index, widthPx));
}

public sealed class CleanSlidesPresentation : IDisposable, INotifyPropertyChanged
{
    private ulong _handle;
    private readonly CslNativeEventCallback _nativeCb;
    private bool _disposed;

    public static string EngineVersion => NativeMethods.TakeStr(NativeMethods.cleanslides_version());

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<SlideAddingEventArgs>? SlideAdding;
    public event EventHandler<SlideEventArgs>? SlideAdded;
    public event EventHandler<int>? SlideDeleted;
    public event EventHandler<(int From, int To)>? SlideMoved;
    public event EventHandler<ShapeAddingEventArgs>? ShapeAdding;
    public event EventHandler<int>? ShapeAdded;
    public event EventHandler<SlidePropertyChangedEventArgs>? PresentationPropertyChanged;
    public event EventHandler<PresentationSaveEventArgs>? BeforeSave;
    public event EventHandler<PresentationSaveEventArgs>? AfterSave;
    public event EventHandler<CancelEventArgs>? BeforeRender;
    public event EventHandler<long>? AfterRender;
    public event EventHandler? TemplateMerged;

    public SlideCollection Slides { get; }
    public CustomPropertyCollection CustomProperties { get; }

    public CleanSlidesPresentation()
    {
        _handle = NativeMethods.cleanslides_pres_new();
        if (_handle == 0) throw new InvalidOperationException("Failed to create CleanSlides presentation.");
        _nativeCb = OnNativeEvent;
        NativeMethods.cleanslides_pres_set_event_callback(_handle, _nativeCb, IntPtr.Zero);
        Slides = new SlideCollection(this);
        CustomProperties = new CustomPropertyCollection(this);
    }

    private CleanSlidesPresentation(ulong h)
    {
        _handle = h;
        _nativeCb = OnNativeEvent;
        NativeMethods.cleanslides_pres_set_event_callback(_handle, _nativeCb, IntPtr.Zero);
        Slides = new SlideCollection(this);
        CustomProperties = new CustomPropertyCollection(this);
    }

    public static CleanSlidesPresentation Open(byte[] bytes)
    {
        ulong h = NativeMethods.cleanslides_pres_open(bytes, (UIntPtr)bytes.Length);
        if (h == 0) throw new InvalidDataException("Failed to open presentation bytes.");
        return new CleanSlidesPresentation(h);
    }

    internal ulong Handle => _disposed ? throw new ObjectDisposedException(nameof(CleanSlidesPresentation)) : _handle;
    internal string GetProp(string k) => NativeMethods.TakeStr(NativeMethods.cleanslides_pres_get_property(Handle, k));
    internal void SetProp(string k, string v, string? clrProp = null)
    {
        int rc = NativeMethods.cleanslides_pres_set_property(Handle, k, v);
        if (rc != NativeMethods.CSL_OK) throw new ArgumentException($"Failed to set property '{k}'.");
        if (clrProp is not null) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clrProp));
    }

    public string Title { get => GetProp("title"); set => SetProp("title", value, nameof(Title)); }
    public string Author { get => GetProp("author"); set => SetProp("author", value, nameof(Author)); }
    public string Subject { get => GetProp("subject"); set => SetProp("subject", value, nameof(Subject)); }
    public string Description { get => GetProp("description"); set => SetProp("description", value, nameof(Description)); }
    public string Language { get => GetProp("language"); set => SetProp("language", value, nameof(Language)); }
    public string Company { get => GetProp("company"); set => SetProp("company", value, nameof(Company)); }
    public string ThemeName { get => GetProp("theme_name"); set => SetProp("theme_name", value, nameof(ThemeName)); }
    public string AspectRatio { get => GetProp("aspect_ratio"); set => SetProp("aspect_ratio", value, nameof(AspectRatio)); }

    public void MergeTemplate(IDictionary<string, string> values) =>
        NativeMethods.cleanslides_pres_merge_json(Handle, JsonSerializer.Serialize(values));

    public byte[] Save(string format = "pptx") => NativeMethods.TakeBytes(NativeMethods.cleanslides_pres_save(Handle, format));
    public byte[] ToPdf(SlidePdfProfile profile = SlidePdfProfile.PdfUa1Tagged, SlidePdfMode mode = SlidePdfMode.Slides) =>
        NativeMethods.TakeBytes(NativeMethods.cleanslides_pres_render_pdf(Handle, (int)profile, (int)mode));

    private int OnNativeEvent(ulong handle, uint eventType, IntPtr payloadPtr, IntPtr userData)
    {
        string json = payloadPtr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(payloadPtr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            static string S(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : "";
            static int I(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.TryGetInt32(out var n) ? n : 0;

            switch (eventType)
            {
                case NativeMethods.CSL_EVT_SLIDE_ADDING:
                {
                    var a = new SlideAddingEventArgs { Title = S(r, "title"), Layout = S(r, "layout") };
                    SlideAdding?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CSL_EVT_SLIDE_ADDED:
                    SlideAdded?.Invoke(this, new SlideEventArgs { SlideIndex = I(r, "slide_index"), Title = S(r, "title"), Layout = S(r, "layout") });
                    return 0;
                case NativeMethods.CSL_EVT_SLIDE_DELETED:
                    SlideDeleted?.Invoke(this, I(r, "slide_index"));
                    return 0;
                case NativeMethods.CSL_EVT_SLIDE_MOVED:
                    SlideMoved?.Invoke(this, (I(r, "from"), I(r, "to")));
                    return 0;
                case NativeMethods.CSL_EVT_SHAPE_ADDING:
                {
                    var a = new ShapeAddingEventArgs { SlideIndex = I(r, "slide_index"), Kind = S(r, "kind"), Text = S(r, "text") };
                    ShapeAdding?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CSL_EVT_SHAPE_ADDED:
                    ShapeAdded?.Invoke(this, I(r, "object_id"));
                    return 0;
                case NativeMethods.CSL_EVT_PROPERTY_CHANGED:
                    PresentationPropertyChanged?.Invoke(this, new SlidePropertyChangedEventArgs { Scope = S(r, "scope"), Key = S(r, "key"), NewValue = S(r, "new_value") });
                    return 0;
                case NativeMethods.CSL_EVT_BEFORE_SAVE:
                {
                    var a = new PresentationSaveEventArgs { Format = S(r, "format") };
                    BeforeSave?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CSL_EVT_AFTER_SAVE:
                    AfterSave?.Invoke(this, new PresentationSaveEventArgs { Format = S(r, "format"), ByteCount = r.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0 });
                    return 0;
                case NativeMethods.CSL_EVT_BEFORE_RENDER:
                {
                    var a = new CancelEventArgs();
                    BeforeRender?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeMethods.CSL_EVT_AFTER_RENDER:
                    AfterRender?.Invoke(this, r.TryGetProperty("bytes", out var rb) && rb.TryGetInt64(out var rn) ? rn : 0);
                    return 0;
                case NativeMethods.CSL_EVT_TEMPLATE_MERGED:
                    TemplateMerged?.Invoke(this, EventArgs.Empty);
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
            NativeMethods.cleanslides_pres_clear_event_callback(_handle);
            NativeMethods.cleanslides_pres_close(_handle);
            _handle = 0;
        }
        GC.SuppressFinalize(this);
    }

    ~CleanSlidesPresentation() => Dispose();
}
