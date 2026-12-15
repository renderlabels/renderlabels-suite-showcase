Imports System
Imports System.Runtime.InteropServices
Imports System.Text

Namespace RenderLabels.Examples.RenderCode
    <StructLayout(LayoutKind.Sequential)>
    Public Structure RenderCodeOptions
        Public EcLevel As Byte
        Public QuietZone As Integer
        Public BarHeight As Integer
        Public RowHeight As UInteger
        Public Scale As UInteger
        Public TargetDpi As UInteger
        Public BearerBars As Byte
        Public Rectangular As Byte
        Public ShowText As Byte
    End Structure

    <StructLayout(LayoutKind.Sequential)>
    Public Structure RenderCodeBuffer
        Public Ptr As IntPtr
        Public Len As UIntPtr
        Public Width As UInteger
        Public Height As UInteger
        Public Stride As UInteger
        Public Status As Integer
    End Structure

    Module RenderCodeNative
        <DllImport("rendercode", CallingConvention:=CallingConvention.Cdecl)>
        Public Function rendercode_encode(ByVal symId As UInteger, ByVal data As Byte(), ByVal len As UIntPtr, ByRef opts As RenderCodeOptions) As IntPtr
        End Function
        <DllImport("rendercode", CallingConvention:=CallingConvention.Cdecl)>
        Public Function rendercode_render_svg(ByVal handle As IntPtr) As RenderCodeBuffer
        End Function
        <DllImport("rendercode", CallingConvention:=CallingConvention.Cdecl)>
        Public Sub rendercode_free_buffer(ByVal buf As RenderCodeBuffer)
        End Sub
        <DllImport("rendercode", CallingConvention:=CallingConvention.Cdecl)>
        Public Sub rendercode_free_handle(ByVal handle As IntPtr)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim data As Byte() = Encoding.UTF8.GetBytes("(01)04012345678901(10)LOT2026")
            Dim opts As New RenderCodeOptions With {.Scale = 4UI, .TargetDpi = 300UI, .QuietZone = -1, .RowHeight = 3UI}
            Dim h As IntPtr = RenderCodeNative.rendercode_encode(211UI, data, New UIntPtr(CUInt(data.Length)), opts)
            If h <> IntPtr.Zero Then
                Try
                    Dim svg = RenderCodeNative.rendercode_render_svg(h)
                    Console.WriteLine("VB.NET GS1 DataMatrix SVG bytes: " & svg.Len.ToString())
                    RenderCodeNative.rendercode_free_buffer(svg)
                Finally
                    RenderCodeNative.rendercode_free_handle(h)
                End Try
            End If
        End Sub
    End Module
End Namespace
