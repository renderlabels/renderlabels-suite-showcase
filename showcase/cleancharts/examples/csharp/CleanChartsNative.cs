using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace RenderLabels.CleanCharts;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int CleanChartsEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

public static class CleanChartsNative
{
    private const string LibName = "cleancharts_ffi";

    public const uint CC_EVT_SERIES_ADDING = 1;
    public const uint CC_EVT_SERIES_ADDED = 2;
    public const uint CC_EVT_POINT_APPENDED = 3;
    public const uint CC_EVT_PROPERTY_CHANGED = 4;
    public const uint CC_EVT_BEFORE_RENDER = 5;
    public const uint CC_EVT_AFTER_RENDER = 6;
    public const uint CC_EVT_AUDIT_COMPLETED = 7;

    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_abi_version();
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_render_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_render_html([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancharts_render_binary([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson, [MarshalAs(UnmanagedType.LPUTF8Str)] string format, byte[] outBuf, UIntPtr outCap);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_audit_json([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_autofix_json([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancharts_set_license_key([MarshalAs(UnmanagedType.LPUTF8Str)] string key);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_license_status_json();
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern void cleancharts_free_string(IntPtr ptr);

    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleancharts_chart_new();
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancharts_chart_close(ulong handle);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancharts_chart_set_event_callback(ulong handle, CleanChartsEventCallback? cb, IntPtr userData);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancharts_chart_set_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_chart_get_property(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancharts_chart_add_series(ulong handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, [MarshalAs(UnmanagedType.LPUTF8Str)] string valuesCsv);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_chart_render_svg(ulong handle);
    [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_chart_audit_json(ulong handle);

    public static string TakeStr(IntPtr p)
    {
        if (p == IntPtr.Zero) return "";
        try { return Marshal.PtrToStringUTF8(p) ?? ""; }
        finally { cleancharts_free_string(p); }
    }
}

public sealed class SeriesAddingEventArgs : CancelEventArgs { public string Name { get; init; } = ""; }
public sealed class ChartPropertyChangedEventArgs : EventArgs { public string Key { get; init; } = ""; public string NewValue { get; init; } = ""; }

public sealed class CleanChart : IDisposable, INotifyPropertyChanged
{
    private ulong _handle;
    private readonly CleanChartsEventCallback _cb;
    private bool _disposed;

    public static string EngineVersion => Marshal.PtrToStringUTF8(CleanChartsNative.cleancharts_abi_version()) ?? "";

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<SeriesAddingEventArgs>? SeriesAdding;
    public event EventHandler<string>? SeriesAdded;
    public event EventHandler<ChartPropertyChangedEventArgs>? ChartPropertyChanged;
    public event EventHandler<CancelEventArgs>? BeforeRender;
    public event EventHandler<long>? AfterRender;
    public event EventHandler<long>? AuditCompleted;

    public CleanChart()
    {
        _handle = CleanChartsNative.cleancharts_chart_new();
        if (_handle == 0) throw new InvalidOperationException("Failed to create CleanChart.");
        _cb = OnNativeEvent;
        CleanChartsNative.cleancharts_chart_set_event_callback(_handle, _cb, IntPtr.Zero);
    }

    private ulong Handle => _disposed ? throw new ObjectDisposedException(nameof(CleanChart)) : _handle;
    private string GetProp(string k) => CleanChartsNative.TakeStr(CleanChartsNative.cleancharts_chart_get_property(Handle, k));
    private void SetProp(string k, string v, string? clr = null)
    {
        CleanChartsNative.cleancharts_chart_set_property(Handle, k, v);
        if (clr is not null) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(clr));
    }

    public string ChartType { get => GetProp("chart_type"); set => SetProp("chart_type", value, nameof(ChartType)); }
    public string Title { get => GetProp("title"); set => SetProp("title", value, nameof(Title)); }
    public string Subtitle { get => GetProp("subtitle"); set => SetProp("subtitle", value, nameof(Subtitle)); }
    public string Theme { get => GetProp("theme"); set => SetProp("theme", value, nameof(Theme)); }
    public int Width { get => int.TryParse(GetProp("width"), out var v) ? v : 800; set => SetProp("width", value.ToString(CultureInfo.InvariantCulture), nameof(Width)); }
    public int Height { get => int.TryParse(GetProp("height"), out var v) ? v : 460; set => SetProp("height", value.ToString(CultureInfo.InvariantCulture), nameof(Height)); }
    public string XLabel { get => GetProp("x_label"); set => SetProp("x_label", value, nameof(XLabel)); }
    public string YLabel { get => GetProp("y_label"); set => SetProp("y_label", value, nameof(YLabel)); }
    public bool ShowLegend { get => GetProp("show_legend") == "true"; set => SetProp("show_legend", value ? "true" : "false", nameof(ShowLegend)); }
    public bool ShowGrid { get => GetProp("show_grid") == "true"; set => SetProp("show_grid", value ? "true" : "false", nameof(ShowGrid)); }
    public int SeriesCount => int.TryParse(GetProp("series_count"), out var v) ? v : 0;

    public void SetCategories(params string[] categories) => SetProp("categories_csv", string.Join(",", categories));
    public int AddSeries(string name, params double[] values) =>
        CleanChartsNative.cleancharts_chart_add_series(Handle, name, string.Join(",", Array.ConvertAll(values, v => v.ToString(CultureInfo.InvariantCulture))));
    public string RenderSvg() => CleanChartsNative.TakeStr(CleanChartsNative.cleancharts_chart_render_svg(Handle));
    public string AuditJson() => CleanChartsNative.TakeStr(CleanChartsNative.cleancharts_chart_audit_json(Handle));

    private int OnNativeEvent(ulong h, uint ev, IntPtr ptr, IntPtr user)
    {
        string json = ptr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(ptr) ?? "{}");
        try
        {
            using var doc = JsonDocument.Parse(json);
            var r = doc.RootElement;
            static string S(JsonElement el, string k) => el.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : "";
            switch (ev)
            {
                case CleanChartsNative.CC_EVT_SERIES_ADDING:
                {
                    var a = new SeriesAddingEventArgs { Name = S(r, "name") };
                    SeriesAdding?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case CleanChartsNative.CC_EVT_SERIES_ADDED: SeriesAdded?.Invoke(this, S(r, "name")); return 0;
                case CleanChartsNative.CC_EVT_PROPERTY_CHANGED: ChartPropertyChanged?.Invoke(this, new ChartPropertyChangedEventArgs { Key = S(r, "key"), NewValue = S(r, "new_value") }); return 0;
                case CleanChartsNative.CC_EVT_BEFORE_RENDER:
                {
                    var a = new CancelEventArgs();
                    BeforeRender?.Invoke(this, a);
                    return a.Cancel ? 1 : 0;
                }
                case CleanChartsNative.CC_EVT_AFTER_RENDER: AfterRender?.Invoke(this, r.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var n) ? n : 0); return 0;
                case CleanChartsNative.CC_EVT_AUDIT_COMPLETED: AuditCompleted?.Invoke(this, r.TryGetProperty("bytes", out var ab) && ab.TryGetInt64(out var an) ? an : 0); return 0;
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
            CleanChartsNative.cleancharts_chart_set_event_callback(_handle, null, IntPtr.Zero);
            CleanChartsNative.cleancharts_chart_close(_handle);
            _handle = 0;
        }
        GC.SuppressFinalize(this);
    }
}
