#!/usr/bin/env python3
"""Produce a read-only structural audit of a Godot 4 project."""

from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path


SECTIONS = {
    "tests": ("tests",),
    "ci": (".github/workflows", "scripts/ci"),
    "content": ("rules", "data", "content"),
    "addons": ("addons",),
    "docs": ("docs",),
    "exports": ("export_presets.cfg",),
}


def count_files(root: Path, paths: tuple[str, ...]) -> int:
    total = 0
    for relative in paths:
        target = root / relative
        if target.is_file():
            total += 1
        elif target.is_dir():
            total += sum(1 for path in target.rglob("*") if path.is_file())
    return total


def project_value(text: str, key: str) -> str | None:
    match = re.search(rf"^{re.escape(key)}=(.+)$", text, re.MULTILINE)
    return match.group(1).strip().strip('"') if match else None


def audit(root: Path) -> dict[str, object]:
    project_file = root / "project.godot"
    if not project_file.is_file():
        raise ValueError(f"project.godot not found under {root}")
    text = project_file.read_text(encoding="utf-8", errors="replace")
    scripts = list(root.rglob("*.gd"))
    absolute_path_hits = []
    path_pattern = re.compile(r"/(?:Users|home)/[^/\s]+/|[A-Za-z]:\\\\Users\\\\")
    for script in scripts:
        try:
            if path_pattern.search(script.read_text(encoding="utf-8", errors="ignore")):
                absolute_path_hits.append(str(script.relative_to(root)))
        except OSError:
            pass
    return {
        "project": str(root),
        "name": project_value(text, "config/name"),
        "main_scene": project_value(text, "run/main_scene"),
        "feature_tags": project_value(text, "config/features"),
        "gdscript_files": len(scripts),
        "scene_files": sum(1 for _ in root.rglob("*.tscn")),
        "json_files": sum(1 for _ in root.rglob("*.json")),
        "inventory": {name: count_files(root, paths) for name, paths in SECTIONS.items()},
        "license_present": any((root / name).is_file() for name in ("LICENSE", "LICENSE.md")),
        "gitignore_present": (root / ".gitignore").is_file(),
        "absolute_path_candidates": sorted(absolute_path_hits),
    }


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("project", nargs="?", default=".")
    parser.add_argument("--json", action="store_true", dest="as_json")
    args = parser.parse_args()
    try:
        report = audit(Path(args.project).expanduser().resolve())
    except (OSError, ValueError) as error:
        print(f"AUDIT_FAILED: {error}", file=sys.stderr)
        return 1
    if args.as_json:
        print(json.dumps(report, ensure_ascii=False, indent=2, sort_keys=True))
    else:
        print(f"Godot project: {report['name'] or '(unnamed)'}")
        print(f"Main scene: {report['main_scene'] or '(not configured)'}")
        print(f"GDScript: {report['gdscript_files']}  Scenes: {report['scene_files']}  JSON: {report['json_files']}")
        for name, count in report["inventory"].items():
            print(f"{name}: {count}")
        print(f"License: {'yes' if report['license_present'] else 'missing'}")
        print(f"Gitignore: {'yes' if report['gitignore_present'] else 'missing'}")
        hits = report["absolute_path_candidates"]
        print(f"Absolute path candidates: {len(hits)}")
        for path in hits:
            print(f"  - {path}")
        print("AUDIT_OK")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
