"""CleanCrypto Enterprise Scenario — BSI Policy Violation & Audit Event Verification."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "python"))
from cleancrypto import CryptoPolicySession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    violations, audits = [], []
    with CryptoPolicySession(lib_path) as cs:
        cs.on("policy_violation", lambda p: violations.append(p))
        cs.on("audit_event", lambda p: audits.append(p))
        cs.set_profile("REGULATORY_BSI")
        assert cs.is_approved("SHA-256", "hash") is True
        assert cs.is_approved("MD5", "hash") is False
        digest = cs.sha256(b"RenderLabels-Enterprise").hex()
        assert len(violations) >= 1 and len(audits) >= 1 and len(digest) == 64
        print(f"PASS cleancrypto enterprise: violations={len(violations)}, audits={len(audits)}, sha256={digest[:16]}...")

if __name__ == "__main__":
    main()
