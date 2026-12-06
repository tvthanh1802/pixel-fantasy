#!/usr/bin/env python3
"""Audit changed PNGs by scoped palette; compare dimensions and visible bounding box."""
import argparse
import io
import json
import subprocess
from pathlib import Path
from PIL import Image
from art_style_audit import inspect

ROOT = Path(__file__).resolve().parents[1]

def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)

def bounds(image):
    return image.convert("RGBA").getchannel("A").getbbox()

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--base", required=True)
    p.add_argument("--output", default="builds/qa/art-delta.json")
    p.add_argument("--strict", action="store_true")
    args = p.parse_args()
    palettes = {kind: set(json.loads((ROOT / "docs/art" / file).read_text()))
                for kind, file in [("world", "PALETTE_BRIGHT_COZY.json"), ("ui", "bright_cozy_palette.json")]}
    palettes["appearance-mask"]={"#FF00FF","#FF0080","#00FFFF","#0080FF","#00FF80","#FF8000"}
    palettes["layer-map"]={"#0000FF","#00FF00","#00FFFF","#FFFF00","#FF0000"}
    paths = git("diff", "--name-only", "--diff-filter=AM", args.base, "HEAD", "--", "assets").decode().splitlines()
    rows = []
    for name in sorted(paths):
        if not name.lower().endswith(".png"):
            continue
        path = ROOT / name
        kind = "ui" if "/ui/" in name else "world"
        # Illustration is a distinct review scope, never silently certified.
        if name.endswith("_appearance_mask.png"):
            kind = "appearance-mask"
        elif name.endswith("_layer_map.png"):
            kind="layer-map"
        elif any(x in name.lower() for x in ("title", "background", "concept", "logo_v41", "character_preview_glade", "character_creator_backplate", "travelling_season_v58", "/portrait")):
            kind = "illustration"
        row = inspect(path, palettes.get(kind), 16 if kind in ("world","appearance-mask","layer-map") else None)
        row.update(path=name, scope=kind)
        with Image.open(path) as im:
            row["bounds"] = bounds(im)
        try:
            prior = git("show", f"{args.base}:{name}")
        except subprocess.CalledProcessError:
            prior = None
        if prior:
            with Image.open(io.BytesIO(prior)) as im:
                row["prior_size"] = list(im.size)
                row["prior_bounds"] = bounds(im)
            row["geometry_changed"] = (row["prior_size"] != [row["width"], row["height"]] or row["prior_bounds"] != row["bounds"])
        else:
            row["geometry_changed"] = None
        imp = path.with_suffix(".png.import")
        config = imp.read_text() if imp.exists() else ""
        row["lossless_no_mipmaps"] = "compress/mode=0" in config and "mipmaps/generate=false" in config
        row["flags"] = [label for label, condition in [
            ("palette", bool(row["outside_palette"])), ("partial-alpha", kind != "illustration" and row["partial_alpha_pixels"] > 0),
            ("grid", row["grid_aligned"] is False), ("empty", row["bounds"] is None),
            ("import-review", not row["lossless_no_mipmaps"]), ("geometry-review", row["geometry_changed"] is not False),
            ("illustration-review", kind == "illustration")] if condition]
        rows.append(row)
    report = {"base": git("rev-parse", args.base).decode().strip(), "head": git("rev-parse", "HEAD").decode().strip(),
              "assets": len(rows), "flagged": sum(bool(r["flags"]) for r in rows), "details": rows}
    output = ROOT / args.output
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(f"{len(rows)} changed PNGs; {report['flagged']} require review; {output}")
    return int(args.strict and (not rows or report["flagged"] > 0))

if __name__ == "__main__":
    raise SystemExit(main())
