#!/usr/bin/env python3
"""Locate a usable Godot 4 executable without project-specific paths."""

from __future__ import annotations

import argparse
import os
import shutil
import subprocess
import sys
from pathlib import Path


def candidates() -> list[str]:
    values: list[str] = []
    if os.environ.get("GODOT_BIN"):
        values.append(os.environ["GODOT_BIN"])
    for name in ("godot", "godot4", "Godot"):
        found = shutil.which(name)
        if found:
            values.append(found)
    values.extend([
        "/Applications/Godot.app/Contents/MacOS/Godot",
        str(Path.home() / "Applications/Godot.app/Contents/MacOS/Godot"),
        str(Path.home() / "Desktop/Godot.app/Contents/MacOS/Godot"),
        r"C:\Program Files\Godot\Godot.exe",
        "/usr/local/bin/godot",
        "/opt/homebrew/bin/godot",
    ])
    return list(dict.fromkeys(values))


def version_of(path: str) -> str | None:
    executable = Path(path).expanduser()
    if not executable.is_file() or not os.access(executable, os.X_OK):
        return None
    try:
        result = subprocess.run(
            [str(executable), "--version"], capture_output=True, text=True, timeout=10
        )
    except (OSError, subprocess.TimeoutExpired):
        return None
    version = (result.stdout or result.stderr).strip()
    return version if result.returncode == 0 and version.startswith("4.") else None


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--all", action="store_true", help="Print every usable Godot 4 executable")
    args = parser.parse_args()
    found = [(path, version_of(path)) for path in candidates()]
    usable = [(path, version) for path, version in found if version]
    if not usable:
        print("No usable Godot 4 executable found. Set GODOT_BIN.", file=sys.stderr)
        return 1
    for path, version in usable if args.all else usable[:1]:
        print(f"{path}\t{version}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
