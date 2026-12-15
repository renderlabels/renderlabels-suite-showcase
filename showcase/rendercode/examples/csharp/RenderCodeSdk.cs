using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace RenderLabels.RenderCode;

[StructLayout(LayoutKind.Sequential)]
internal struct RenderCodeBuffer
{
    public IntPtr Ptr;
    public UIntPtr Len;
    public uint Width;
    public uint Height;
    public uint Stride;
    public int Status;
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int RenderCodeEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeRenderCode
{
    private const string Lib = "rendercode";

    public const uint EVT_BEFORE_ENCODE = 1;
    public const uint EVT_AFTER_ENCODE = 2;
    public const uint EVT_PROPERTY_CHANGED = 3;

    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr rendercode_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void rendercode_free_buffer(RenderCodeBuffer buf);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong rendercode_session_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rendercode_session_close(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rendercode_session_set_event_callback(ulong handle, RenderCodeEventCallback? cb, IntPtr userData);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rendercode_session_set_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern RenderCodeBuffer rendercode_session_render_svg(ulong handle);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern RenderCodeBuffer rendercode_session_render_png(ulong handle);

    public static byte[] TakeBytes(RenderCodeBuffer b)
    {
        try
        {
            if (b.Status == -5) return Array.Empty<byte>();
            if (b.Status != 0 || b.Ptr == IntPtr.Zero || b.Len == UIntPtr.Zero) return Array.Empty<byte>();
            int len = checked((int)b.Len.ToUInt64());
            var arr = new byte[len];
            Marshal.Copy(b.Ptr, arr, 0, len);
            return arr;
        }
        finally { rendercode_free_buffer(b); }
    }
}

public sealed class BeforeEncodeEventArgs : CancelEventArgs
{
    public string Symbology { get; init; } = "";
    public string Data { get; init; } = "";
}

public sealed class RenderCodeEncoder : IDisposable, INotifyPropertyChanged
{
    private ulong _handle;
    private readonly RenderCodeEventCallback _cb;
    private bool _disposed;
    private string _symbology = "qr", _data = "", _ecLevel = "auto";
    private uint _scale = 4, _targetDpi = 300;
    private bool _showText = true;

    public static string EngineVersion => Marshal.PtrToStringUTF8(NativeRenderCode.rendercode_version()) ?? "";

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<BeforeEncodeEventArgs>? BeforeEncode;
    public event EventHandler<long>? AfterEncode;

    public RenderCodeEncoder()
    {
        _handle = NativeRenderCode.rendercode_session_new();
        if (_handle == 0) throw new InvalidOperationException("Failed to create RenderCode session.");
        _cb = OnEvent;
        NativeRenderCode.rendercode_session_set_event_callback(_handle, _cb, IntPtr.Zero);
    }

    private ulong Handle => _disposed ? throw new ObjectDisposedException(nameof(RenderCodeEncoder)) : _handle;
    private void SetProp(string k, string v, string clr)
    {
        NativeRenderCode.rendercode_session_set_property(Handle, k, v);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clr));
    }

    public string Symbology { get => _symbology; set { _symbology = value; SetProp("symbology", value, nameof(Symbology)); } }
    public string Data { get => _data; set { _data = value; SetProp("data", value, nameof(Data)); } }
    public string ErrorCorrection { get => _ecLevel; set { _ecLevel = value; SetProp("ec_level", value, nameof(ErrorCorrection)); } }
    public uint Scale { get => _scale; set { _scale = value; SetProp("scale", value.ToString(CultureInfo.InvariantCulture), nameof(Scale)); } }
    public uint TargetDpi { get => _targetDpi; set { _targetDpi = value; SetProp("target_dpi", value.ToString(CultureInfo.InvariantCulture), nameof(TargetDpi)); } }
    public bool ShowText { get => _showText; set { _showText = value; SetProp("show_text", value ? "true" : "false", nameof(ShowText)); } }

    public string RenderSvg() => Encoding.UTF8.GetString(NativeRenderCode.TakeBytes(NativeRenderCode.rendercode_session_render_svg(Handle)));
    public byte[] RenderPng() => NativeRenderCode.TakeBytes(NativeRenderCode.rendercode_session_render_png(Handle));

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
                case NativeRenderCode.EVT_BEFORE_ENCODE:
                {
                    var a = new BeforeEncodeEventArgs { Symbology = S(r, "symbology"), Data = S(r, "data") };
                    BeforeEncode?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case NativeRenderCode.EVT_AFTER_ENCODE:
                    AfterEncode?.Invoke(this, r.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0);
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
            NativeRenderCode.rendercode_session_set_event_callback(_handle, null, IntPtr.Zero);
            NativeRenderCode.rendercode_session_close(_handle);
            _handle = 0;
        }
        GC.SuppressFinalize(this);
    }
}
