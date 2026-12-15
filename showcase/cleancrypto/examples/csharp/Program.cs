using System;
using System.Runtime.InteropServices;

namespace RenderLabels.Examples.CleanCrypto
{
    public static class CleanCryptoNative
    {
        private const string Lib = "cleancrypto_ffi";
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancrypto_abi_version();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_mlkem768_keygen(byte[] pk, UIntPtr pkLen, byte[] sk, UIntPtr skLen);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_mlkem768_encapsulate(byte[] pk, UIntPtr pkLen, byte[] ct, UIntPtr ctLen, byte[] ss, UIntPtr ssLen);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_mlkem768_decapsulate(byte[] sk, UIntPtr skLen, byte[] ct, UIntPtr ctLen, byte[] ss, UIntPtr ssLen);
    }

    public class Program
    {
        public static void Main()
        {
            byte[] pk = new byte[1184], sk = new byte[2400], ct = new byte[1088], ss1 = new byte[32], ss2 = new byte[32];
            CleanCryptoNative.cleancrypto_mlkem768_keygen(pk, (UIntPtr)pk.Length, sk, (UIntPtr)sk.Length);
            CleanCryptoNative.cleancrypto_mlkem768_encapsulate(pk, (UIntPtr)pk.Length, ct, (UIntPtr)ct.Length, ss1, (UIntPtr)ss1.Length);
            CleanCryptoNative.cleancrypto_mlkem768_decapsulate(sk, (UIntPtr)sk.Length, ct, (UIntPtr)ct.Length, ss2, (UIntPtr)ss2.Length);
            Console.WriteLine($"CleanCrypto .NET ML-KEM-768 match: {Convert.ToHexString(ss1) == Convert.ToHexString(ss2)}");
        }
    }
}
