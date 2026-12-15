using System;
using System.IO;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.Zpl
{
    public static class ZplNative
    {
        private const string Lib = "ZPL-Render";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr rl_zpl_version();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_license_set([MarshalAs(UnmanagedType.LPUTF8Str)] string key);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_render_png([MarshalAs(UnmanagedType.LPUTF8Str)] string zpl, uint srcDpi, uint dstDpi, uint w, uint h, out IntPtr outPtr, out UIntPtr outLen);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int rl_zpl_render_pdf([MarshalAs(UnmanagedType.LPUTF8Str)] string zpl, uint srcDpi, uint dstDpi, uint w, uint h, out IntPtr outPtr, out UIntPtr outLen);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void rl_zpl_free_bytes(IntPtr ptr, UIntPtr len);
    }

    public class Program
    {
        public static void Main()
        {
            string zpl = "^XA^PW812^LL1218^FO40,40^A0N,40,40^FD3PL SHIPPING LABEL^FS^FO40,140^BY3^BCN,120,Y,N,N^FD003401234567890123^FS^XZ";
            Console.WriteLine($"RenderLabels ZPL v{Marshal.PtrToStringUTF8(ZplNative.rl_zpl_version())}");
            if (ZplNative.rl_zpl_render_png(zpl, 203, 300, 812, 1218, out IntPtr ptr, out UIntPtr len) == 0)
            {
                try
                {
                    byte[] bytes = new byte[(int)len];
                    Marshal.Copy(ptr, bytes, 0, bytes.Length);
                    File.WriteAllBytes("shipping_label_300dpi.png", bytes);
                    Console.WriteLine($"Saved shipping_label_300dpi.png ({bytes.Length} bytes)");
                }
                finally { ZplNative.rl_zpl_free_bytes(ptr, len); }
            }
        }
    }
}
