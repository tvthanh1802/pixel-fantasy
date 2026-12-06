"""Build scoped palette-normalized art from original project sprites; preserve center anchors."""
from pathlib import Path
from PIL import Image, ImageDraw
import json, random
ROOT=Path("assets/sprites")
OUT=ROOT/"world_overhaul"
OUT.mkdir(exist_ok=True)
PAL=[tuple(bytes.fromhex(c[1:])) for c in json.loads(Path("docs/art/PALETTE_BRIGHT_COZY.json").read_text())]
SOURCE={
"cottage":"environment/homestead/cottage","cottage_tier2":"environment/homestead/cottage_tier2",
"forge":"environment/greenhaven/forge","oak":"environment/greenhaven/ancient_oak",
"sapling":"environment/greenhaven/young_tree","bush":"environment/greenhaven/leafy_bush",
"rock":"environment/greenhaven/mossy_rock","well":"environment/greenhaven/village_well",
"flowers":"environment/greenhaven/wildflowers","aether_flowers":"environment/greenhaven/aether_flowers",
"water_trough_dry":"environment/greenhaven/water_trough_dry","water_trough_flowing":"environment/greenhaven/water_trough_flowing",
"planter":"environment/garden/planter","lush_planter":"aethercraft/lush_planter",
"pine":"greenwood/pine","channel":"greenwood/channel","channel_flowing":"aethercraft/channel_flowing",
"mushrooms":"greenwood/mushrooms","slime_idle":"greenwood/slime_idle","slime_squash":"greenwood/slime_squash",
"gate":"environment/mistwood/trail_gate",
"elara_front":"npc/elara/front","elara_side":"npc/elara/side","elara_back":"npc/elara/back",
"garrick":"npc/garrick/front","lyra":"npc/lyra/front"}
def nearest(px):
    return min(PAL,key=lambda c:sum((a-b)**2 for a,b in zip(c,px)))
def normalize(im):
    im=im.convert("RGBA")
    im.putdata([(*nearest(p[:3]),255) if p[3]>=180 else (0,0,0,0) for p in im.get_flattened_data()])
    result=Image.new("RGBA",tuple((n+15)//16*16 for n in im.size))
    result.paste(im,((result.width-im.width)//2,(result.height-im.height)//2))
    return result
for name,source in SOURCE.items():
    normalize(Image.open(ROOT/(source+".png"))).save(OUT/(name+".png"))
# New evergreen variant, same footprint and trunk as the internal pine.
pine=Image.open(OUT/"pine.png")
mapping={PAL[6]:PAL[0],PAL[7]:PAL[1],PAL[0]:PAL[6],PAL[1]:PAL[7]}
pine.putdata([(*mapping.get(p[:3],p[:3]),p[3]) for p in pine.get_flattened_data()])
pine.save(OUT/"pine_moss.png")
# Two dedicated 4x4 terrain atlases: retain atlas row semantics and collision layout.
for forest in (False,True):
    atlas=Image.new("RGB",(64,64))
    for row in range(4):
        for col in range(4):
            rng=random.Random(4700+row*10+col+100*forest)
            if row==0: base,shade,light=(PAL[7],PAL[0],PAL[2]) if forest else (PAL[2],PAL[1],PAL[4])
            elif row==1: base,shade,light=PAL[11],PAL[10],PAL[12]
            elif row==2: base,shade,light=PAL[25],PAL[24],PAL[26]
            else:
                base,shade,light=[(PAL[10],PAL[9],PAL[11]),(PAL[9],PAL[8],PAL[10]),(PAL[18],PAL[17],PAL[19]),(PAL[17],PAL[16],PAL[2])][col]
            tile=Image.new("RGB",(16,16),base);d=ImageDraw.Draw(tile)
            # Keep a matching base on the outer edge; subtle interior clusters.
            for _ in range(6 if row!=2 else 4):
                x,y=rng.randrange(2,13),rng.randrange(2,14)
                d.line((x,y,x+(2 if row==2 else 1),y),fill=light if rng.randrange(3)==0 else shade)
            atlas.paste(tile,(col*16,row*16))
    atlas.save(OUT/("terrain_woodland.png" if forest else "terrain_village.png"))
# A third distinct slime frame derived from the original, holding its foot baseline.
idle=Image.open(OUT/"slime_idle.png")
box=idle.getbbox(); patch=idle.crop(box); taller=patch.resize((patch.width-2,patch.height+2),Image.Resampling.NEAREST)
frame=Image.new("RGBA",(32,32));frame.paste(taller,((32-taller.width)//2,box[3]-taller.height));frame.save(OUT/"slime_rise.png")
manifest=[]
for p in sorted(OUT.glob("*.png")):
    im=Image.open(p).convert("RGBA")
    assert all(n%16==0 for n in im.size)
    assert all(a in (0,255) and (a==0 or (r,g,b) in PAL) for r,g,b,a in im.get_flattened_data())
    manifest.append({"path":str(p),"size":list(im.size),"pivot":"center; original visual center preserved","source":SOURCE.get(p.stem,"project original procedural variant"),"license":"project original; prior provenance retained","technical_checks_passed":True})
Path("docs/art/WORLD_OVERHAUL_MANIFEST.json").write_text(json.dumps(manifest,indent=2)+"\n")
print("PASS",len(manifest),"assets")
