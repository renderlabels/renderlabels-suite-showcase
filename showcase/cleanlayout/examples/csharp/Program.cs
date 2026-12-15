using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanLayout
{
    public static class CleanLayoutNative
    {
        private const string Lib = "cleanlayout_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_api_version();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_layout_json([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_layout_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_validate_json([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cl_free_string(IntPtr ptr);
    }

    public class Program
    {
        public static void Main()
        {
            string graph = "{\"schemaVersion\":\"1.0\",\"options\":{\"direction\":\"LR\"},\"nodes\":[{\"id\":\"a\",\"width\":120,\"height\":60},{\"id\":\"b\",\"width\":120,\"height\":60}],\"edges\":[{\"id\":\"e1\",\"source\":\"a\",\"target\":\"b\"}]}";
            IntPtr p = CleanLayoutNative.cl_validate_json(graph);
            try { Console.WriteLine($"CleanLayout .NET v{Marshal.PtrToStringUTF8(CleanLayoutNative.cl_api_version())}: {Marshal.PtrToStringUTF8(p)}"); }
            finally { CleanLayoutNative.cl_free_string(p); }
        }
    }
}
