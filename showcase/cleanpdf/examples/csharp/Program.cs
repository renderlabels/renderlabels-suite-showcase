using System;
using System.IO;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanPdf
{
    [StructLayout(LayoutKind.Sequential)]
    public struct CleanPdfBuffer { public IntPtr Data; public UIntPtr Len; }

    public static class CleanPdfNative
    {
        private const string Lib = "cleanpdf_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanpdf_version();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanpdf_builder_new();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanpdf_builder_free(IntPtr b);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_add_page(IntPtr b, double w, double h);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleanpdf_builder_draw_text(IntPtr b, int page, [MarshalAs(UnmanagedType.LPUTF8Str)] string font, double size, double x, double y, double r, double g, double bl, [MarshalAs(UnmanagedType.LPUTF8Str)] string text);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CleanPdfBuffer cleanpdf_builder_build(IntPtr b, int compressedXref);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanpdf_free_buffer(CleanPdfBuffer buf);
    }

    public class Program
    {
        public static void Main()
        {
            IntPtr b = CleanPdfNative.cleanpdf_builder_new();
            try
            {
                CleanPdfNative.cleanpdf_builder_add_page(b, 595.28, 841.89);
                CleanPdfNative.cleanpdf_builder_draw_text(b, 0, "Helvetica-Bold", 18, 50, 780, 0.05, 0.3, 0.5, "CleanPDF 1.0 .NET PDF 2.0");
                var buf = CleanPdfNative.cleanpdf_builder_build(b, 1);
                byte[] pdf = new byte[(int)buf.Len];
                Marshal.Copy(buf.Data, pdf, 0, pdf.Length);
                File.WriteAllBytes("dotnet_demo.pdf", pdf);
                CleanPdfNative.cleanpdf_free_buffer(buf);
                Console.WriteLine($"Wrote dotnet_demo.pdf ({pdf.Length} bytes)");
            }
            finally { CleanPdfNative.cleanpdf_builder_free(b); }
        }
    }
}
