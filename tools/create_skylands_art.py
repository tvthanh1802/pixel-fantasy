from pathlib import Path
from PIL import Image, ImageDraw
import random
r=random.Random(260)
for name,palette in {"aethervault":("#474e60","#736c83","#212b41"),"skylands":("#809b5b","#c1b28b","#719db7")}.items():
    p=Path("assets/tilesets")/name
    p.mkdir(parents=True,exist_ok=True)
    im=Image.new("RGB",(64,64));d=ImageDraw.Draw(im)
    for y in range(4):
        for x in range(4):
            l,t=x*16,y*16;c=palette[min(y,2)]
            d.rectangle((l,t,l+15,t+15),fill=c)
            rgb=tuple(int(c[i:i+2],16) for i in (1,3,5))
            for k in range(22):
                delta=r.choice([-13,-6,8,17]);d.point((l+r.randrange(16),t+r.randrange(16)),fill=tuple(max(0,min(255,n+delta)) for n in rgb))
            if y==2 and name=="skylands":
                d.ellipse((l+2,t+4,l+14,t+8),fill="#b6cddb")
            if y==1 and name=="aethervault":
                d.line((l,t+7,l+15,t+7),fill="#454655")
                d.line((l+6,t,l+6,t+7),fill="#454655")
    im.save(p/(name+"_terrain.png"))
    Path("resources/tilesets/"+name+"_terrain.tres").write_text(Path("resources/tilesets/lostcity_terrain.tres").read_text().replace("lostcity",name))
    Path("scenes/world/"+name+".tscn").write_text(Path("scenes/world/lostcity.tscn").read_text().replace("lostcity",name).replace("Lostcity",name.title()))
p=Path("assets/sprites/environment/awakening")
im=Image.new("RGBA",(76,66));d=ImageDraw.Draw(im)
d.ellipse((5,2,70,39),fill="#d7bf8a",outline="#564339",width=2)
d.ellipse((22,3,53,38),outline="#946349",width=3)
d.rectangle((31,5,44,35),fill="#e9d7a0")
d.line((13,28,24,49),fill="#44382e",width=2);d.line((62,28,51,49),fill="#44382e",width=2)
d.polygon([(13,48),(65,47),(58,61),(28,64),(18,57)],fill="#a2643b",outline="#48342a",width=2)
d.line((18,51,59,51),fill="#e8ad61",width=2);d.rectangle((33,43,48,52),fill="#4e7771",outline="#3d3930")
d.rectangle((61,47,69,51),fill="#554438");d.line((69,40,69,58),fill="#d0a86a",width=3)
im.save(p/"sky_skiff.png")
