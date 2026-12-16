"""CleanXML Quickstart — Real XXE-safe XML parse & XPath 3.1 evaluation."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from cleanxml import XmlSession

def main():
    lib_path = sys.argv[1] if len(sys.argv) > 1 else None
    with XmlSession(lib_path) as xs:
        xs.load("<order><item id='1'>Widget</item></order>")
        xp = xs.xpath("//item/text()")
        assert "Widget" in xp
        print(f"PASS cleanxml quickstart: xpath={xp[:48]}")

if __name__ == "__main__":
    main()
