using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace RenderLabels.Zpl;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int RlZplEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeZpl
{
    private const string Lib = "zpl_render";

    public const uint EVT_FIELD_ADDING = 1;
    public const uint EVT_FIELD_ADDED = 2;
    public const uint EVT_PROPERTY_CHANGED = 3;
    public const uint EVT_BEFORE_RENDER = 4;
    public const uint EVT_AFTER_RENDER = 5;

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr rl_zpl_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void rl_zpl_free_bytes(IntPtr ptr, UIntPtr len);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong rl_zpl_builder_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_close(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_set_event_callback(ulong handle, RlZplEventCallback? cb, IntPtr userData);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_set_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_add_text(ulong handle, uint x, uint y, uint height, uint width, [MarshalAs(UnmanagedType.LPUTF8Str)] string text);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_add_box(ulong handle, uint x, uint y, uint w, uint h, uint thickness);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_add_barcode128(ulong handle, uint x, uint y, uint height, [MarshalAs(UnmanagedType.LPUTF8Str)] string data);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_add_qrcode(ulong handle, uint x, uint y, uint mag, [MarshalAs(UnmanagedType.LPUTF8Str)] string data);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_to_zpl(ulong handle, out IntPtr outPtr, out UIntPtr outLen);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_builder_render_png(ulong handle, out IntPtr outPtr, out UIntPtr outLen);

    public static byte[] TakeBytes(IntPtr ptr, UIntPtr len)
    {
        if (ptr == IntPtr.Zero || len == UIntPtr.Zero) return Array.Empty<byte>();
        try
        {
            int n = checked((int)len.ToUInt64());
            var arr = new byte[n];
            Marshal.Copy(ptr, arr, 0, n);
            return arr;
        }
        finally { rl_zpl_free_bytes(ptr, len); }
    }
}

public sealed class ZplFieldAddingEventArgs : CancelEventArgs
{
    public string Kind { get; init; } = "";
    public string Payload { get; init; } = "";
}

public sealed class ZplLabelBuilder : IDisposable, INotifyPropertyChanged
{
    private ulong _handle;
    private readonly RlZplEventCallback _cb;
    private bool _disposed;
    private uint _dpi = 203, _widthDots = 812, _heightDots = 1218, _printSpeed = 4, _quantity = 1;
    private int _darkness = 15;

    public static string EngineVersion => Marshal.PtrToStringUTF8(NativeZpl.rl_zpl_version()) ?? "";

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<ZplFieldAddingEventArgs>? FieldAdding;
    public event EventHandler<string>? FieldAdded;
    public event EventHandler<CancelEventArgs>? BeforeRender;
    public event EventHandler<long>? AfterRender;

    public ZplLabelBuilder()
    {
        _handle = NativeZpl.rl_zpl_builder_new();
        if (_handle == 0) throw new InvalidOperationException("Failed to create ZplLabelBuilder.");
        _cb = OnEvent;
        NativeZpl.rl_zpl_builder_set_event_callback(_handle, _cb, IntPtr.Zero);
    }

    private ulong Handle => _disposed ? throw new ObjectDisposedException(nameof(ZplLabelBuilder)) : _handle;
    private void SetProp(string k, string v, string clr)
    {
        NativeZpl.rl_zpl_builder_set_property(Handle, k, v);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clr));
    }

    public uint Dpi { get => _dpi; set { _dpi = value; SetProp("dpi", value.ToString(CultureInfo.InvariantCulture), nameof(Dpi)); } }
    public uint WidthDots { get => _widthDots; set { _widthDots = value; SetProp("width_dots", value.ToString(CultureInfo.InvariantCulture), nameof(WidthDots)); } }
    public uint HeightDots { get => _heightDots; set { _heightDots = value; SetProp("height_dots", value.ToString(CultureInfo.InvariantCulture), nameof(HeightDots)); } }
    public int Darkness { get => _darkness; set { _darkness = value; SetProp("darkness", value.ToString(CultureInfo.InvariantCulture), nameof(Darkness)); } }
    public uint PrintSpeed { get => _printSpeed; set { _printSpeed = value; SetProp("print_speed", value.ToString(CultureInfo.InvariantCulture), nameof(PrintSpeed)); } }
    public uint Quantity { get => _quantity; set { _quantity = value; SetProp("quantity", value.ToString(CultureInfo.InvariantCulture), nameof(Quantity)); } }

    public int AddText(uint x, uint y, uint height, uint width, string text) => NativeZpl.rl_zpl_builder_add_text(Handle, x, y, height, width, text);
    public int AddBox(uint x, uint y, uint w, uint h, uint thickness = 3) => NativeZpl.rl_zpl_builder_add_box(Handle, x, y, w, h, thickness);
    public int AddBarcode128(uint x, uint y, uint height, string data) => NativeZpl.rl_zpl_builder_add_barcode128(Handle, x, y, height, data);
    public int AddQrCode(uint x, uint y, uint mag, string data) => NativeZpl.rl_zpl_builder_add_qrcode(Handle, x, y, mag, data);

    public string ToZpl()
    {
        if (NativeZpl.rl_zpl_builder_to_zpl(Handle, out IntPtr p, out UIntPtr n) != 0) return "";
        return Encoding.UTF8.GetString(NativeZpl.TakeBytes(p, n));
    }

    public byte[] RenderPng()
    {
        int rc = NativeZpl.rl_zpl_builder_render_png(Handle, out IntPtr p, out UIntPtr n);
        if (rc == -5) return Array.Empty<byte>();
        if (rc != 0) throw new InvalidOperationException($"ZPL PNG render failed (rc={rc}).");
        return NativeZpl.TakeBytes(p, n);
    }

    private int OnEvent(ulong h, uint ev, IntPtr ptr, IntPtr user)
    {
        string json = ptr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(ptr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            static string S(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : "";
            switch (ev)
            {
                case NativeZpl.EVT_FIELD_ADDING:
                {
                    var a = new ZplFieldAddingEventArgs { Kind = S(r, "kind"), Payload = json };
                    FieldAdding?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeZpl.EVT_FIELD_ADDED: FieldAdded?.Invoke(this, S(r, "kind")); return 0;
                case NativeZpl.EVT_BEFORE_RENDER:
                {
                    var a = new CancelEventArgs();
                    BeforeRender?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeZpl.EVT_AFTER_RENDER: AfterRender?.Invoke(this, r.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0); return 0;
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
            NativeZpl.rl_zpl_builder_set_event_callback(_handle, null, IntPtr.Zero);
            NativeZpl.rl_zpl_builder_close(_handle);
            _handle = 0;
        }
        GC.SuppressFinalize(this);
    }
}
