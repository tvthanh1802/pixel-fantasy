"""Import the approved original 3-building AI05 source sheet into native sprite assets."""
import hashlib
import json
import sys
from pathlib import Path
from PIL import Image
from import_v76_concept_props import ROOT, ART, nearest

def main():
    source = Path(sys.argv[1])
    atlas = Image.open(source).convert("RGBA")
    if atlas.size != (2172, 724) or atlas.getchannel("A").getextrema()[0] != 0:
        raise ValueError("Expected reviewed transparent civic buildings sheet")
    entries = []
    ART.mkdir(parents=True, exist_ok=True)
    for i, name in enumerate(("seed_study", "village_archive", "council_lodge")):
        crop=(724*i,0,724*(i+1),724)
        obj=atlas.crop(crop)
        obj.putalpha(obj.getchannel("A").point(lambda a:255 if a>=200 else 0))
        box=obj.getbbox()
        if not box or box[0]==0 or box[2]==obj.width:
            raise ValueError("Building is not isolated")
        obj=obj.crop(box)
        scale=min(46/obj.width,44/obj.height)
        obj=obj.resize((round(obj.width*scale),round(obj.height*scale)),Image.Resampling.NEAREST)
        obj.putdata([(*nearest(px[:3]),255) if px[3] else (0,0,0,0) for px in obj.getdata()])
        dst=Image.new("RGBA",(48,48))
        dst.paste(obj,((48-obj.width)//2,46-obj.height))
        path=ART/(name+".png");dst.save(path)
        entries.append(dict(path=str(path.relative_to(ROOT)),source="Original OpenAI image generation; AI05 civic building sheet",
                            license="Project-generated original; no third-party source",source_sha256=hashlib.sha256(source.read_bytes()).hexdigest(),
                            size=[48,48],bounds=list(dst.getbbox()),crop=list(crop),alpha_threshold=200,pivot=[24,46],
                            collision="34 x 14 at footprint (0,-5); doorway is separate interaction node",animation="static",
                            palette="PALETTE_BRIGHT_COZY.json"))
    file=ROOT/"docs/art/V76_WORLD_MANIFEST.json";old=json.loads(file.read_text())
    names={a["path"] for a in entries}
    file.write_text(json.dumps([a for a in old if a["path"] not in names]+entries,indent=2)+"\n")

if __name__=="__main__":
    main()
