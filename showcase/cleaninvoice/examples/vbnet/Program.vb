Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanInvoice
    <StructLayout(LayoutKind.Sequential)>
    Public Structure CleanInvoiceBuffer
        Public Data As IntPtr
        Public Len As UIntPtr
    End Structure

    Module CleanInvoiceNative
        <DllImport("cleaninvoice_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleaninvoice_validate_iban(<MarshalAs(UnmanagedType.LPUTF8Str)> ByVal iban As String) As Integer
        End Function
        <DllImport("cleaninvoice_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleaninvoice_preset_json(<MarshalAs(UnmanagedType.LPUTF8Str)> ByVal name As String) As CleanInvoiceBuffer
        End Function
        <DllImport("cleaninvoice_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleaninvoice_generate_zugferd_pdf(ByVal data As IntPtr, ByVal len As UIntPtr, <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal lang As String) As CleanInvoiceBuffer
        End Function
        <DllImport("cleaninvoice_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Sub cleaninvoice_free_buffer(ByVal buf As CleanInvoiceBuffer)
        End Sub
    End Module

    Module Program
        Sub Main()
            Console.WriteLine("VB.NET IBAN check: " & CleanInvoiceNative.cleaninvoice_validate_iban("DE89370400440532013000"))
            Dim preset = CleanInvoiceNative.cleaninvoice_preset_json("xrechnung_b2g")
            Dim pdf = CleanInvoiceNative.cleaninvoice_generate_zugferd_pdf(preset.Data, preset.Len, "de")
            Console.WriteLine("VB.NET ZUGFeRD PDF/A-3b bytes: " & pdf.Len.ToString())
            CleanInvoiceNative.cleaninvoice_free_buffer(pdf)
            CleanInvoiceNative.cleaninvoice_free_buffer(preset)
        End Sub
    End Module
End Namespace
