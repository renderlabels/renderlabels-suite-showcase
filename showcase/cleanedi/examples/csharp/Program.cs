using System;
using System.Runtime.InteropServices;
using System.Text;

namespace RenderLabels.Examples.CleanEdi
{
    public static class CleanEdiNative
    {
        private const string Lib = "cleanedi_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanedi_parse_edifact(byte[] data, UIntPtr len);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanedi_generate_contrl(byte[] data, UIntPtr len);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanedi_free_string(IntPtr ptr);
    }

    public class Program
    {
        public static void Main()
        {
            byte[] edi = Encoding.UTF8.GetBytes("UNA:+.? 'UNB+UNOC:3+4012345000009:14+4098765000001:14+261215:1030+00000001'UNH+1+DESADV:D:96A:UN'UNT+2+1'UNZ+1+00000001'");
            IntPtr p = CleanEdiNative.cleanedi_generate_contrl(edi, (UIntPtr)edi.Length);
            try { Console.WriteLine(Marshal.PtrToStringUTF8(p)); }
            finally { CleanEdiNative.cleanedi_free_string(p); }
        }
    }
}
