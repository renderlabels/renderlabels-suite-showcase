Imports System
Imports System.Runtime.InteropServices
Imports System.Text

Namespace RenderLabels.Examples.CleanXml
    Module CleanXmlNative
        <DllImport("cleanxml_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleanxml_xpath_json(ByVal xml As Byte(), ByVal xmlLen As UIntPtr, ByVal expr As Byte(), ByVal exprLen As UIntPtr, ByVal ver As Integer) As IntPtr
        End Function
        <DllImport("cleanxml_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Sub cleanxml_free_string(ByVal ptr As IntPtr)
        End Sub
    End Module

    Module Program
        Sub Main()
            Dim xml = Encoding.UTF8.GetBytes("<order id='ORD-2026'><item price='990.00'/></order>")
            Dim expr = Encoding.UTF8.GetBytes("//item/@price")
            Dim p = CleanXmlNative.cleanxml_xpath_json(xml, New UIntPtr(CUInt(xml.Length)), expr, New UIntPtr(CUInt(expr.Length)), 31)
            Try
                Console.WriteLine("VB.NET XPath 3.1: " & Marshal.PtrToStringUTF8(p))
            Finally
                CleanXmlNative.cleanxml_free_string(p)
            End Try
        End Sub
    End Module
End Namespace
