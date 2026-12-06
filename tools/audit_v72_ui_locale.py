"""Report duplicate keys and unresolved literal T/F calls in UI source."""
from collections import Counter
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]
keys = Counter(re.findall(r'\["((?:[^"\\]|\\.)*)"\]\s*=', (ROOT / "scripts/systems/LocaleText.cs").read_text(encoding="utf-8")))
duplicates = [key for key, count in keys.items() if count > 1]
unresolved = []
for path in sorted((ROOT / "scripts/ui").rglob("*.cs")):
    for match in re.finditer(r'(?:\bL|\bLocaleText)\.(?:T|F)\("((?:[^"\\]|\\.)*)"\s*[,)]', path.read_text(encoding="utf-8")):
        key = match.group(1)
        if key and key not in keys:
            unresolved.append(f"{path.relative_to(ROOT)}: {key}")
print("Duplicate keys:", duplicates)
print("Unresolved literal keys:", *unresolved, sep="\n")
raise SystemExit(bool(duplicates or unresolved))
