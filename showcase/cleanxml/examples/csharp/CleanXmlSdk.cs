using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace RenderLabels.CleanXml;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int CleanXmlEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeXml
{
    private const string Lib = "cleanxml_ffi";
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanxml_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanxml_free_string(IntPtr ptr);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleanxml_session_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanxml_session_close(ulong h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanxml_session_set_event_callback(ulong h, CleanXmlEventCallback? cb, IntPtr u);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanxml_session_set_property(ulong h, [MarshalAs(UnmanagedType.LPUTF8Str)] string k, [MarshalAs(UnmanagedType.LPUTF8Str)] string v);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanxml_session_load(ulong h, byte[] data, UIntPtr len);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanxml_session_xpath(ulong h, byte[] expr, UIntPtr len);
    public static string TakeStr(IntPtr p) { if (p == IntPtr.Zero) return ""; try { return Marshal.PtrToStringUTF8(p) ?? ""; } finally { cleanxml_free_string(p); } }
}

public sealed class CleanXmlSession : IDisposable, INotifyPropertyChanged
{
    private ulong _h;
    private readonly CleanXmlEventCallback _cb;
    private bool _pretty = true, _validateDtd;

    public static string EngineVersion => NativeXml.TakeStr(NativeXml.cleanxml_version());
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<CancelEventArgs>? BeforeParse;
    public event EventHandler<string>? AfterParse;

    public CleanXmlSession()
    {
        _h = NativeXml.cleanxml_session_new();
        _cb = OnEvent;
        NativeXml.cleanxml_session_set_event_callback(_h, _cb, IntPtr.Zero);
    }

    public bool Pretty { get => _pretty; set { _pretty = value; NativeXml.cleanxml_session_set_property(_h, "pretty", value ? "true" : "false"); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Pretty))); } }
    public bool ValidateDtd { get => _validateDtd; set { _validateDtd = value; NativeXml.cleanxml_session_set_property(_h, "validate_dtd", value ? "true" : "false"); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ValidateDtd))); } }

    public string LoadXml(string xml) { var b = Encoding.UTF8.GetBytes(xml); return NativeXml.TakeStr(NativeXml.cleanxml_session_load(_h, b, (UIntPtr)b.Length)); }
    public string QueryXPath(string expr) { var b = Encoding.UTF8.GetBytes(expr); return NativeXml.TakeStr(NativeXml.cleanxml_session_xpath(_h, b, (UIntPtr)b.Length)); }

    private int OnEvent(ulong h, uint ev, IntPtr ptr, IntPtr u)
    {
        string json = ptr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(ptr) ?? "{}");
        if (ev == 1) { var a = new CancelEventArgs(); BeforeParse?.Invoke(this, a); return a.Cancel ? 1 : 0; }
        if (ev == 2) AfterParse?.Invoke(this, json);
        return 0;
    }

    public void Dispose() { if (_h != 0) { NativeXml.cleanxml_session_set_event_callback(_h, null, IntPtr.Zero); NativeXml.cleanxml_session_close(_h); _h = 0; } }
}
