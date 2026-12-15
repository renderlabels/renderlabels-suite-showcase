Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanSlides
    <StructLayout(LayoutKind.Sequential)>
    Public Structure CsBytes
        Public Ptr As IntPtr
        Public Len As UIntPtr
        Public Err As IntPtr
    End Structure

    Module CleanSlidesNative
        <DllImport("cleanslides_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanslides_create_demo_pptx() As CsBytes
        End Function
        <DllImport("cleanslides_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Function cleanslides_render_pdf(ByVal ptr As IntPtr, ByVal len As UIntPtr, ByVal profile As Integer, ByVal mode As Integer) As CsBytes
        End Function
        <DllImport("cleanslides_ffi", CallingConvention:=CallingConvention.Cdecl)> Public Sub cleanslides_free_bytes(ByVal b As CsBytes)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim pptx = CleanSlidesNative.cleanslides_create_demo_pptx()
            Dim pdf = CleanSlidesNative.cleanslides_render_pdf(pptx.Ptr, pptx.Len, 2, 3)
            Console.WriteLine("VB.NET PDF/UA-1 Handout bytes: " & pdf.Len.ToString())
            CleanSlidesNative.cleanslides_free_bytes(pdf)
            CleanSlidesNative.cleanslides_free_bytes(pptx)
        End Sub
    End Module
End Namespace
