Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanCharts
    Module CleanChartsNative
        <DllImport("cleancharts_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleancharts_render_svg(<MarshalAs(UnmanagedType.LPUTF8Str)> ByVal specJson As String) As IntPtr
        End Function
        <DllImport("cleancharts_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Sub cleancharts_free_string(ByVal ptr As IntPtr)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim spec As String = "{""type"":""waterfall"",""title"":""EBITDA Bridge"",""theme"":""ibcs"",""data"":[{""label"":""Q3"",""value"":420,""kind"":""total""},{""label"":""Growth"",""value"":95},{""label"":""Q4"",""value"":515,""kind"":""total""}]}"
            Dim p = CleanChartsNative.cleancharts_render_svg(spec)
            Try
                Console.WriteLine("VB.NET IBCS SVG length: " & Marshal.PtrToStringUTF8(p).Length)
            Finally
                CleanChartsNative.cleancharts_free_string(p)
            End Try
        End Sub
    End Module
End Namespace
