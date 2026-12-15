using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace RenderLabels.CleanCrypto;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int CleanCryptoEventCallback(ulong handle, uint eventType, IntPtr payloadJson, IntPtr userData);

internal static class NativeCrypto
{
    private const string Lib = "cleancrypto_ffi";
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern IntPtr cleancrypto_abi_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern ulong cleancrypto_session_new();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_session_close(ulong h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_session_set_event_callback(ulong h, CleanCryptoEventCallback? cb, IntPtr u);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_session_set_property(ulong h, [MarshalAs(UnmanagedType.LPUTF8Str)] string k, [MarshalAs(UnmanagedType.LPUTF8Str)] string v);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_session_check_policy(ulong h, [MarshalAs(UnmanagedType.LPUTF8Str)] string alg, [MarshalAs(UnmanagedType.LPUTF8Str)] string op);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] public static extern int cleancrypto_sha256(byte[] data, UIntPtr len, byte[] outBuf, UIntPtr outLen);
}

public sealed class CleanCryptoSession : IDisposable, INotifyPropertyChanged
{
    private ulong _h;
    private readonly CleanCryptoEventCallback _cb;
    private string _profile = "REGULATORY_BSI";
    private bool _audit = true;

    public static string EngineVersion => Marshal.PtrToStringUTF8(NativeCrypto.cleancrypto_abi_version()) ?? "";
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<string>? PolicyViolation;
    public event EventHandler<string>? AuditLogEmitted;

    public CleanCryptoSession()
    {
        _h = NativeCrypto.cleancrypto_session_new();
        _cb = OnEvent;
        NativeCrypto.cleancrypto_session_set_event_callback(_h, _cb, IntPtr.Zero);
    }

    public string PolicyProfile { get => _profile; set { _profile = value; NativeCrypto.cleancrypto_session_set_property(_h, "policy_profile", value); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PolicyProfile))); } }
    public bool AuditEnabled { get => _audit; set { _audit = value; NativeCrypto.cleancrypto_session_set_property(_h, "audit_enabled", value ? "true" : "false"); PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AuditEnabled))); } }

    public bool IsAlgorithmApproved(string algorithm, string operation = "sign") =>
        NativeCrypto.cleancrypto_session_check_policy(_h, algorithm, operation) == 1;

    public byte[] Sha256(byte[] data)
    {
        var hash = new byte[32];
        NativeCrypto.cleancrypto_sha256(data, (UIntPtr)data.Length, hash, (UIntPtr)32);
        return hash;
    }

    private int OnEvent(ulong h, uint ev, IntPtr ptr, IntPtr u)
    {
        string json = ptr == IntPtr.Zero ? "{}" : (Marshal.PtrToStringUTF8(ptr) ?? "{}");
        if (ev == 1) PolicyViolation?.Invoke(this, json);
        if (ev == 4) AuditLogEmitted?.Invoke(this, json);
        return 0;
    }

    public void Dispose() { if (_h != 0) { NativeCrypto.cleancrypto_session_set_event_callback(_h, null, IntPtr.Zero); NativeCrypto.cleancrypto_session_close(_h); _h = 0; } }
}
