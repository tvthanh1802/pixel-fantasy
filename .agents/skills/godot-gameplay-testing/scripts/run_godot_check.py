#!/usr/bin/env python3
"""Run a Godot headless check and enforce exit, log, and marker policies."""

from __future__ import annotations

import argparse
import os
import re
import subprocess
import sys
from pathlib import Path


DEFAULT_FATAL = [r"SCRIPT ERROR", r"Parse Error", r"ERROR:", r"WARNING:", r"Failed loading resource"]


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--godot", default=os.environ.get("GODOT_BIN", "godot"))
    parser.add_argument("--project", default=".")
    parser.add_argument("--marker")
    parser.add_argument("--fatal", action="append", default=[])
    parser.add_argument("--allow", action="append", default=[])
    parser.add_argument("--log")
    parser.add_argument("args", nargs=argparse.REMAINDER)
    ns = parser.parse_args()
    extra = ns.args[1:] if ns.args[:1] == ["--"] else ns.args
    command = [ns.godot, "--headless", "--path", str(Path(ns.project).resolve()), *extra]
    try:
        result = subprocess.run(command, capture_output=True, text=True)
    except OSError as error:
        print(f"GODOT_CHECK_FAILED: {error}", file=sys.stderr)
        return 1
    output = (result.stdout or "") + (result.stderr or "")
    print(output, end="")
    if ns.log:
        Path(ns.log).write_text(output, encoding="utf-8")
    if result.returncode != 0:
        print(f"GODOT_CHECK_FAILED: exit code {result.returncode}", file=sys.stderr)
        return 1
    allowed = [re.compile(pattern) for pattern in ns.allow]
    fatal = [re.compile(pattern) for pattern in [*DEFAULT_FATAL, *ns.fatal]]
    violations = [line for line in output.splitlines() if any(p.search(line) for p in fatal) and not any(p.search(line) for p in allowed)]
    if violations:
        print("GODOT_CHECK_FAILED: fatal output detected", file=sys.stderr)
        for line in violations[:20]:
            print(line, file=sys.stderr)
        return 1
    if ns.marker and ns.marker not in output:
        print(f"GODOT_CHECK_FAILED: missing marker {ns.marker}", file=sys.stderr)
        return 1
    print("GODOT_CHECK_OK")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
