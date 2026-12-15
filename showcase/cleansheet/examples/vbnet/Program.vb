Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanSheet
    Module CleanSheetNative
        <DllImport("cleansheet_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleansheet_wb_new() As ULong
        End Function
        <DllImport("cleansheet_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleansheet_wb_set_cell(ByVal h As ULong, ByVal sheet As UInteger, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal a1 As String, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal val As String) As Integer
        End Function
        <DllImport("cleansheet_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleansheet_wb_recalc(ByVal h As ULong) As Integer
        End Function
        <DllImport("cleansheet_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleansheet_wb_get_cell(ByVal h As ULong, ByVal sheet As UInteger, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal a1 As String) As IntPtr
        End Function
        <DllImport("cleansheet_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleansheet_wb_close(ByVal h As ULong) As Integer
        End Function
        <DllImport("cleansheet_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Sub cleansheet_free_str(ByVal ptr As IntPtr)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim wb As ULong = CleanSheetNative.cleansheet_wb_new()
            Try
                CleanSheetNative.cleansheet_wb_set_cell(wb, 0UI, "B2", "420000")
                CleanSheetNative.cleansheet_wb_set_cell(wb, 0UI, "B3", "485000")
                CleanSheetNative.cleansheet_wb_set_cell(wb, 0UI, "B4", "=SUM(B2:B3)")
                CleanSheetNative.cleansheet_wb_recalc(wb)
                Dim res = CleanSheetNative.cleansheet_wb_get_cell(wb, 0UI, "B4")
                Console.WriteLine("VB.NET =SUM(B2:B3): " & Marshal.PtrToStringUTF8(res))
                CleanSheetNative.cleansheet_free_str(res)
            Finally
                CleanSheetNative.cleansheet_wb_close(wb)
            End Try
        End Sub
    End Module
End Namespace
