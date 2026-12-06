#!/usr/bin/env python3
"""Verify regression evidence and Windows archive; never certify untested manual gates."""
import argparse
import hashlib
import json
from pathlib import Path, PurePosixPath
import struct
import zipfile

ROOT=Path(__file__).resolve().parents[1]

def verify_package(path):
    checks={}
    with zipfile.ZipFile(path) as z:
        names=z.namelist()
        files=set(names)
        checks["crc"]=z.testzip() is None
        checks["safe_paths"]=all(not PurePosixPath(n).is_absolute() and ".." not in PurePosixPath(n).parts and "\\" not in n and ":" not in n for n in names)
        checks["unique_names"]=len(names)==len({n.casefold() for n in names})
        checks["audio_provenance_notice"]="licenses/AUDIO-PROVENANCE.md" in files and z.read("licenses/AUDIO-PROVENANCE.md")== (ROOT/"THIRD_PARTY_AUDIO_LICENSES.md").read_bytes()
        checks["font_license_notice"]="licenses/Noto-LICENSE.txt" in files and z.read("licenses/Noto-LICENSE.txt")== (ROOT/"assets/fonts/NotoSans-LICENSE.txt").read_bytes()
        checks["required_files"]={"PixelFantasy.exe","PixelFantasy.pck"}.issubset(files)
        prefix="data_PixelFantasy_windows_x86_64/"
        checks["managed_runtime"]=all(prefix+n in files for n in ("PixelFantasy.dll","PixelFantasy.deps.json","PixelFantasy.runtimeconfig.json","GodotSharp.dll","coreclr.dll","hostfxr.dll","hostpolicy.dll"))
        checks["no_test_or_docs_entries"]=not any(n.startswith(("tests/","docs/")) for n in names)
        if "PixelFantasy.exe" in files:
            with z.open("PixelFantasy.exe") as exe:
                header=exe.read(64)
                if len(header)==64 and header[:2]==b"MZ":
                    offset=struct.unpack_from("<I",header,60)[0]
                    if 64<=offset<=65536:
                        exe.read(offset-64)
                        pe=exe.read(6)
                        checks["pe_x64"]=pe==b"PE\x00\x00\x64\x86"
        checks.setdefault("pe_x64",False)
        if "PixelFantasy.pck" in files:
            with z.open("PixelFantasy.pck") as pack:
                checks["godot_pck"]=pack.read(4)==b"GDPC"
        checks.setdefault("godot_pck",False)
    manifest=json.loads(path.with_suffix(".json").read_text())
    with path.open("rb") as stream:
        digest=hashlib.file_digest(stream,"sha256").hexdigest()
    checks["manifest"]=manifest.get("archive")==path.name and manifest.get("bytes")==path.stat().st_size and manifest.get("files")==len(names) and manifest.get("sha256")==digest
    return checks,manifest

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--summary",required=True)
    parser.add_argument("--architecture",required=True)
    parser.add_argument("--assets",required=True)
    parser.add_argument("--package",required=True)
    parser.add_argument("--beta-inventory", required=True)
    parser.add_argument("--require-certified", action="store_true", help="Block publication while manual gates remain unverified")
    parser.add_argument("--output",default="builds/qa-release/gate.json")
    args=parser.parse_args()
    baseline=json.loads((ROOT/"tools/qa_baseline.json").read_text())
    results=json.loads(Path(args.summary).read_text())
    assets=json.loads(Path(args.assets).read_text())
    architecture=json.loads(Path(args.architecture).read_text())
    inventory=json.loads(Path(args.beta_inventory).read_text())
    names=[r["scene"] for r in results]
    expected={p.stem for p in (ROOT/"tests").glob("*_test.tscn")}
    if (ROOT/"tests/week08_cold_save_probe.tscn").exists():
        expected.update(("week08_cold_save_probe_write","week08_cold_save_probe_read"))
    by_name={r["scene"]:r for r in results}
    checks={
        "unique_suites":len(names)==len(set(names)),
        "localization_no_duplicate_keys": inventory.get("localization_duplicate_keys")==[],
        "asset_inventory_present": bool(inventory.get("assets")),
        "all_baseline_suites":set(baseline).issubset(by_name),
        "all_discovered_suites":expected==set(names),
        "all_suites_pass":bool(results) and all(r["ok"] and r["exit_code"]==0 and r["failed"]==0 and r.get("engine_errors")==0 and r["passed"]>=baseline.get(r["scene"],1) for r in results),
        "architecture_audit":len(architecture.get("autoloads",[]))>0 and architecture.get("errors")==[],
        "asset_audit":assets.get("textures",0)>0 and assets.get("errors")==[],
    }
    try:
        package_checks,manifest=verify_package(Path(args.package))
    except (OSError, ValueError, KeyError, zipfile.BadZipFile) as exc:
        package_checks,manifest={"package_readable":False},{"error":str(exc)}
    checks.update(package_checks)
    checks["evidence_revision_match"]=bool(inventory.get("revision")) and manifest.get("revision")==inventory.get("revision")
    report=dict(technical_gate="PASS" if all(checks.values()) else "FAIL",
                release_certified=False,release_decision="BLOCKED" if not all(checks.values()) else "WAITING_MANUAL",checks=checks,suites=len(results),passed=sum(r["passed"] for r in results),
                package=manifest,manual_pending=["Rendered 720p/1080p/1440p/4K","Windows launch and play","Physical touch","GPU FPS/RAM/VRAM profiling","Visual art approval","Asset license approval","Physical gamepad","Real V4/V5/V6/V7 player save migration","60 FPS on target GPU at agreed settings","Two-hour continuous gameplay without crash or progression loss","3–5 hour demo playtest"])
    output=Path(args.output);output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(report,indent=2),encoding="utf-8")
    print(json.dumps(report,indent=2))
    return 0 if all(checks.values()) and not args.require_certified else 1

if __name__=="__main__":
    raise SystemExit(main())
