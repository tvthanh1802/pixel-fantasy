#!/usr/bin/env python3
"""Local owner acceptance, no upload, no automatic release approval."""
import argparse
import csv
import json
import os
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "builds/owner-qa"

def run(name, argv):
    OUT.mkdir(parents=True, exist_ok=True)
    with (OUT / (name + ".log")).open("w", encoding="utf-8") as log:
        result = subprocess.run(argv, cwd=ROOT, stdout=log, stderr=subprocess.STDOUT)
    print(f"{name}: exit {result.returncode}; {OUT / (name + '.log')}")
    if result.returncode:
        raise SystemExit(result.returncode)

def python(script, *args):
    return [sys.executable, str(ROOT / "tools" / script), *map(str, args)]

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--godot", required=True, type=Path)
    p.add_argument("stage", choices=["technical", "render", "migration", "checklist", "play"])
    p.add_argument("--copy", type=Path)
    p.add_argument("--integrated", action="store_true")
    p.add_argument("--version", choices=["V4", "V5", "V6", "V7"])
    a = p.parse_args()
    godot = str(a.godot.resolve())
    OUT.mkdir(parents=True, exist_ok=True)
    if a.stage == "technical":
        run("build", ["dotnet", "build", "-warnaserror"])
        for n in (1, 2):
            run(f"import-{n}", [godot, "--headless", "--path", str(ROOT), "--editor", "--import"])
        if any(line.lstrip().startswith(("ERROR:", "SCRIPT ERROR:")) for line in (OUT/"import-2.log").read_text(errors="replace").splitlines()):
            raise SystemExit("Second import contains engine errors")
        run("assets", python("qa_assets.py"))
        run("architecture", python("qa_architecture.py"))
        run("inventory", python("qa_beta_evidence.py", "inventory", "--output", "builds/qa/beta-inventory.json"))
        run("evidence-tests", python("test_beta_evidence.py"))
        run("regression-plan", python("qa_run.py", "--plan", *(["--integrated"] if a.integrated else [])))
        run("regression", python("qa_run.py", "--godot", godot, "--jobs", "1", *(["--integrated"] if a.integrated else [])))
        run("package", python("qa_package.py", "--godot", godot))
        full = subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip()
        archive = ROOT / "builds/packages" / f"PixelFantasy-qa-{full[:12]}-windows-x64.zip"
        run("gate", python("qa_release_gate.py", "--summary", "builds/qa/summary.json", "--architecture", "builds/qa/architecture.json", "--assets", "builds/qa/assets.json", "--beta-inventory", "builds/qa/beta-inventory.json", "--package", archive))
    elif a.stage == "render":
        run("render", python("qa_render.py", "--godot", godot, "--output", "builds/owner-qa/render"))
    elif a.stage == "migration":
        if not a.copy or not a.version:
            p.error("migration requires --copy and --version")
        run(a.version+"-inspect", python("qa_beta_evidence.py", "inspect-copy", a.copy.resolve()))
        run(a.version+"-migration", [godot, "--headless", "--path", str(ROOT), "res://tests/qa_real_save_probe.tscn", "--", str(a.copy.resolve())])
    elif a.stage == "play":
        # Godot user data isolation by explicit custom user directory through command line environment.
        data = OUT / "play-profile"
        data.mkdir(exist_ok=True)
        env = dict(os.environ, APPDATA=str(data), XDG_DATA_HOME=str(data))
        with (OUT/"play.log").open("w", encoding="utf-8") as log:
            code = subprocess.run([godot, "--path", str(ROOT), "--", "--qa-telemetry"], cwd=ROOT, env=env, stdout=log, stderr=subprocess.STDOUT).returncode
        print("Play session exit:", code)
        raise SystemExit(code)
    else:
        inventory = json.loads((ROOT/"builds/qa/beta-inventory.json").read_text())
        path = OUT/"asset-review.csv"
        if path.exists():
            raise SystemExit("Existing review preserved; rename it before regenerating.")
        with path.open("w", newline="", encoding="utf-8-sig") as f:
            writer = csv.writer(f)
            writer.writerow(["path","classification","sha256","source_candidates","source_confirmed","license","rights_confirmed","palette","pivot","runtime_visual","decision","notes"])
            for item in inventory["assets"]:
                writer.writerow([item["path"],item["classification"],item["sha256"],"; ".join(item.get("provenance_candidates",[])), "", "", "", "", "", "", "PENDING", ""])
        print(path)

if __name__ == "__main__":
    main()
