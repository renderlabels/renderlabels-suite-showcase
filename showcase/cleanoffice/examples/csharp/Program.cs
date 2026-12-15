using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanOffice
{
    [StructLayout(LayoutKind.Sequential)]
    public struct CoBytes { public IntPtr Ptr; public UIntPtr Len; public UIntPtr Cap; public int Status; }

    public static class CleanOfficeNative
    {
        private const string Lib = "cleanoffice_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CoBytes cleanoffice_create_demo_docx();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CoBytes cleanoffice_render_pdf(IntPtr data, UIntPtr len, int profileCode);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanoffice_free_bytes(CoBytes buf);
    }

    public class Program
    {
        public static void Main()
        {
            var docx = CleanOfficeNative.cleanoffice_create_demo_docx();
            var pdfua = CleanOfficeNative.cleanoffice_render_pdf(docx.Ptr, docx.Len, 2); // PDF/UA-1
            Console.WriteLine($"CleanOffice .NET Tagged PDF/UA-1: {pdfua.Len} bytes");
            CleanOfficeNative.cleanoffice_free_bytes(pdfua);
            CleanOfficeNative.cleanoffice_free_bytes(docx);
        }
    }
}
