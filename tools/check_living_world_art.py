"""Verify palette, binary alpha and 16px grid for authored AI05 sprites."""
from pathlib import Path
from PIL import Image, ImageColor
import json
palette = {ImageColor.getrgb(c) for c in json.loads(Path("docs/art/PALETTE_BRIGHT_COZY.json").read_text())}
files = sorted(Path("assets/sprites/environment/living_world").glob("*.png"))
assert files
for path in files:
    im = Image.open(path).convert("RGBA")
    assert all(n % 16 == 0 for n in im.size), path
    colors = set(im.get_flattened_data()) if hasattr(im, "get_flattened_data") else set(im.getdata())
    assert all(a in (0,255) and (a == 0 or (r,g,b) in palette) for r,g,b,a in colors), path
    print("PASS",path.name,im.size)
assert Image.open(files[0]).size == Image.open(files[1]).size
