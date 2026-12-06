#!/usr/bin/env python3
"""Export and verify a Windows x64 bundle using the configured Godot preset."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import shutil
import tempfile
import zipfile

ROOT = Path(__file__).resolve().parents[1]

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--godot", required=True)
    args = parser.parse_args()
    output = ROOT / "builds/packages"
    output.mkdir(parents=True, exist_ok=True)
    revision = subprocess.check_output(["git", "rev-parse", "--short", "HEAD"], cwd=ROOT, text=True).strip()
    archive = output / f"PixelFantasy-qa-{revision}-windows-x64.zip"
    with tempfile.TemporaryDirectory(prefix="pf-windows-", dir=output) as tmp:
        folder = Path(tmp)
        exe = folder / "PixelFantasy.exe"
        subprocess.run([args.godot, "--headless", "--path", str(ROOT),
                        "--export-release", "Windows Desktop", str(exe)], cwd=ROOT, check=True)
        notices=folder/"licenses"
        notices.mkdir(exist_ok=True)
        shutil.copy2(ROOT/"assets/fonts/NotoSans-LICENSE.txt",notices/"Noto-LICENSE.txt")
        shutil.copy2(ROOT/"THIRD_PARTY_AUDIO_LICENSES.md",notices/"AUDIO-PROVENANCE.md")
        files = sorted(p for p in folder.rglob("*") if p.is_file())
        if not exe.is_file() or not exe.with_suffix(".pck").is_file() or not any(p.name == "PixelFantasy.dll" for p in files):
            raise RuntimeError("Missing EXE, PCK or managed game DLL")
        with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as package:
            for item in files:
                package.write(item, item.relative_to(folder))
        with zipfile.ZipFile(archive) as package:
            if package.testzip() is not None:
                raise RuntimeError("Corrupt package")
        manifest = dict(revision=revision, archive=archive.name, files=len(files),
                        bytes=archive.stat().st_size, sha256=hashlib.file_digest(archive.open("rb"), "sha256").hexdigest())
        archive.with_suffix(".json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
        print(json.dumps(manifest, indent=2))

if __name__ == "__main__":
    main()
