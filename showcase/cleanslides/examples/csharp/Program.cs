using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanSlides
{
    [StructLayout(LayoutKind.Sequential)]
    public struct CsBytes { public IntPtr Ptr; public UIntPtr Len; public IntPtr Err; }

    public static class CleanSlidesNative
    {
        private const string Lib = "cleanslides_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CsBytes cleanslides_create_demo_pptx();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern CsBytes cleanslides_render_pdf(IntPtr ptr, UIntPtr len, int profile, int mode);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanslides_free_bytes(CsBytes b);
    }

    public class Program
    {
        public static void Main()
        {
            var pptx = CleanSlidesNative.cleanslides_create_demo_pptx();
            var pdf = CleanSlidesNative.cleanslides_render_pdf(pptx.Ptr, pptx.Len, 2, 3);
            Console.WriteLine($"CleanSlides .NET PDF/UA-1 4-Up Handout: {pdf.Len} bytes");
            CleanSlidesNative.cleanslides_free_bytes(pdf);
            CleanSlidesNative.cleanslides_free_bytes(pptx);
        }
    }
}
