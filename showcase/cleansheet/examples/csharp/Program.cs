using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanSheet
{
    public static class CleanSheetNative
    {
        private const string Lib = "cleansheet_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleansheet_wb_new();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleansheet_wb_set_cell(ulong h, uint sheet, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1, [MarshalAs(UnmanagedType.LPUTF8Str)] string val);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleansheet_wb_recalc(ulong h);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleansheet_wb_get_cell(ulong h, uint sheet, [MarshalAs(UnmanagedType.LPUTF8Str)] string a1);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleansheet_wb_close(ulong h);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleansheet_free_str(IntPtr ptr);
    }

    public class Program
    {
        public static void Main()
        {
            ulong wb = CleanSheetNative.cleansheet_wb_new();
            try
            {
                CleanSheetNative.cleansheet_wb_set_cell(wb, 0, "B2", "420000");
                CleanSheetNative.cleansheet_wb_set_cell(wb, 0, "B3", "485000");
                CleanSheetNative.cleansheet_wb_set_cell(wb, 0, "B4", "=SUM(B2:B3)");
                CleanSheetNative.cleansheet_wb_recalc(wb);
                IntPtr res = CleanSheetNative.cleansheet_wb_get_cell(wb, 0, "B4");
                Console.WriteLine($"CleanSheet .NET =SUM(B2:B3): {Marshal.PtrToStringUTF8(res)}");
                CleanSheetNative.cleansheet_free_str(res);
            }
            finally { CleanSheetNative.cleansheet_wb_close(wb); }
        }
    }
}
