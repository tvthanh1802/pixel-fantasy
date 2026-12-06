from PIL import Image,ImageDraw
from pathlib import Path
import random
r=random.Random(200)
for name,pal in {"farmstead":("#729b58","#c5a473","#4b9298"),"sunscar":("#d4aa64","#bd8452","#359198"),"lostcity":("#657b71","#918c82","#34454b")}.items():
 p=Path("assets/tilesets")/name;p.mkdir(parents=True,exist_ok=True)
 im=Image.new("RGB",(64,64));d=ImageDraw.Draw(im)
 for y in range(4):
  for x in range(4):
   l,t=x*16,y*16;c=pal[min(y,2)] if y<3 else pal[0];d.rectangle((l,t,l+15,t+15),fill=c)
   for k in range(15):
    a,b=l+r.randrange(16),t+r.randrange(16);v=tuple(int(c[i:i+2],16) for i in (1,3,5));delta=r.choice([-16,-9,9,15]);d.point((a,b),fill=tuple(max(0,min(255,n+delta)) for n in v))
   if y==2:d.line((l+2,t+5,l+9,t+5),fill="#8ac6b4" if name!="lostcity" else "#66757a")
   if name=="lostcity" and y==1:d.line((l,t+7,l+15,t+7),fill="#535e59");d.line((l+6,t,l+6,t+7),fill="#535e59")
 im.save(p/(name+"_terrain.png"))
 p=Path("resources/tilesets/mistwood_terrain.tres");Path("resources/tilesets/"+name+"_terrain.tres").write_text(p.read_text().replace("mistwood",name))
 s=Path("scenes/world/mistwood.tscn").read_text().replace("MistwoodWorld","FrontierWorld").replace("mistwood_terrain",name+"_terrain").replace('name="Mistwood"','name="'+name.title()+'"').replace("CameraBounds = Rect2i(0,0,768,448)",'CameraBounds = Rect2i(0,0,768,448)\nRegionId = "'+name+'"')
 Path("scenes/world/"+name+".tscn").write_text(s)
out=Path("assets/sprites/environment/awakening");out.mkdir(exist_ok=True)
def art(name,size,paint):
 im=Image.new("RGBA",size);d=ImageDraw.Draw(im);paint(d);im.save(out/(name+".png"))
def tent(d):
 d.ellipse((1,39,61,47),fill="#8b7147");d.polygon([(2,27),(14,5),(49,5),(62,27),(58,42),(7,42)],fill="#703c37",outline="#382b2d",width=2);d.polygon([(3,27),(14,5),(35,4),(30,27)],fill="#dc9457");d.polygon([(30,27),(35,5),(49,5),(62,27)],fill="#eed08a");d.rectangle((8,27,56,41),fill="#b45543");d.rectangle((23,28,41,41),fill="#392e31");d.line((15,6,8,42),fill="#f8df9a",width=2);d.line((49,6,56,42),fill="#f8df9a",width=2)
art("caravan",(64,48),tent)
def palm(d):
 d.ellipse((8,43,34,49),fill="#80673d");d.polygon([(18,46),(24,46),(25,12),(19,12)],fill="#926342",outline="#49382d");d.polygon([(23,14),(2,8),(0,19),(9,15),(22,20),(37,7),(42,12),(25,21),(41,25),(41,32),(23,23),(5,29),(5,23)],fill="#487a4c",outline="#2f5440",width=2)
art("palm",(44,50),palm)
def pillar(d):
 d.rectangle((3,37,28,41),fill="#414a45");d.rectangle((7,8,24,37),fill="#848d85",outline="#414a45",width=2);d.rectangle((4,4,29,11),fill="#b4b7a2",outline="#414a45");d.line((13,13,12,34),fill="#bdc1ad",width=2);d.rectangle((8,24,23,29),fill="#547957")
art("pillar",(32,44),pillar)
def guardian(d):
 d.ellipse((4,42,45,48),fill="#384c4a");d.rectangle((8,17,39,40),fill="#515b63",outline="#222f38",width=2);d.rounded_rectangle((13,2,34,22),radius=5,fill="#96a8a4",outline="#233940",width=2);d.rectangle((17,10,30,13),fill="#8de8de");d.polygon([(24,20),(31,29),(24,36),(17,29)],fill="#73e7dc",outline="#293b43");d.rectangle((4,22,11,37),fill="#879d96",outline="#2b3e45");d.rectangle((36,22,44,37),fill="#879d96",outline="#2b3e45")
art("guardian",(48,50),guardian)
def banner(d):
 d.rectangle((14,2,17,36),fill="#7f583b");d.rectangle((3,5,29,8),fill="#c9a66d");d.polygon([(4,8),(28,8),(28,27),(16,34),(4,27)],fill="#476f73",outline="#283f42",width=2);d.polygon([(16,11),(22,18),(16,25),(10,18)],fill="#e5cf85")
art("guild_banner",(32,38),banner)
p=Path("assets/sprites/crops/dunemint");p.mkdir(parents=True,exist_ok=True)
for n,h in [("sprout",5),("young",10),("mature",15)]:
 im=Image.new("RGBA",(16,16));d=ImageDraw.Draw(im)
 d.line((8,15,8,15-h),fill="#416343",width=2)
 for j in range(2,h,4):
  d.polygon([(8,15-j),(2,12-j),(3,16-j),(8,17-j)],fill="#5bad76",outline="#2d6559")
  d.polygon([(8,15-j),(14,12-j),(13,16-j),(8,17-j)],fill="#7bd49e",outline="#2d6559")
 if n=="mature":d.ellipse((6,0,10,4),fill="#e3dda2")
 im.save(p/(n+".png"))
(p/"mature.png").open("rb").close()
im=Image.open(p/"mature.png");im.save("assets/sprites/ui/inventory/dunemint.png")
im=Image.new("RGBA",(16,16));d=ImageDraw.Draw(im);d.ellipse((4,4,12,12),fill="#eac27c",outline="#6e5435",width=2);d.line((8,5,6,9),fill="#ffefae",width=2);im.save("assets/sprites/ui/inventory/dunemint_seed.png")
for suffix in ("","_seed"):
 s=Path("resources/items/jadeleaf"+suffix+".tres").read_text().replace("jadeleaf","dunemint").replace("Jadeleaf","Dunemint")
 Path("resources/items/dunemint"+suffix+".tres").write_text(s)
