#!/usr/bin/env python3
"""Print deterministic JSON metadata for release artifacts."""

from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path


def digest(path: Path) -> str:
    value = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            value.update(chunk)
    return value.hexdigest()


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("artifacts", nargs="+")
    args = parser.parse_args()
    rows = []
    for raw in args.artifacts:
        path = Path(raw).resolve()
        if not path.is_file():
            parser.error(f"artifact not found: {raw}")
        rows.append({"file": path.name, "bytes": path.stat().st_size, "sha256": digest(path)})
    print(json.dumps(sorted(rows, key=lambda row: row["file"]), indent=2))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
