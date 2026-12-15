using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanInvoice
{
    [StructLayout(LayoutKind.Sequential)]
    public struct CleanInvoiceBuffer { public IntPtr Data; public UIntPtr Len; }

    public static class CleanInvoiceNative
    {
        private const string Lib = "cleaninvoice_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleaninvoice_validate_iban([MarshalAs(UnmanagedType.LPUTF8Str)] string iban);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleaninvoice_validate_leitweg_id([MarshalAs(UnmanagedType.LPUTF8Str)] string id);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanInvoiceBuffer cleaninvoice_preset_json([MarshalAs(UnmanagedType.LPUTF8Str)] string name);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanInvoiceBuffer cleaninvoice_generate_zugferd_pdf(IntPtr data, UIntPtr len, [MarshalAs(UnmanagedType.LPUTF8Str)] string lang);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleaninvoice_free_buffer(CleanInvoiceBuffer buf);
    }

    public class Program
    {
        public static void Main()
        {
            Console.WriteLine($"IBAN valid: {CleanInvoiceNative.cleaninvoice_validate_iban("DE89370400440532013000") == 1}");
            var preset = CleanInvoiceNative.cleaninvoice_preset_json("xrechnung_b2g");
            var pdf = CleanInvoiceNative.cleaninvoice_generate_zugferd_pdf(preset.Data, preset.Len, "de");
            Console.WriteLine($"Generated ZUGFeRD 2.x PDF/A-3b: {pdf.Len} bytes");
            CleanInvoiceNative.cleaninvoice_free_buffer(pdf);
            CleanInvoiceNative.cleaninvoice_free_buffer(preset);
        }
    }
}
