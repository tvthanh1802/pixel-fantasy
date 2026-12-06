#!/usr/bin/env python3
"""Audit PNG dimensions, duplicate content and unresolved Godot resource references."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
from PIL import Image, ImageFont

ROOT=Path(__file__).resolve().parents[1]

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output",default="builds/qa/assets.json")
    args=parser.parse_args()
    textures=[]
    hashes={}
    errors=[]
    for path in sorted((ROOT/"assets").rglob("*.png")):
        data=path.read_bytes()
        name=path.relative_to(ROOT).as_posix()
        if len(data)<33 or data[:8]!=b"\x89PNG\r\n\x1a\n" or data[12:16]!=b"IHDR":
            errors.append("Invalid PNG: "+name)
            continue
        w,h=struct.unpack(">II",data[16:24])
        try:
            with Image.open(path) as im:
                im.verify()
            with Image.open(path) as im:
                im.load()
        except (OSError, ValueError, SyntaxError) as exc:
            errors.append(f"Undecodable PNG: {name}: {exc}")
        if not w or not h or max(w,h)>4096:
            errors.append("Texture dimensions outside budget: "+name)
        textures.append(dict(path=name,width=w,height=h,rgba_bytes=w*h*4,file_bytes=len(data)))
        hashes.setdefault(hashlib.sha256(data).hexdigest(),[]).append(name)
    for directory in ("scenes","resources"):
        for path in sorted((ROOT/directory).rglob("*")):
            if path.suffix not in (".tscn",".tres"):
                continue
            for resource in re.findall(r'path="res://([^"]+)"',path.read_text(encoding="utf-8")):
                if not (ROOT/resource).is_file():
                    errors.append(f"Missing resource: {resource} referenced by {path.relative_to(ROOT)}")
    # Also audit literal C# asset references, not just scene and resource declarations.
    literal_refs=set()
    for path in sorted((ROOT/"scripts").rglob("*.cs")):
        for resource in re.findall(r'"res://(assets/[^"\n{}]+\.(?:png|svg|ttf|ogg|wav|mp3))"',path.read_text(encoding="utf-8"),re.I):
            literal_refs.add(resource)
            if not (ROOT/resource).is_file():
                errors.append(f"Missing code asset: {resource} referenced by {path.relative_to(ROOT)}")
    fonts=[]
    for path in sorted((ROOT/"assets/fonts").glob("*.ttf")):
        try:
            ImageFont.truetype(str(path), 16)
            fonts.append(path.relative_to(ROOT).as_posix())
        except OSError as exc:
            errors.append(f"Invalid font: {path.name}: {exc}")
    if not fonts:
        errors.append("No readable TTF fonts")
    report=dict(literal_code_asset_refs=len(literal_refs),fonts=fonts,textures=len(textures),rgba_estimate_bytes=sum(t["rgba_bytes"] for t in textures),
                png_bytes=sum(t["file_bytes"] for t in textures),
                largest=sorted(textures,key=lambda t:t["rgba_bytes"],reverse=True)[:10],
                identical_groups=[v for v in hashes.values() if len(v)>1],errors=errors)
    output=ROOT/args.output
    output.parent.mkdir(parents=True,exist_ok=True)
    output.write_text(json.dumps(report,indent=2),encoding="utf-8")
    print(json.dumps(report,indent=2))
    return bool(errors)

if __name__=="__main__":
    raise SystemExit(main())
