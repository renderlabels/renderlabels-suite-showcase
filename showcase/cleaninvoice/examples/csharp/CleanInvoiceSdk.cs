using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace RenderLabels.CleanInvoice;

[StructLayout(LayoutKind.Sequential)]
internal struct CleanInvoiceBuffer { public IntPtr Data; public UIntPtr Len; }

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int CleanInvoiceEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeInvoice
{
    private const string Lib = "cleaninvoice_ffi";
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleaninvoice_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleaninvoice_free_buffer(CleanInvoiceBuffer buf);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleaninvoice_builder_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleaninvoice_builder_close(ulong h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleaninvoice_builder_set_event_callback(ulong h, CleanInvoiceEventCallback? cb, IntPtr u);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleaninvoice_builder_set_property(ulong h, [MarshalAs(UnmanagedType.LPUTF8Str)] string k, [MarshalAs(UnmanagedType.LPUTF8Str)] string v);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleaninvoice_builder_add_line(ulong h, [MarshalAs(UnmanagedType.LPUTF8Str)] string desc, double qty, double unitPrice, double vatPct);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanInvoiceBuffer cleaninvoice_builder_export_json(ulong h);

    public static string TakeUtf8(CleanInvoiceBuffer b)
    {
        if (b.Data == IntPtr.Zero || b.Len == UIntPtr.Zero) return "";
        try { int n = checked((int)b.Len.ToUInt64()); var arr = new byte[n]; Marshal.Copy(b.Data, arr, 0, n); return Encoding.UTF8.GetString(arr); }
        finally { cleaninvoice_free_buffer(b); }
    }
}

public sealed class InvoiceLineAddingEventArgs : CancelEventArgs { public string Description { get; init; } = ""; }

public sealed class CleanInvoiceBuilder : IDisposable, INotifyPropertyChanged
{
    private ulong _h;
    private readonly CleanInvoiceEventCallback _cb;
    private string _invNo = "INV-2026-001", _currency = "EUR", _seller = "", _buyer = "", _profile = "xrechnung-3.0";

    public static string EngineVersion => Marshal.PtrToStringUTF8(NativeInvoice.cleaninvoice_version()) ?? "";
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<InvoiceLineAddingEventArgs>? LineAdding;
    public event EventHandler<string>? TotalsRecalculated;
    public event EventHandler<long>? AfterExport;

    public CleanInvoiceBuilder()
    {
        _h = NativeInvoice.cleaninvoice_builder_new();
        _cb = OnEvent;
        NativeInvoice.cleaninvoice_builder_set_event_callback(_h, _cb, IntPtr.Zero);
    }

    private void SetProp(string k, string v, string clr) { NativeInvoice.cleaninvoice_builder_set_property(_h, k, v); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clr)); }
    public string InvoiceNumber { get => _invNo; set { _invNo = value; SetProp("invoice_number", value, nameof(InvoiceNumber)); } }
    public string Currency { get => _currency; set { _currency = value; SetProp("currency", value, nameof(Currency)); } }
    public string SellerName { get => _seller; set { _seller = value; SetProp("seller_name", value, nameof(SellerName)); } }
    public string BuyerName { get => _buyer; set { _buyer = value; SetProp("buyer_name", value, nameof(BuyerName)); } }
    public string Profile { get => _profile; set { _profile = value; SetProp("profile", value, nameof(Profile)); } }

    public int AddLineItem(string description, double qty, double unitPrice, double vatPercent = 19.0) =>
        NativeInvoice.cleaninvoice_builder_add_line(_h, description, qty, unitPrice, vatPercent);
    public string ExportJson() => NativeInvoice.TakeUtf8(NativeInvoice.cleaninvoice_builder_export_json(_h));

    private int OnEvent(ulong h, uint ev, IntPtr ptr, IntPtr u)
    {
        string json = ptr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(ptr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            if (ev == 1)
            {
                var a = new InvoiceLineAddingEventArgs { Description = r.TryGetProperty("description", out var d) ? (d.GetString() ?? "") : "" };
                LineAdding?.Invoke(this, a);
                return a.Cancel ? 1 : 0;
            }
            if (ev == 4) TotalsRecalculated?.Invoke(this, json);
            if (ev == 6) AfterExport?.Invoke(this, r.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0);
        }
        catch { }
        return 0;
    }

    public void Dispose() { if (_h != 0) { NativeInvoice.cleaninvoice_builder_set_event_callback(_h, null, IntPtr.Zero); NativeInvoice.cleaninvoice_builder_close(_h); _h = 0; } }
}
