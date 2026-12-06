#!/usr/bin/env python3
"""Run Godot .NET regression scenes with isolated saves and hard timeouts."""
import argparse
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile
import time

ROOT = Path(__file__).resolve().parents[1]
CASE = re.compile(r"\bTC-[\w-]+\s*:?\s+(PASS|FAIL)\b")

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--godot", required=True)
    parser.add_argument("--output", default="builds/qa")
    parser.add_argument("--timeout", type=int, default=180)
    parser.add_argument("--match", default="*")
    args = parser.parse_args()
    output = (ROOT / args.output).resolve()
    output.mkdir(parents=True, exist_ok=True)
    scenes = sorted((ROOT / "tests").glob(args.match + "_test.tscn"))
    probe = ROOT / "tests/week08_cold_save_probe.tscn"
    jobs = [(scene, []) for scene in scenes]
    if args.match == "*" and probe.exists():
        jobs.extend([(probe, ["--write"]), (probe, ["--read"])])
    if not jobs:
        parser.error("No tests matched")
    results = []
    with tempfile.TemporaryDirectory(prefix="pixelfantasy-qa-") as tmp:
        for scene, flags in jobs:
            label = scene.stem + ("_" + flags[0][2:] if flags else "")
            data = Path(tmp) / ("cold" if flags else label)
            data.mkdir(exist_ok=True)
            env = dict(os.environ, XDG_DATA_HOME=str(data), APPDATA=str(data))
            # Retain the normal engine cache/config; only user data is isolated.
            start = time.monotonic()
            try:
                command = [args.godot, "--headless", "--path", str(ROOT), "res://tests/" + scene.name]
                if flags:
                    command += ["--", *flags]
                proc = subprocess.run(command, env=env, cwd=ROOT, stdout=subprocess.PIPE,
                                      stderr=subprocess.STDOUT, timeout=args.timeout)
                log = proc.stdout.decode("utf-8", errors="replace")
                code = proc.returncode
            except subprocess.TimeoutExpired as error:
                log = (error.stdout or b"").decode("utf-8", errors="replace") + "\nQA TIMEOUT\n"
                code = 124
            cases = CASE.findall(log)
            passed, failed = cases.count("PASS"), cases.count("FAIL")
            ok = code == 0 and passed > 0 and failed == 0 and not re.search(r"(?m)^\s*(?:ERROR|SCRIPT ERROR):", log)
            (output / (label + ".log")).write_text(log, encoding="utf-8")
            results.append(dict(scene=label, exit_code=code, passed=passed, failed=failed,
                                seconds=round(time.monotonic()-start, 2), ok=ok))
            print(f"{'PASS' if ok else 'FAIL'} {label}: {passed} passed, {failed} failed, exit={code}", flush=True)
    (output / "summary.json").write_text(json.dumps(results, indent=2), encoding="utf-8")
    print(f"{sum(r['ok'] for r in results)}/{len(results)} suites passed; {sum(r['passed'] for r in results)} checks passed")
    return 0 if all(r["ok"] for r in results) else 1

if __name__ == "__main__":
    raise SystemExit(main())
