#!/usr/bin/env python3
"""Run the manual render probe in isolated user data; retain screenshots and measurements."""
import argparse
import os
from pathlib import Path
import subprocess

ROOT=Path(__file__).resolve().parents[1]

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--godot",required=True)
    parser.add_argument("--output",default="builds/qa-render")
    args=parser.parse_args()
    output=(ROOT/args.output).resolve()
    output.mkdir(parents=True,exist_ok=True)
    data=output/"isolated-user-data"
    data.mkdir(exist_ok=True)
    env=dict(os.environ,XDG_DATA_HOME=str(data),APPDATA=str(data))
    with (output/"render.log").open("w",encoding="utf-8") as log:
        try:
            proc=subprocess.run([args.godot,"--path",str(ROOT),"res://tests/qa_render_probe.tscn"],env=env,cwd=ROOT,stdout=log,stderr=subprocess.STDOUT,timeout=300)
        except subprocess.TimeoutExpired:
            return 124
    print((output/"render.log").read_text(encoding="utf-8",errors="replace"))
    return proc.returncode

if __name__=="__main__":
    raise SystemExit(main())
