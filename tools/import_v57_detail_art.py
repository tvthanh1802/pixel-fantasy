"""Import original generated detail and furniture sheets into existing sprite footprints."""
from pathlib import Path
from PIL import Image
import json, hashlib, sys
root=Path(__file__).resolve().parents[1]
palette=[tuple(bytes.fromhex(c[1:])) for c in json.loads((root/"docs/art/PALETTE_BRIGHT_COZY.json").read_text())]
world="assets/sprites/world_overhaul/"
cottage="assets/sprites/environment/cottage/"
specs=[
(180,[(world+"bush",(0,0,500,440)),(world+"flowers",(520,0,1000,440)),(world+"rock",(1030,55,1536,435)),(world+"sapling",(0,445,415,1000)),("assets/sprites/environment/living_world/fence",(420,600,985,980)),(world+"lush_planter",(1000,530,1536,985))]),
(235,[(cottage+"bed",(65,25,465,500)),(cottage+"design_desk",(540,50,1000,500)),(cottage+"bookshelf",(1070,0,1490,500)),(cottage+"herb_pot",(80,530,460,985)),(cottage+"amber_lantern",(615,530,935,985)),(cottage+"window",(1060,525,1490,985))])]
def nearest(rgb):return min(palette,key=lambda c:sum((a-b)**2 for a,b in zip(c,rgb)))
manifest=[]
for source,(threshold,spec) in zip(map(Path,sys.argv[1:]),specs):
 atlas=Image.open(source).convert("RGBA")
 assert atlas.size==(1536,1024)
 for path,crop in spec:
  target=root/(path+".png")
  old=Image.open(target).convert("RGBA")
  box=old.getbbox(); w,h=box[2]-box[0],box[3]-box[1]
  im=atlas.crop(crop); im.putalpha(im.getchannel("A").point(lambda a:255 if a>=threshold else 0)); im=im.crop(im.getbbox())
  scale=min(w/im.width,h/im.height); im=im.resize((round(im.width*scale),round(im.height*scale)),Image.Resampling.NEAREST)
  im.putdata([(*nearest(p[:3]),255) if p[3] else (0,0,0,0) for p in im.getdata()])
  result=Image.new("RGBA",old.size); result.paste(im,(round((box[0]+box[2]-im.width)/2),box[3]-im.height))
  result.save(target); manifest.append(dict(path=path+".png",canvas=old.size,legacy_bounds=box,new_bounds=result.getbbox(),source_sha256=hashlib.sha256(source.read_bytes()).hexdigest(),crop=crop,alpha_threshold=threshold))
(root/"docs/art/V57_DETAIL_ART.json").write_text(json.dumps(manifest,indent=2)+"\n")
