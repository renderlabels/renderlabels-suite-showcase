using System;
using System.Runtime.InteropServices;
using System.Text;

namespace RenderLabels.Examples.CleanXml
{
    public static class CleanXmlNative
    {
        private const string Lib = "cleanxml_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleanxml_xpath_json(byte[] xml, UIntPtr xmlLen, byte[] expr, UIntPtr exprLen, int ver);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cleanxml_free_string(IntPtr ptr);
    }

    public class Program
    {
        public static void Main()
        {
            byte[] xml = Encoding.UTF8.GetBytes("<order id='ORD-2026'><item price='990.00'/></order>");
            byte[] expr = Encoding.UTF8.GetBytes("//item/@price");
            IntPtr p = CleanXmlNative.cleanxml_xpath_json(xml, (UIntPtr)xml.Length, expr, (UIntPtr)expr.Length, 31);
            try { Console.WriteLine(Marshal.PtrToStringUTF8(p)); }
            finally { CleanXmlNative.cleanxml_free_string(p); }
        }
    }
}
