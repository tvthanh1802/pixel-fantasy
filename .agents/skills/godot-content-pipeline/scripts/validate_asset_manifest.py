#!/usr/bin/env python3
"""Validate provenance fields and file hashes in a third-party asset manifest."""

from __future__ import annotations

import argparse
import hashlib
import json
import sys
from pathlib import Path


REQUIRED = {"name", "author", "source_url", "license", "retrieved", "purpose", "files", "sha256"}


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("manifest")
    parser.add_argument("--allow-license", action="append", default=[])
    args = parser.parse_args()
    manifest = Path(args.manifest).resolve()
    errors: list[str] = []
    try:
        payload = json.loads(manifest.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as error:
        print(f"ASSET_MANIFEST_INVALID: {error}", file=sys.stderr)
        return 1
    entries = payload.get("assets", []) if isinstance(payload, dict) else []
    if not isinstance(entries, list):
        errors.append("assets must be an array")
        entries = []
    allowed = set(args.allow_license)
    for index, entry in enumerate(entries):
        if not isinstance(entry, dict):
            errors.append(f"assets[{index}] must be an object")
            continue
        missing = sorted(REQUIRED - set(entry))
        if missing:
            errors.append(f"assets[{index}] missing: {', '.join(missing)}")
            continue
        if allowed and entry["license"] not in allowed:
            errors.append(f"assets[{index}] disallowed license: {entry['license']}")
        files = entry["files"] if isinstance(entry["files"], list) else []
        expected = entry["sha256"] if isinstance(entry["sha256"], dict) else {}
        for relative in files:
            path = manifest.parent / relative
            if not path.is_file():
                errors.append(f"assets[{index}] missing file: {relative}")
            elif expected.get(relative) != sha256(path):
                errors.append(f"assets[{index}] hash mismatch: {relative}")
    if errors:
        print("ASSET_MANIFEST_INVALID", file=sys.stderr)
        for error in errors:
            print(f"- {error}", file=sys.stderr)
        return 1
    print(f"ASSET_MANIFEST_OK: {len(entries)} entries")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
