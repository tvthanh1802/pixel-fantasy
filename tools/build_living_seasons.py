"""Original PixelFantasy seasonal terrain and transparent decorative sprites."""
from pathlib import Path
from PIL import Image, ImageDraw
import json
root=Path("assets/sprites")
out=root/"living_seasons"
out.mkdir(exist_ok=True)
pal=[tuple(bytes.fromhex(c[1:])) for c in json.loads(Path("docs/art/PALETTE_BRIGHT_COZY.json").read_text())]
manifest=[]
def save(im,name,source,pivot="center"):
    assert set(im.getdata()) <= {(*c,255) for c in pal}|{(0,0,0,0)}
    im.save(out/(name+".png"))
    manifest.append(dict(path=str(out/(name+".png")),source=source,size=list(im.size),pivot=pivot,collision="none; terrain retains original TileSet polygons" if name.startswith("terrain") else "none; decorative overlay"))
for region in ("village","woodland"):
    source=root/"world_overhaul"/("terrain_"+region+".png")
    base=Image.open(source).convert("RGBA")
    for season,mapping in {
        "spring":{1:2,2:4,3:4,4:5},
        "summer":{4:3,5:4},
        "autumn":{0:1,1:10,2:11,3:12,4:14,5:15},
        "winter":{0:6,1:17,2:18,3:19,4:20,5:21}
    }.items():
        im=base.copy()
        for y in range(16): # only grass row, preserve path/water/farm atlas pixels
            for x in range(im.width):
                p=im.getpixel((x,y))
                if p[:3] in pal and p[3]==255:
                    i=pal.index(p[:3]); im.putpixel((x,y),(*pal[mapping.get(i,i)],255))
        save(im,f"terrain_{region}_{season}",str(source),"16x16 atlas cells")
def sprite(name,fn):
    im=Image.new("RGBA",(16,16)); d=ImageDraw.Draw(im)
    fn(d);save(im,name,"Original procedural PixelFantasy pixel art")
def rect(d,box,i): d.rectangle(box,fill=(*pal[i],255))
def line(d,pts,i): d.line(pts,fill=(*pal[i],255))
sprite("floor_rug",lambda d:(rect(d,(1,3,14,12),9),rect(d,(2,4,13,11),13),rect(d,(4,5,11,10),12),rect(d,(6,6,9,9),14),line(d,[(1,5),(1,10)],20),line(d,[(14,5),(14,10)],20)))
sprite("garden_petals",lambda d:(rect(d,(3,8,4,9),15),rect(d,(9,4,10,5),21),rect(d,(12,11,13,12),31),rect(d,(6,12,7,13),23)))
sprite("forest_moss",lambda d:(rect(d,(2,10,12,13),0),rect(d,(4,8,10,11),2),rect(d,(6,7,8,8),4),rect(d,(11,10,13,11),3)))
sprite("aether_mote",lambda d:(rect(d,(7,5,8,10),27),rect(d,(5,7,10,8),28),rect(d,(7,7,8,8),29)))
sprite("water_rain",lambda d:(line(d,[(5,6),(10,6)],28),line(d,[(3,8),(4,8)],27),line(d,[(11,8),(12,8)],27),line(d,[(5,10),(10,10)],28)))
Path("docs/art/LIVING_SEASONS_MANIFEST.json").write_text(json.dumps(manifest,indent=2)+"\n")
