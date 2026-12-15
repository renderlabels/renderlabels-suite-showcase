using System;
using System.Runtime.InteropServices;
using System.Text;

namespace RenderLabels.Examples.RenderCode
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RenderCodeOptions { public byte EcLevel; public int QuietZone; public int BarHeight; public uint RowHeight; public uint Scale; public uint TargetDpi; public byte BearerBars; public byte Rectangular; public byte ShowText; }

    [StructLayout(LayoutKind.Sequential)]
    public struct RenderCodeBuffer { public IntPtr Ptr; public UIntPtr Len; public uint Width; public uint Height; public uint Stride; public int Status; }

    public static class RenderCodeNative
    {
        private const string Lib = "rendercode";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr rendercode_version();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr rendercode_encode(uint symId, byte[] data, UIntPtr len, ref RenderCodeOptions opts);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern RenderCodeBuffer rendercode_render_svg(IntPtr handle);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void rendercode_free_buffer(RenderCodeBuffer buf);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void rendercode_free_handle(IntPtr handle);
    }

    public class Program
    {
        public static void Main()
        {
            byte[] payload = Encoding.UTF8.GetBytes("(01)04012345678901(17)281231(10)BATCH42");
            var opts = new RenderCodeOptions { Scale = 4, TargetDpi = 300, QuietZone = -1, RowHeight = 3, ShowText = 1 };
            IntPtr h = RenderCodeNative.rendercode_encode(211, payload, (UIntPtr)payload.Length, ref opts); // 211 = GS1 DataMatrix
            if (h != IntPtr.Zero)
            {
                try
                {
                    var svg = RenderCodeNative.rendercode_render_svg(h);
                    Console.WriteLine($"RenderCode v{Marshal.PtrToStringUTF8(RenderCodeNative.rendercode_version())} GS1 DataMatrix SVG: {svg.Len} bytes");
                    RenderCodeNative.rendercode_free_buffer(svg);
                }
                finally { RenderCodeNative.rendercode_free_handle(h); }
            }
        }
    }
}
