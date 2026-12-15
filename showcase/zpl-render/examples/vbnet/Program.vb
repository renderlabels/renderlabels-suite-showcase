Imports System
Imports System.IO
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.Zpl
    Module ZplNative
        Private Const LibName As String = "ZPL-Render"

        <DllImport(LibName, CallingConvention:=CallingConvention.Cdecl)>
        Public Function rl_zpl_version() As IntPtr
        End Function

        <DllImport(LibName, CallingConvention:=CallingConvention.Cdecl)>
        Public Function rl_zpl_render_png(
            <MarshalAs(UnmanagedType.LPUTF8Str)> ByVal zpl As String,
            ByVal srcDpi As UInteger, ByVal dstDpi As UInteger,
            ByVal width As UInteger, ByVal height As UInteger,
            ByRef outPtr As IntPtr, ByRef outLen As UIntPtr) As Integer
        End Function

        <DllImport(LibName, CallingConvention:=CallingConvention.Cdecl)>
        Public Sub rl_zpl_free_bytes(ByVal ptr As IntPtr, ByVal len As UIntPtr)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim zpl As String = "^XA^FO40,40^A0N,40,40^FDVB.NET WAREHOUSE LABEL^FS^FO40,130^BY3^BCN,110,Y,N,N^FD003401234567890123^FS^XZ"
            Console.WriteLine("RenderLabels ZPL v" & Marshal.PtrToStringUTF8(ZplNative.rl_zpl_version()))
            Dim outPtr As IntPtr = IntPtr.Zero
            Dim outLen As UIntPtr = UIntPtr.Zero
            If ZplNative.rl_zpl_render_png(zpl, 203UI, 300UI, 812UI, 600UI, outPtr, outLen) = 0 Then
                Try
                    Dim buf(CInt(outLen) - 1) As Byte
                    Marshal.Copy(outPtr, buf, 0, buf.Length)
                    File.WriteAllBytes("vbnet_label.png", buf)
                    Console.WriteLine("Saved vbnet_label.png (" & buf.Length & " bytes)")
                Finally
                    ZplNative.rl_zpl_free_bytes(outPtr, outLen)
                End Try
            End If
        End Sub
    End Module
End Namespace
