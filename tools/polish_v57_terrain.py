"""Add coherent stone paving to village path cells, preserving atlas semantics."""
from pathlib import Path
from PIL import Image, ImageDraw
import json
root=Path(__file__).resolve().parents[1]
pal=[tuple(bytes.fromhex(c[1:])) for c in json.loads((root/"docs/art/PALETTE_BRIGHT_COZY.json").read_text())]
paths=[root/"assets/sprites/world_overhaul/terrain_village.png",*sorted((root/"assets/sprites/living_seasons").glob("terrain_village_*.png"))]
for path in paths:
 im=Image.open(path).convert("RGBA")
 for col in range(4):
  tile=Image.new("RGBA",(16,16),(*pal[17],255)); d=ImageDraw.Draw(tile)
  for y in range(0,16,4):
   for x in range(-4,16,8):
    x+=4 if (y//4)%2 else 0
    if x+6<0 or x>15: continue
    c=pal[18 if (col+x+y)%3 else 19]
    d.rectangle((x,y,x+6,y+2),fill=(*c,255))
    d.line((x,y,x+6,y),fill=(*pal[20],255))
  im.paste(tile,(col*16,16))
 im.save(path)
