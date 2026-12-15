using System;
using System.Runtime.InteropServices;

namespace RenderLabels.CleanLayout
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void ClEventCallback(uint eventCode, IntPtr eventJson, IntPtr userData);

    /// <summary>
    /// Zero-dependency .NET 8 P/Invoke wrapper for CleanLayout 1.1 (Stateless + Stateful Session,
    /// Live Properties, Spatial Hit-Testing, Undo/Redo, GraphML/DOT &amp; Native Event Callbacks).
    /// </summary>
    public static class CleanLayoutNative
    {
        private const string LibName = "cleanlayout_ffi";

        public const uint CL_EVENT_LAYOUT_STARTED = 1;
        public const uint CL_EVENT_PHASE_PROGRESS = 2;
        public const uint CL_EVENT_NODE_MOVED = 3;
        public const uint CL_EVENT_VALIDATION_COMPLETED = 5;
        public const uint CL_EVENT_LAYOUT_COMMITTED = 6;
        public const uint CL_EVENT_PROPERTY_CHANGED = 7;
        public const uint CL_EVENT_HIT_TEST = 8;
        public const uint CL_EVENT_UNDO_REDO = 10;

        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_api_version();
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_layout_json([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_layout_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_validate_json([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_set_license_key([MarshalAs(UnmanagedType.LPUTF8Str)] string key);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern void cl_free_string(IntPtr ptr);

        // Stateful Session, Properties, Hit-Testing & Events
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_create([MarshalAs(UnmanagedType.LPUTF8Str)] string graphJson);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern void cl_session_destroy(IntPtr session);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_set_event_callback(IntPtr session, ClEventCallback? cb, IntPtr userData);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_set_property(IntPtr session, [MarshalAs(UnmanagedType.LPUTF8Str)] string targetType, [MarshalAs(UnmanagedType.LPUTF8Str)] string targetId, [MarshalAs(UnmanagedType.LPUTF8Str)] string key, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_get_property(IntPtr session, [MarshalAs(UnmanagedType.LPUTF8Str)] string targetType, [MarshalAs(UnmanagedType.LPUTF8Str)] string targetId, [MarshalAs(UnmanagedType.LPUTF8Str)] string key);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_move_node(IntPtr session, [MarshalAs(UnmanagedType.LPUTF8Str)] string nodeId, double x, double y);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_undo(IntPtr session);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern int cl_session_redo(IntPtr session);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cl_session_revision(IntPtr session);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_hit_test(IntPtr session, double x, double y, double tolerance);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_render_svg(IntPtr session);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_export_graphml(IntPtr session);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_export_dot(IntPtr session);
        [DllImport(LibName, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cl_session_drain_events_json(IntPtr session);

        public static string Consume(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero) return string.Empty;
            try { return Marshal.PtrToStringUTF8(ptr) ?? string.Empty; }
            finally { cl_free_string(ptr); }
        }
    }

    /// <summary>Idiomatic managed .NET Session with C# Event subscription, Properties &amp; Undo/Redo.</summary>
    public sealed class CleanLayoutSession : IDisposable
    {
        private IntPtr _handle;
        private readonly ClEventCallback _nativeCb; // pinned delegate reference for GC safety

        public event Action<uint, string>? OnEvent;

        public CleanLayoutSession(string graphJson)
        {
            _handle = CleanLayoutNative.cl_session_create(graphJson);
            if (_handle == IntPtr.Zero) throw new InvalidOperationException("Failed to create CleanLayout session.");
            _nativeCb = (code, jsonPtr, _) =>
            {
                string json = Marshal.PtrToStringUTF8(jsonPtr) ?? "{}";
                OnEvent?.Invoke(code, json);
            };
            CleanLayoutNative.cl_session_set_event_callback(_handle, _nativeCb, IntPtr.Zero);
        }

        public ulong Revision => CleanLayoutNative.cl_session_revision(_handle);
        public void SetProperty(string targetType, string targetId, string key, string value)
            => CleanLayoutNative.cl_session_set_property(_handle, targetType, targetId, key, value);
        public string GetProperty(string targetType, string targetId, string key)
            => CleanLayoutNative.Consume(CleanLayoutNative.cl_session_get_property(_handle, targetType, targetId, key));
        public void MoveNode(string nodeId, double x, double y)
            => CleanLayoutNative.cl_session_move_node(_handle, nodeId, x, y);
        public bool Undo() => CleanLayoutNative.cl_session_undo(_handle) == 0;
        public bool Redo() => CleanLayoutNative.cl_session_redo(_handle) == 0;
        public string HitTest(double x, double y, double tolerance = 6.0)
            => CleanLayoutNative.Consume(CleanLayoutNative.cl_session_hit_test(_handle, x, y, tolerance));
        public string RenderSvg() => CleanLayoutNative.Consume(CleanLayoutNative.cl_session_render_svg(_handle));
        public string ExportDot() => CleanLayoutNative.Consume(CleanLayoutNative.cl_session_export_dot(_handle));
        public string ExportGraphMl() => CleanLayoutNative.Consume(CleanLayoutNative.cl_session_export_graphml(_handle));

        public void Dispose()
        {
            if (_handle != IntPtr.Zero)
            {
                CleanLayoutNative.cl_session_set_event_callback(_handle, null, IntPtr.Zero);
                CleanLayoutNative.cl_session_destroy(_handle);
                _handle = IntPtr.Zero;
            }
        }
    }
}
