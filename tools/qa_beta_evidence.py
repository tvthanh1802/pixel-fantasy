#!/usr/bin/env python3
"""Inventory local evidence; never write or disclose real player saves."""
import argparse
import hashlib
import json
import re
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
LIMIT = 65536

def inspect_save(path):
    # Only metadata; never print names, inventory, paths or raw payload.
    with path.open("rb") as stream:
        raw = stream.read(LIMIT + 1)
    size = path.stat().st_size
    schema = None
    valid_json = False
    if size <= LIMIT and len(raw) == size:
        try:
            value = json.loads(raw)
            if isinstance(value, dict):
                valid_json = True
                schema = value.get("Schema")
        except (ValueError, UnicodeError):
            pass
    return {"bytes": size, "within_budget": size <= LIMIT,
            "json_object": valid_json, "schema": schema if type(schema) is int else None,
            "sha256_prefix": hashlib.sha256(raw).hexdigest()[:12] if size <= LIMIT else None,
            "migration_verified": False}

def inventory():
    assets = []
    documents = {p.relative_to(ROOT).as_posix(): p.read_text(errors="replace")
                 for p in (ROOT/"docs").rglob("*")
                 if p.suffix in {".md", ".json", ".py"}}
    documents["THIRD_PARTY_AUDIO_LICENSES.md"] = (ROOT/"THIRD_PARTY_AUDIO_LICENSES.md").read_text()

    tracked = subprocess.check_output(["git", "ls-files", "-z", "--", "assets", "docs"], cwd=ROOT).decode().split("\0")
    extensions = {".png", ".svg", ".ttf", ".otf", ".ogg", ".wav", ".mp3", ".webp", ".jpg", ".jpeg", ".gif", ".bmp", ".tga", ".flac"}
    for relative in sorted(set(tracked) - {""}):
        p = ROOT / relative
        if p.suffix.lower() in extensions:
            classification = "runtime" if relative.startswith("assets/") else "reference"
            path = p.relative_to(ROOT).as_posix()
            refs = sorted(name for name, content in documents.items() if path in content or p.name in content)
            license_status = "pending_owner_review"
            if p.suffix.lower() == ".ttf" and p.name in {"NotoSans-Regular.ttf", "NotoSerif-Regular.ttf"}:
                refs.append("assets/fonts/NotoSans-LICENSE.txt")
                license_status = "OFL_notice_present_verify_font_identity"
            assets.append({"path": path, "classification": classification, "sha256": hashlib.sha256(p.read_bytes()).hexdigest(),
                           "provenance_candidates": refs, "license_status": license_status})
    source = (ROOT / "scripts/systems/LocaleText.cs").read_text()
    keys = re.findall(r'^\s*\["((?:\\.|[^"\\])*)"\]\s*=', source, re.M)
    duplicates = sorted({k for k in keys if keys.count(k) > 1})
    counts = {kind: {"files": sum(a["classification"] == kind for a in assets), "png": sum(a["classification"] == kind and a["path"].lower().endswith(".png") for a in assets)} for kind in ("runtime", "reference")}
    return {"counts": counts, "revision": subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip(),
            "assets": assets, "provenance_reviewed": False, "localization_duplicate_keys": duplicates}

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    sub = parser.add_subparsers(dest="command", required=True)
    inv = sub.add_parser("inventory")
    inv.add_argument("--output", required=True, type=Path)
    save = sub.add_parser("inspect-copy")
    save.add_argument("file", type=Path)
    args = parser.parse_args()
    if args.command == "inspect-copy":
        result = inspect_save(args.file)
        print(json.dumps(result, indent=2))
        return 0 if result["within_budget"] and result["json_object"] else 1
    report = inventory()
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, indent=2))
    print(f'{len(report["assets"])} assets; {len(report["localization_duplicate_keys"])} duplicate locale keys')
    return bool(report["localization_duplicate_keys"])

if __name__ == "__main__":
    raise SystemExit(main())
