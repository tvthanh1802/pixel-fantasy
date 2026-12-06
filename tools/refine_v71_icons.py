"""Normalize existing inventory glyph colors to the approved Bright Cozy UI palette.
Existing pixels, alpha and dimensions are preserved; no resize or global environment quantization.
"""
import json
from pathlib import Path
from PIL import Image,ImageDraw
ROOT=Path(__file__).resolve().parents[1]
colors=[tuple(bytes.fromhex(x[1:])) for x in json.loads((ROOT/'docs/art/bright_cozy_palette.json').read_text())]
for path in sorted((ROOT/'assets/sprites/ui/inventory').glob('*.png')):
    if path.stem.startswith('slot'):continue
    im=Image.open(path).convert('RGBA')
    changes={}
    for pixel in set(im.getdata()):
        if pixel[3]:
            rgb=min(colors,key=lambda c:sum((a-b)**2 for a,b in zip(c,pixel[:3])))
            changes[pixel]=(*rgb,255)
    data=[changes.get(p,p) for p in im.getdata()]
    if data!=list(im.getdata()):
        im.putdata(data);im.save(path)

# Dedicated 24px inventory art, rather than shrinking world props.
base=ROOT/'assets/sprites/ui/inventory'
im=Image.new("RGBA",(24,24));d=ImageDraw.Draw(im)
d.polygon([(12,2),(19,8),(17,18),(10,22),(4,14),(6,7)],fill="#386E88",outline="#2D5063")
d.polygon([(12,3),(16,8),(12,17),(7,12)],fill="#78C6DB",outline="#638899")
d.polygon([(12,3),(16,8),(12,9),(7,12)],fill="#E0F6FF")
d.polygon([(12,9),(17,9),(15,18),(10,21)],fill="#98DFDC")
d.point((13,5),fill="#FFF1C1");im.save(base/"aether_crystal.png")
im=Image.new("RGBA",(24,24));d=ImageDraw.Draw(im)
d.arc((7,1,16,10),180,360,fill="#8E5C36",width=2)
d.polygon([(7,6),(16,6),(19,10),(17,20),(6,20),(4,10)],fill="#503B2E",outline="#62432B")
d.rectangle((7,9,16,17),fill="#386E88",outline="#AF784B")
d.rectangle((9,10,14,16),fill="#98DFDC");d.rectangle((11,10,12,16),fill="#E0F6FF")
d.line((7,8,16,8),fill="#EBC56F",width=2);d.rectangle((5,18,18,21),fill="#8E5C36",outline="#503B2E")
im.save(base/"aether_lantern.png")
