"""CleanCrypto Python OO SDK with BSI/NIST Policy Profiles & Native Audit Events (ctypes)."""
from __future__ import annotations
import ctypes, json, os, sys
from pathlib import Path
from typing import Any, Callable

CRYPTO_EVENT_CB = ctypes.CFUNCTYPE(ctypes.c_int, ctypes.c_uint64, ctypes.c_uint32, ctypes.c_char_p, ctypes.c_void_p)
_EVENTS = {1: "policy_violation", 2: "key_operation", 3: "property_changed", 4: "audit_event"}

def _load_lib(lib_path: str | None = None):
    if lib_path is None:
        root = Path(__file__).resolve().parents[2]
        cand = "cleancrypto_ffi.dll" if os.name == "nt" else "libcleancrypto_ffi.so"
        lib_path = str(root / "target" / "release" / cand)
    lib = ctypes.CDLL(lib_path)
    vp, cs, i32, u64, sz = ctypes.c_void_p, ctypes.c_char_p, ctypes.c_int, ctypes.c_uint64, ctypes.c_size_t
    lib.cleancrypto_abi_version.restype = cs
    lib.cleancrypto_session_new.restype = u64
    lib.cleancrypto_session_close.argtypes = [u64]
    lib.cleancrypto_session_close.restype = i32
    lib.cleancrypto_session_set_event_callback.argtypes = [u64, CRYPTO_EVENT_CB, vp]
    lib.cleancrypto_session_set_event_callback.restype = i32
    lib.cleancrypto_session_set_property.argtypes = [u64, cs, cs]
    lib.cleancrypto_session_set_property.restype = i32
    lib.cleancrypto_session_check_policy.argtypes = [u64, cs, cs]
    lib.cleancrypto_session_check_policy.restype = i32
    lib.cleancrypto_sha256.argtypes = [cs, sz, ctypes.c_char_p, sz]
    lib.cleancrypto_sha256.restype = i32
    return lib

class CryptoPolicySession:
    def __init__(self, lib_path: str | None = None):
        self._lib = _load_lib(lib_path)
        self._h = self._lib.cleancrypto_session_new()
        self._handlers: dict[str, list[Callable[[dict[str, Any]], Any]]] = {}
        self._cb_ref = CRYPTO_EVENT_CB(self._dispatch)
        self._lib.cleancrypto_session_set_event_callback(self._h, self._cb_ref, None)

    def _dispatch(self, _h: int, ev_type: int, payload_ptr: bytes, _ud: Any) -> int:
        ev = _EVENTS.get(ev_type, "")
        payload = json.loads(payload_ptr.decode("utf-8")) if payload_ptr else {}
        for cb in self._handlers.get(ev, []):
            cb(payload)
        return 0

    def on(self, event_name: str, cb: Callable[[dict[str, Any]], Any]) -> None:
        self._handlers.setdefault(event_name, []).append(cb)

    @property
    def version(self) -> str: return self._lib.cleancrypto_abi_version().decode("utf-8")

    def set_profile(self, profile: str) -> None:
        self._lib.cleancrypto_session_set_property(self._h, b"policy_profile", profile.encode())

    def is_approved(self, algorithm: str, operation: str = "hash") -> bool:
        return self._lib.cleancrypto_session_check_policy(self._h, algorithm.encode(), operation.encode()) == 1

    def sha256(self, data: bytes) -> bytes:
        out = ctypes.create_string_buffer(32)
        rc = self._lib.cleancrypto_sha256(data, len(data), out, 32)
        if rc != 0:
            raise RuntimeError(f"sha256 failed (rc={rc})")
        return out.raw

    def close(self) -> None:
        if self._h:
            self._lib.cleancrypto_session_close(self._h)
            self._h = 0

    def __enter__(self) -> "CryptoPolicySession": return self
    def __exit__(self, *args: Any) -> None: self.close()

if __name__ == "__main__":
    lib_arg = sys.argv[1] if len(sys.argv) > 1 else None
    violations: list[dict[str, Any]] = []
    audits: list[dict[str, Any]] = []
    with CryptoPolicySession(lib_arg) as cs:
        cs.on("policy_violation", lambda p: violations.append(p))
        cs.on("audit_event", lambda p: audits.append(p))
        cs.set_profile("REGULATORY_BSI")
        ok_sha256 = cs.is_approved("SHA-256", "hash")
        ok_md5 = cs.is_approved("MD5", "hash")
        digest = cs.sha256(b"RenderLabels").hex()
        assert ok_sha256 and not ok_md5
        assert len(violations) >= 1 and len(audits) >= 1 and len(digest) == 64
        print(f"CleanCrypto Python OO PASS (version={cs.version}, violations={len(violations)}, audits={len(audits)}, sha256={digest[:16]}...)")
