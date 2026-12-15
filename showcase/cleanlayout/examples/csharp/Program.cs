using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanLayout
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void ClEventCallback(uint eventCode, IntPtr eventJson, IntPtr userData);

    public static class CleanLayoutNative
    {
        private const string Lib = "cleanlayout_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_api_version();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_create([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cl_session_destroy(IntPtr session);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_set_event_callback(IntPtr session, ClEventCallback? cb, IntPtr userData);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_set_property(IntPtr session, [MarshalAs(UnmanagedType.LPUTF8Str)] string tt, [MarshalAs(UnmanagedType.LPUTF8Str)] string tid, [MarshalAs(UnmanagedType.LPUTF8Str)] string k, [MarshalAs(UnmanagedType.LPUTF8Str)] string v);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_get_property(IntPtr session, [MarshalAs(UnmanagedType.LPUTF8Str)] string tt, [MarshalAs(UnmanagedType.LPUTF8Str)] string tid, [MarshalAs(UnmanagedType.LPUTF8Str)] string k);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_move_node(IntPtr session, [MarshalAs(UnmanagedType.LPUTF8Str)] string nodeId, double x, double y);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_undo(IntPtr session);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_redo(IntPtr session);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_render_svg(IntPtr session);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern void cl_free_string(IntPtr ptr);
    }

    public class Program
    {
        public static void Main()
        {
            string graph = "{\"schemaVersion\":\"1.0\",\"options\":{\"direction\":\"LR\"},\"nodes\":[{\"id\":\"a\",\"label\":\"Start\",\"width\":120,\"height\":60},{\"id\":\"b\",\"label\":\"DB\",\"width\":120,\"height\":60}],\"edges\":[{\"id\":\"e1\",\"source\":\"a\",\"target\":\"b\"}]}";
            IntPtr sess = CleanLayoutNative.cl_session_create(graph);
            ClEventCallback onEvent = (code, jsonPtr, _) =>
                Console.WriteLine($"[C# Event code={code}] {Marshal.PtrToStringUTF8(jsonPtr)}");
            try
            {
                CleanLayoutNative.cl_session_set_event_callback(sess, onEvent, IntPtr.Zero);
                CleanLayoutNative.cl_session_set_property(sess, "node", "a", "shape", "diamond");
                CleanLayoutNative.cl_session_set_property(sess, "node", "b", "shape", "cylinder");
                CleanLayoutNative.cl_session_set_property(sess, "edge", "e1", "arrowEnd", "crowsFoot");
                CleanLayoutNative.cl_session_move_node(sess, "a", 50.0, 80.0);
                CleanLayoutNative.cl_session_undo(sess);
                CleanLayoutNative.cl_session_redo(sess);
                IntPtr svg = CleanLayoutNative.cl_session_render_svg(sess);
                Console.WriteLine($"CleanLayout .NET v{Marshal.PtrToStringUTF8(CleanLayoutNative.cl_api_version())} SVG chars: {Marshal.PtrToStringUTF8(svg)?.Length}");
                CleanLayoutNative.cl_free_string(svg);
            }
            finally
            {
                CleanLayoutNative.cl_session_set_event_callback(sess, null, IntPtr.Zero);
                CleanLayoutNative.cl_session_destroy(sess);
                GC.KeepAlive(onEvent);
            }
        }
    }
}
