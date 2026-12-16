"""CleanCrypto Quickstart — Real BSI TR-02102 policy check & SHA-256."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleancrypto import CryptoPolicySession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with CryptoPolicySession(lib_path) as cs:
        cs.set_profile("REGULATORY_BSI")
        assert cs.is_approved("SHA-256", "hash") is True
        assert cs.is_approved("MD5", "hash") is False
        digest = cs.sha256(b"RenderLabels").hex()
        assert len(digest) == 64
        print(f"PASS cleancrypto quickstart: sha256={digest[:16]}...")

if __name__ == "__main__":
    main()
