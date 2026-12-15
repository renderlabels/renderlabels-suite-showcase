Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanLayout
    Module CleanLayoutNative
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cl_api_version() As IntPtr
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cl_layout_svg(<MarshalAs(UnmanagedType.LPUTF8Str)> ByVal graphJson As String) As IntPtr
        End Function
        <DllImport("cleanlayout_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Sub cl_free_string(ByVal ptr As IntPtr)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim graph As String = "{""schemaVersion"":""1.0"",""options"":{""direction"":""LR""},""nodes"":[{""id"":""a"",""width"":120,""height"":60},{""id"":""b"",""width"":120,""height"":60}],""edges"":[{""id"":""e1"",""source"":""a"",""target"":""b""}]}"
            Dim p = CleanLayoutNative.cl_layout_svg(graph)
            Try
                Console.WriteLine("VB.NET CleanLayout v" & Marshal.PtrToStringUTF8(CleanLayoutNative.cl_api_version()) & " SVG bytes: " & Marshal.PtrToStringUTF8(p).Length)
            Finally
                CleanLayoutNative.cl_free_string(p)
            End Try
        End Sub
    End Module
End Namespace
