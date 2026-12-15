using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace RenderLabels.CleanEdi;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int CleanEdiEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeEdi
{
    private const string Lib = "cleanedi_ffi";
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanedi_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanedi_free_string(IntPtr ptr);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleanedi_session_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanedi_session_close(ulong h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanedi_session_set_event_callback(ulong h, CleanEdiEventCallback? cb, IntPtr u);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanedi_session_set_property(ulong h, [MarshalAs(UnmanagedType.LPUTF8Str)] string k, [MarshalAs(UnmanagedType.LPUTF8Str)] string v);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanedi_session_add_segment(ulong h, [MarshalAs(UnmanagedType.LPUTF8Str)] string seg);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanedi_session_to_edifact(ulong h);
    public static string TakeStr(IntPtr p) { if (p == IntPtr.Zero) return ""; try { return Marshal.PtrToStringUTF8(p) ?? ""; } finally { cleanedi_free_string(p); } }
}

public sealed class SegmentAddingEventArgs : CancelEventArgs { public string Segment { get; init; } = ""; }

public sealed class CleanEdiSession : IDisposable, INotifyPropertyChanged
{
    private ulong _h;
    private readonly CleanEdiEventCallback _cb;
    private string _sender = "SENDER01", _receiver = "RECEIVER01", _ref = "000001";

    public static string EngineVersion => Marshal.PtrToStringUTF8(NativeEdi.cleanedi_version()) ?? "";
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<SegmentAddingEventArgs>? SegmentAdding;
    public event EventHandler<string>? SegmentAdded;

    public CleanEdiSession()
    {
        _h = NativeEdi.cleanedi_session_new();
        _cb = OnEvent;
        NativeEdi.cleanedi_session_set_event_callback(_h, _cb, IntPtr.Zero);
    }

    private void SetProp(string k, string v, string clr) { NativeEdi.cleanedi_session_set_property(_h, k, v); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clr)); }
    public string SenderId { get => _sender; set { _sender = value; SetProp("sender_id", value, nameof(SenderId)); } }
    public string ReceiverId { get => _receiver; set { _receiver = value; SetProp("receiver_id", value, nameof(ReceiverId)); } }
    public string ControlRef { get => _ref; set { _ref = value; SetProp("control_ref", value, nameof(ControlRef)); } }

    public int AddSegment(string segment) => NativeEdi.cleanedi_session_add_segment(_h, segment);
    public string ToEdifact() => NativeEdi.TakeStr(NativeEdi.cleanedi_session_to_edifact(_h));

    private int OnEvent(ulong h, uint ev, IntPtr ptr, IntPtr u)
    {
        string json = ptr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(ptr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var seg = doc.RootElement.TryGetProperty("segment", out var s) ? (s.GetString() ?? "") : "";
            if (ev == 1) { var a = new SegmentAddingEventArgs { Segment = seg }; SegmentAdding?.Invoke(this, a); return a.Cancel ? 1 : 0; }
            if (ev == 2) SegmentAdded?.Invoke(this, seg);
        }
        catch { }
        return 0;
    }

    public void Dispose() { if (_h != 0) { NativeEdi.cleanedi_session_set_event_callback(_h, null, IntPtr.Zero); NativeEdi.cleanedi_session_close(_h); _h = 0; } }
}
