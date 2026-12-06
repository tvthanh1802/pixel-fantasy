"""Convert the approved original AI05 source sheet to bounded native sprites.

Usage: python tools/import_v76_concept_props.py /path/to/source.png
The source is the nine-cell generated illustration displayed in AI05 chat.
The original PNG is never modified. Only new versioned resources are emitted.
"""
import hashlib
import json
import sys
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / "assets/sprites/environment/v76/polish"
PALETTE = [tuple(bytes.fromhex(c[1:])) for c in json.loads(
    (ROOT / "docs/art/PALETTE_BRIGHT_COZY.json").read_text())]
# name, native canvas, maximum visible bounds (exclusive), pivot, collision
SPECS = [
    ("forge_hearth", (48, 48), (3, 2, 45, 46), (24, 45), "36 x 12 furniture"),
    ("mill_grindstone", (48, 32), (2, 1, 46, 32), (24, 29), "26 x 12 station"),
    ("workshop_shelf", (32, 32), (2, 1, 30, 31), (16, 29), "26 x 10 shelf"),
    ("forge_anvil", (48, 32), (2, 3, 46, 31), (24, 29), "30 x 12 station"),
    ("bench", (32, 24), (3, 2, 29, 21), (16, 20), "30 x 14 placement, rotates"),
    ("flower_bed", (32, 24), (2, 2, 31, 21), (16, 20), "30 x 14 placement"),
    ("herb_bed", (32, 24), (2, 2, 31, 21), (16, 20), "30 x 14 placement"),
    ("fern_marker", (32, 32), (1, 1, 31, 31), (16, 28), "none; inspect-only landmark"),
    ("crystal_nook", (32, 32), (1, 1, 31, 31), (16, 28), "none; inspect-only landmark"),
]

def nearest(rgb):
    return min(PALETTE, key=lambda c: sum((a-b)**2 for a,b in zip(c,rgb)))

def main():
    source = Path(sys.argv[1])
    atlas = Image.open(source).convert("RGBA")
    if atlas.size != (1274, 1235):
        raise ValueError("Expected the reviewed 1274 x 1235 source sheet")
    crops = [(0,0,412,480),(412,0,850,480),(850,0,1274,480),
             (0,480,408,820),(408,480,850,820),(850,480,1274,820),
             (0,820,405,1235),(405,820,850,1235),(850,820,1274,1235)]
    if atlas.getchannel("A").getextrema()[0] > 0:
        raise ValueError("Source must supply transparent margins")
    ART.mkdir(parents=True, exist_ok=True)
    manifest = []
    for i, (name, size, bounds, pivot, collision) in enumerate(SPECS):
        crop = crops[i]
        im = atlas.crop(crop)
        im.putalpha(im.getchannel("A").point(lambda a:255 if a>=200 else 0))
        bbox = im.getbbox()
        if not bbox or bbox[0]==0 or bbox[1]==0 or bbox[2]==im.width or bbox[3]==im.height:
            raise ValueError(f"{name}: empty or touches cell edge, inspect atlas")
        im = im.crop(bbox)
        bx,by,ex,ey = bounds
        scale = min((ex-bx)/im.width,(ey-by)/im.height)
        im = im.resize((max(1,round(im.width*scale)),max(1,round(im.height*scale))),Image.Resampling.NEAREST)
        im.putdata([(*nearest(px[:3]),255) if px[3] else (0,0,0,0) for px in im.getdata()])
        result = Image.new("RGBA",size)
        result.paste(im,((bx+ex-im.width)//2,ey-im.height))
        path = ART/(name+".png")
        result.save(path)
        manifest.append(dict(path=str(path.relative_to(ROOT)),source="OpenAI image generation; original AI05 concept-prop source sheet",
                             license="Project-generated original; no third-party source",source_sha256=hashlib.sha256(source.read_bytes()).hexdigest(),
                             crop=list(crop),alpha_threshold=200,size=list(size),pivot=list(pivot),bounds=list(result.getbbox()),
                             collision=collision,palette="PALETTE_BRIGHT_COZY.json",animation="static"))
    # Seasonal cosmetics change only foliage palette indices, never alpha or geometry.
    seasonal = {
        "summer": {2: 1, 3: 2, 4: 3, 5: 4},
        "autumn": {2: 10, 3: 11, 4: 22, 5: 23},
        "winter": {2: 17, 3: 18, 4: 20, 5: 29, 22: 19, 23: 21},
    }
    for base in ("flower_bed", "herb_bed"):
        entry = next(a for a in manifest if a["path"].endswith("/"+base+".png"))
        original = Image.open(ROOT / entry["path"]).convert("RGBA")
        for season, remap in seasonal.items():
            mapping = {PALETTE[k]: PALETTE[v] for k,v in remap.items()}
            variant = original.copy()
            variant.putdata([(*mapping.get(px[:3],px[:3]),px[3]) for px in original.getdata()])
            path = ART/(base+"_"+season+".png")
            variant.save(path)
            manifest.append(dict(entry,path=str(path.relative_to(ROOT)),season=season,
                                 source="Palette variant of "+entry["path"]+"; tools/import_v76_concept_props.py"))
    path = ROOT/"docs/art/V76_WORLD_MANIFEST.json"
    old = json.loads(path.read_text())
    names = {a["path"] for a in manifest}
    path.write_text(json.dumps([a for a in old if a["path"] not in names]+manifest,indent=2)+"\n")

if __name__=="__main__":
    main()
