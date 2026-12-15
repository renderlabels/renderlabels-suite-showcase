Imports System
Imports System.IO
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanPdf
    <StructLayout(LayoutKind.Sequential)>
    Public Structure CleanPdfBuffer
        Public Data As IntPtr
        Public Len As UIntPtr
    End Structure

    Module CleanPdfNative
        <DllImport("cleanpdf_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanpdf_builder_new() As IntPtr
        End Function
        <DllImport("cleanpdf_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Sub cleanpdf_builder_free(ByVal b As IntPtr)
        End Sub
        <DllImport("cleanpdf_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanpdf_builder_add_page(ByVal b As IntPtr, ByVal w As Double, ByVal h As Double) As Integer
        End Function
        <DllImport("cleanpdf_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanpdf_builder_draw_text(ByVal b As IntPtr, ByVal page As Integer, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal font As String, ByVal size As Double, ByVal x As Double, ByVal y As Double, ByVal r As Double, ByVal g As Double, ByVal bl As Double, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal text As String) As Integer
        End Function
        <DllImport("cleanpdf_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanpdf_builder_build(ByVal b As IntPtr, ByVal compressed As Integer) As CleanPdfBuffer
        End Function
        <DllImport("cleanpdf_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Sub cleanpdf_free_buffer(ByVal buf As CleanPdfBuffer)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim b As IntPtr = CleanPdfNative.cleanpdf_builder_new()
            Try
                CleanPdfNative.cleanpdf_builder_add_page(b, 595.28, 841.89)
                CleanPdfNative.cleanpdf_builder_draw_text(b, 0, "Helvetica-Bold", 18.0, 50.0, 780.0, 0.1, 0.2, 0.4, "CleanPDF 1.0 VB.NET PDF 2.0")
                Dim buf = CleanPdfNative.cleanpdf_builder_build(b, 1)
                Dim bytes(CInt(buf.Len) - 1) As Byte
                Marshal.Copy(buf.Data, bytes, 0, bytes.Length)
                File.WriteAllBytes("vbnet_demo.pdf", bytes)
                CleanPdfNative.cleanpdf_free_buffer(buf)
                Console.WriteLine("Saved vbnet_demo.pdf (" & bytes.Length & " bytes)")
            Finally
                CleanPdfNative.cleanpdf_builder_free(b)
            End Try
        End Sub
    End Module
End Namespace
