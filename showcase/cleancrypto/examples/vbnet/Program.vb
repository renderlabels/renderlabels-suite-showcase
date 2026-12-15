Imports System
Imports System.Runtime.InteropServices

Namespace RenderLabels.Examples.CleanCrypto
    Module CleanCryptoNative
        <DllImport("cleancrypto_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleancrypto_mlkem768_keygen(ByVal pk As Byte(), ByVal pkLen As UIntPtr, ByVal sk As Byte(), ByVal skLen As UIntPtr) As Integer
        End Function
        <DllImport("cleancrypto_ffi", CallingConvention:=CallingConvention.Cdecl)>
        Public Function cleancrypto_mlkem768_encapsulate(ByVal pk As Byte(), ByVal pkLen As UIntPtr, ByVal ct As Byte(), ByVal ctLen As UIntPtr, ByVal ss As Byte(), ByVal ssLen As UIntPtr) As Integer
        End Function
    End Module

    Module Program
        Sub Main()
            Dim pk(1183) As Byte, sk(2399) As Byte, ct(1087) As Byte, ss(31) As Byte
            Dim rc1 = CleanCryptoNative.cleancrypto_mlkem768_keygen(pk, New UIntPtr(1184UI), sk, New UIntPtr(2400UI))
            Dim rc2 = CleanCryptoNative.cleancrypto_mlkem768_encapsulate(pk, New UIntPtr(1184UI), ct, New UIntPtr(1088UI), ss, New UIntPtr(32UI))
            Console.WriteLine("VB.NET FIPS 203 ML-KEM-768 rc=" & rc1 & "/" & rc2)
        End Sub
    End Module
End Namespace
