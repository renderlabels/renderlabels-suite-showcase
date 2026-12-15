Imports System
Imports System.Runtime.InteropServices
Imports System.Text

Namespace RenderLabels.Examples.CleanEdi
    Module CleanEdiNative
        <DllImport("cleanedi_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleanedi_generate_contrl(ByVal data As Byte(), ByVal len As UIntPtr) As IntPtr
        End Function
        <DllImport("cleanedi_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Sub cleanedi_free_string(ByVal ptr As IntPtr)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim edi As Byte() = Encoding.UTF8.GetBytes("UNA:+.? 'UNB+UNOC:3+4012345000009:14+4098765000001:14+261215:1030+00000001'UNH+1+DESADV:D:96A:UN'UNT+2+1'UNZ+1+00000001'")
            Dim p As IntPtr = CleanEdiNative.cleanedi_generate_contrl(edi, New UIntPtr(CUInt(edi.Length)))
            Try
                Console.WriteLine("VB.NET CONTRL: " & Marshal.PtrToStringUTF8(p))
            Finally
                CleanEdiNative.cleanedi_free_string(p)
            End Try
        End Sub
    End Module
End Namespace
