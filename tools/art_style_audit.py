#!/usr/bin/env python3
"""Read-only pixel-art checks. Strict mode is intended for new, approved assets."""
import argparse
import json
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]

def inspect(path, palette=None, grid=None):
    with Image.open(path) as source:
        image = source.convert("RGBA")
    colors = set()
    partial = 0
    for r, g, b, a in (image.get_flattened_data() if hasattr(image, "get_flattened_data") else image.getdata()):
        if a:
            colors.add(f"#{r:02X}{g:02X}{b:02X}")
        if 0 < a < 255:
            partial += 1
    w, h = image.size
    outside = sorted(colors - palette) if palette is not None else None
    return dict(path=str(path), width=w, height=h, visible_colors=len(colors),
                partial_alpha_pixels=partial, outside_palette=outside,
                grid_aligned=(w % grid == 0 and h % grid == 0) if grid else None)

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("paths", nargs="*", type=Path, default=[ROOT / "assets/sprites"])
    parser.add_argument("--palette", type=Path, help="JSON array of approved #RRGGBB colors")
    parser.add_argument("--grid", type=int, help="Optional required grid for the selected assets")
    parser.add_argument("--strict", action="store_true", help="Fail on partial alpha, palette or grid violations")
    args = parser.parse_args()
    if args.grid is not None and args.grid <= 0:
        parser.error("--grid must be positive")
    if args.strict and not args.palette:
        parser.error("--strict requires an approved --palette")
    palette = None
    if args.palette:
        import re
        values = json.loads(args.palette.read_text())
        if not isinstance(values, list) or not all(isinstance(x, str) and re.fullmatch(r"#[0-9a-fA-F]{6}", x) for x in values):
            parser.error("palette must be a JSON array of #RRGGBB colors")
        palette = {x.upper() for x in values}
        if not 16 <= len(palette) <= 32:
            parser.error("approved palette must have 16–32 unique colors")
    paths = set()
    for path in args.paths:
        if path.is_dir():
            paths.update(path.rglob("*.png"))
        elif path.is_file() and path.suffix.lower() == ".png":
            paths.add(path)
        else:
            parser.error(f"not a PNG file or directory: {path}")
    if not paths:
        parser.error("no PNG files found")
    rows = [inspect(p, palette, args.grid) for p in sorted(paths)]
    failures = [r["path"] for r in rows if r["partial_alpha_pixels"] or r["outside_palette"] or r["grid_aligned"] is False]
    print(json.dumps({"palette_checked": palette is not None, "assets": len(rows),
                      "partial_alpha_assets": sum(bool(r["partial_alpha_pixels"]) for r in rows),
                      "over_32_color_assets": sum(r["visible_colors"] > 32 for r in rows),
                      "flagged_paths": failures, "details": rows}, indent=2))
    return int(args.strict and bool(failures))

if __name__ == "__main__":
    raise SystemExit(main())
