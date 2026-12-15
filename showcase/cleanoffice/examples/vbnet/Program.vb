Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanOffice
    <StructLayout(LayoutKind.Sequential)>
    Public Structure CoBytes
        Public Ptr As IntPtr
        Public Len As UIntPtr
        Public Cap As UIntPtr
        Public Status As Integer
    End Structure

    Module CleanOfficeNative
        <DllImport("cleanoffice_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanoffice_create_demo_docx() As CoBytes
        End Function
        <DllImport("cleanoffice_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanoffice_render_pdf(ByVal data As IntPtr, ByVal len As UIntPtr, ByVal profile As Integer) As CoBytes
        End Function
        <DllImport("cleanoffice_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Sub cleanoffice_free_bytes(ByVal buf As CoBytes)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim docx = CleanOfficeNative.cleanoffice_create_demo_docx()
            Dim pdfua = CleanOfficeNative.cleanoffice_render_pdf(docx.Ptr, docx.Len, 2)
            Console.WriteLine("VB.NET Tagged PDF/UA-1 bytes: " & pdfua.Len.ToString())
            CleanOfficeNative.cleanoffice_free_bytes(pdfua)
            CleanOfficeNative.cleanoffice_free_bytes(docx)
        End Sub
    End Module
End Namespace
