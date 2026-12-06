"""Original logo refinements; deterministic palette and matching portrait canvas."""
from pathlib import Path
from PIL import Image, ImageDraw
ROOT=Path(__file__).resolve().parents[1]
logo=ROOT/'assets/sprites/ui/pixelfantasy_logo_v41.png'
im=Image.open(logo).convert('RGBA')
d=ImageDraw.Draw(im)
# Small crystal facets and gold stars reinforce Aether identity; same dimensions.
d.polygon([(134,30),(138,35),(134,40),(130,35)],fill='#337378',outline='#FFF0D2')
d.polygon([(134,31),(134,39),(131,35)],fill='#75B7B7')
for x in (25,243):
    d.point((x,35),fill='#F6D889');d.point((x-1,35),fill='#D9B47C');d.point((x+1,35),fill='#D9B47C')
im.save(logo)
