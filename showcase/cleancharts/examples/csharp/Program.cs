using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanCharts
{
    public static class CleanChartsNative
    {
        private const string Lib = "cleancharts_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_render_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancharts_audit_json([MarshalAs(UnmanagedType.LPUTF8Str)] string specJson);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleancharts_free_string(IntPtr ptr);
    }

    public class Program
    {
        public static void Main()
        {
            string spec = "{\"type\":\"waterfall\",\"title\":\"EBITDA Bridge\",\"theme\":\"ibcs\",\"data\":[{\"label\":\"Q3\",\"value\":420,\"kind\":\"total\"},{\"label\":\"Growth\",\"value\":95},{\"label\":\"Q4\",\"value\":515,\"kind\":\"total\"}]}";
            IntPtr svg = CleanChartsNative.cleancharts_render_svg(spec);
            try { Console.WriteLine($"CleanCharts .NET IBCS SVG length: {Marshal.PtrToStringUTF8(svg)?.Length} chars"); }
            finally { CleanChartsNative.cleancharts_free_string(svg); }
        }
    }
}
