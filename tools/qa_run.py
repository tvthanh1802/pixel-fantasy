#!/usr/bin/env python3
"""Run isolated Godot .NET regression suites, enforcing a checked-in test floor."""
import argparse
from concurrent.futures import ThreadPoolExecutor
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile
import time
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
CASE = re.compile(r"\bTC-[\w-]+\s*:?\s+(PASS|FAIL)\b")
ERROR = re.compile(r"(?m)^\s*(?:ERROR|SCRIPT ERROR):")

def run_job(job, args, output, tmp, baseline):
    scene, flags = job
    label = scene.stem + ("_" + flags[0][2:] if flags else "")
    data = Path(tmp) / ("cold" if flags else label)
    data.mkdir(exist_ok=True)
    env = dict(os.environ, XDG_DATA_HOME=str(data), APPDATA=str(data))
    if args.integrated:
        env["PIXELFANTASY_QA_REQUIRE_V8"] = "1"
    start = time.monotonic()
    command = [args.godot, "--headless", "--path", str(ROOT), "res://tests/" + scene.name]
    if flags:
        command += ["--", *flags]
    try:
        proc = subprocess.run(command, env=env, cwd=ROOT, stdout=subprocess.PIPE,
                              stderr=subprocess.STDOUT, timeout=args.timeout)
        log = proc.stdout.decode("utf-8", errors="replace")
        code = proc.returncode
    except subprocess.TimeoutExpired as error:
        log = (error.stdout or b"").decode("utf-8", errors="replace") + "\nQA TIMEOUT\n"
        code = 124
    cases = CASE.findall(log) + re.findall(r"(?m)^V(?:73|75)-[^\r\n]+?[ \t]+(PASS|FAIL)[ \t]*\r?$", log)
    passed, failed = cases.count("PASS"), cases.count("FAIL")
    minimum = baseline.get(label, 1)
    ok = code == 0 and passed >= minimum and failed == 0 and not ERROR.search(log)
    (output / (label + ".log")).write_text(log, encoding="utf-8")
    result = dict(scene=label, exit_code=code, passed=passed, failed=failed,
                  minimum=minimum, engine_errors=len(ERROR.findall(log)), seconds=round(time.monotonic()-start, 2), ok=ok)
    print(f"{'PASS' if ok else 'FAIL'} {label}: {passed}/{minimum} minimum, {failed} failed, exit={code}", flush=True)
    return result

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--godot")
    parser.add_argument("--plan", action="store_true", help="List every suite and minimum without running Godot")
    parser.add_argument("--integrated", action="store_true", help="Require V8 cross-module contracts")
    parser.add_argument("--output", default="builds/qa")
    parser.add_argument("--timeout", type=int, default=180)
    parser.add_argument("--match", default="*")
    parser.add_argument("--jobs", type=int, choices=range(1, 5), default=1)
    args = parser.parse_args()
    output = (ROOT / args.output).resolve()
    output.mkdir(parents=True, exist_ok=True)
    baseline = json.loads((ROOT / "tools/qa_baseline.json").read_text())
    if args.integrated:
        baseline["qa_legacy_migration_test"] = max(baseline.get("qa_legacy_migration_test", 1), 33)
    scenes = sorted((ROOT / "tests").glob(args.match + "_test.tscn"))
    probe = ROOT / "tests/week08_cold_save_probe.tscn"
    if not scenes:
        parser.error("No tests matched")
    jobs = [(scene, []) for scene in scenes]
    if args.match == "*":
        names = {scene.stem for scene in scenes}
        if probe.exists():
            names.update({probe.stem+"_write", probe.stem+"_read"})
        missing = sorted(set(baseline)-names)
        if missing:
            parser.error("Missing baseline suites: " + ", ".join(missing))
    planned = jobs + ([(probe, ["--write"]), (probe, ["--read"])] if args.match == "*" and probe.exists() else [])
    plan = [{"scene": scene.stem + ("_" + flags[0][2:] if flags else ""),
             "minimum": baseline.get(scene.stem + ("_" + flags[0][2:] if flags else ""), 1),
             "failed": 0, "engine_errors": 0, "exit_code": 0}
            for scene, flags in planned]
    (output / "plan.json").write_text(json.dumps(plan, indent=2), encoding="utf-8")
    if args.plan:
        for item in plan:
            print(f"{item['scene']}: >= {item['minimum']} PASS, 0 FAIL, 0 errors, exit=0")
        return 0
    if not args.godot:
        parser.error("--godot required unless --plan")
    with tempfile.TemporaryDirectory(prefix="pixelfantasy-qa-") as tmp:
        with ThreadPoolExecutor(max_workers=args.jobs) as pool:
            results = list(pool.map(lambda job: run_job(job,args,output,tmp,baseline), jobs))
        # These two processes intentionally share only their isolated save directory.
        if args.match == "*" and probe.exists():
            for flag in ("--write", "--read"):
                results.append(run_job((probe,[flag]),args,output,tmp,baseline))
    (output / "summary.json").write_text(json.dumps(results, indent=2), encoding="utf-8")
    suite = ET.Element("testsuite", name="PixelFantasy", tests=str(len(results)),
                       failures=str(sum(not r["ok"] for r in results)))
    for result in results:
        case = ET.SubElement(suite,"testcase",name=result["scene"],time=str(result["seconds"]))
        if not result["ok"]:
            ET.SubElement(case,"failure",message=json.dumps(result))
    ET.ElementTree(suite).write(output/"junit.xml",encoding="utf-8",xml_declaration=True)
    print(f"{sum(r['ok'] for r in results)}/{len(results)} suites passed; {sum(r['passed'] for r in results)} checks passed")
    return 0 if all(r["ok"] for r in results) else 1

if __name__ == "__main__":
    raise SystemExit(main())
