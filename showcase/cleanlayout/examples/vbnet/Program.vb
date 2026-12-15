Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanLayout
    <UnmanagedFunctionPointer(CallingConvention.Cdecl)>
    Public Delegate Sub ClEventCallback(ByVal eventCode As UInteger, ByVal eventJson As IntPtr, ByVal userData As IntPtr)

    Module CleanLayoutNative
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cl_api_version() As IntPtr
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cl_session_create(<MarshalAs(UnmanagedType.LPUTF8Str)> ByVal graphJson As String) As IntPtr
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Sub cl_session_destroy(ByVal session As IntPtr)
        End Sub
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cl_session_set_event_callback(ByVal session As IntPtr, ByVal cb As ClEventCallback, ByVal userData As IntPtr) As Integer
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cl_session_set_property(ByVal session As IntPtr, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal tt As String, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal tid As String, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal key As String, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal val As String) As Integer
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cl_session_move_node(ByVal session As IntPtr, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal nodeId As String, ByVal x As Double, ByVal y As Double) As Integer
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cl_session_render_svg(ByVal session As IntPtr) As IntPtr
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Sub cl_free_string(ByVal ptr As IntPtr)
        End Sub
    End Module

    Module Program
        Private Sub OnLayoutEvent(ByVal code As UInteger, ByVal jsonPtr As IntPtr, ByVal ud As IntPtr)
            Console.WriteLine("[VB.NET Event code=" & code & "] " & Marshal.PtrToStringUTF8(jsonPtr))
        End Sub

        Sub Main()
            Dim graph As String = "{""schemaVersion"":""1.0"",""options"":{""direction"":""LR""},""nodes"":[{""id"":""a"",""label"":""Start"",""width"":120,""height"":60},{""id"":""b"",""label"":""DB"",""width"":120,""height"":60}],""edges"":[{""id"":""e1"",""source"":""a"",""target"":""b""}]}"
            Dim sess As IntPtr = CleanLayoutNative.cl_session_create(graph)
            Dim cb As New ClEventCallback(AddressOf OnLayoutEvent)
            Try
                CleanLayoutNative.cl_session_set_event_callback(sess, cb, IntPtr.Zero)
                CleanLayoutNative.cl_session_set_property(sess, "node", "a", "shape", "diamond")
                CleanLayoutNative.cl_session_set_property(sess, "graph", "graph", "theme", "blueprint")
                CleanLayoutNative.cl_session_move_node(sess, "a", 40.0, 75.0)
                Dim svg = CleanLayoutNative.cl_session_render_svg(sess)
                Console.WriteLine("VB.NET CleanLayout v" & Marshal.PtrToStringUTF8(CleanLayoutNative.cl_api_version()) & " SVG chars: " & Marshal.PtrToStringUTF8(svg).Length)
                CleanLayoutNative.cl_free_string(svg)
            Finally
                CleanLayoutNative.cl_session_set_event_callback(sess, Nothing, IntPtr.Zero)
                CleanLayoutNative.cl_session_destroy(sess)
                GC.KeepAlive(cb)
            End Try
        End Sub
    End Module
End Namespace
