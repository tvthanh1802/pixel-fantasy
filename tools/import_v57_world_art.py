"""Prepare approved generated atlas for runtime; original footprints/pivots retained.
Usage: python tools/import_v57_world_art.py path/to/atlas.png
"""
from pathlib import Path
from PIL import Image
import hashlib, json, sys
root=Path(__file__).resolve().parents[1]
out=root/"assets/sprites/world_overhaul"
source=Path(sys.argv[1])
atlas=Image.open(source).convert("RGBA")
assert atlas.size==(1536,1024)
palette=[tuple(bytes.fromhex(c[1:])) for c in json.loads((root/"docs/art/PALETTE_BRIGHT_COZY.json").read_text())]
spec={
"cottage":((42,20,520,490),(80,80),(1,7,79,79)),
"forge":((535,20,1030,490),(48,48),(3,1,45,47)),
"well":((1100,45,1480,490),(48,64),(1,8,47,59)),
"oak":((15,520,530,990),(64,64),(5,12,59,63)),
"pine":((585,520,950,990),(64,80),(1,6,63,79)),
"gate":((995,548,1525,978),(48,48),(7,7,42,40))}
def nearest(rgb):return min(palette,key=lambda c:sum((a-b)**2 for a,b in zip(c,rgb)))
manifest=[]
for name,(crop,size,box) in spec.items():
    im=atlas.crop(crop)
    im.putalpha(im.getchannel("A").point(lambda a:255 if a>=180 else 0))
    im=im.crop(im.getbbox())
    w,h=box[2]-box[0],box[3]-box[1]
    # Preserve generated proportions within the established visual footprint.
    scale=min(w/im.width,h/im.height)
    im=im.resize((round(im.width*scale),round(im.height*scale)),Image.Resampling.NEAREST)
    im.putdata([(*nearest(p[:3]),255) if p[3] else (0,0,0,0) for p in im.getdata()])
    result=Image.new("RGBA",size)
    result.paste(im,(round((box[0]+box[2]-im.width)/2),box[3]-im.height))
    result.save(out/(name+".png"))
    manifest.append(dict(asset=name,canvas=size,legacy_bounds=box,new_bounds=result.getbbox(),source_crop=crop))
pine=Image.open(out/"pine.png")
mapping={palette[0]:palette[6],palette[1]:palette[7],palette[2]:palette[3]}
pine.putdata([(*mapping.get(p[:3],p[:3]),p[3]) for p in pine.getdata()])
pine.save(out/"pine_moss.png")
manifest.append(dict(asset="pine_moss",canvas=pine.size,source="pine palette variant"))
(root/"docs/art/V57_GENERATED_WORLD_ART.json").write_text(json.dumps(dict(source_sha256=hashlib.sha256(source.read_bytes()).hexdigest(),source="OpenAI image generation; original PixelFantasy six-object sheet",assets=manifest),indent=2)+"\n")
