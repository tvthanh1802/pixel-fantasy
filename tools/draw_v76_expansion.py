"""Original palette-locked, binary-alpha art for V7.6. No external inputs."""
from pathlib import Path
from PIL import Image, ImageDraw
import json
root=Path(__file__).resolve().parents[1]
out=root/'assets/sprites/environment/v76'; out.mkdir(exist_ok=True)
p=json.loads((root/'docs/art/PALETTE_BRIGHT_COZY.json').read_text())
manifest=[]
def art(name,size,fn,pivot=None,collision='none (decoration)'):
    im=Image.new('RGBA',size); d=ImageDraw.Draw(im); fn(d); path=out/(name+'.png'); im.save(path)
    manifest.append(dict(path=str(path.relative_to(root)),source='Original authored pixel art; tools/draw_v76_expansion.py',license='Project-owned original; no third-party inputs',size=list(size),pivot=pivot or [size[0]//2,size[1]//2],collision=collision,palette='PALETTE_BRIGHT_COZY.json'))
def rect(d,xy,c,outline=None):d.rectangle(xy,fill=p[c],outline=None if outline is None else p[outline])
def line(d,xy,c,w=1):d.line(xy,fill=p[c],width=w)
def poly(d,xy,c):d.polygon(xy,fill=p[c])
def anvil(d):
    rect(d,(5,22,42,28),10,9);rect(d,(9,28,14,30),9);rect(d,(34,28,39,30),9)
    poly(d,[(2,8),(42,8),(46,12),(34,17),(29,17),(29,22),(35,23),(35,25),(12,25),(12,23),(19,22),(19,17),(12,17)],16)
    poly(d,[(3,8),(40,8),(43,11),(32,14),(12,14)],18);line(d,(8,9,39,9),19);rect(d,(20,16,26,21),17)
    rect(d,(8,25,39,26),12);rect(d,(38,20,40,21),22)
def grind(d):
    rect(d,(3,16,44,29),10,9);rect(d,(5,17,42,21),12);rect(d,(8,23,12,31),9);rect(d,(35,23,39,31),9)
    d.ellipse((8,2,37,23),fill=p[16],outline=p[9]);d.ellipse((10,3,34,19),fill=p[18],outline=p[17]);d.ellipse((16,7,28,15),fill=p[19]);rect(d,(21,9,25,13),10);line(d,(24,11,40,9),9,2);rect(d,(39,6,42,11),11,9);rect(d,(5,22,8,25),22)
def shelf(d):
    rect(d,(2,2,29,30),10,9);rect(d,(4,4,27,12),9);rect(d,(4,15,27,23),9)
    for x,h,c in [(5,6,13),(9,8,26),(13,7,31),(17,9,22),(21,6,14)]:rect(d,(x,12-h,x+2,11),c);line(d,(x,12-h,x,11),21)
    for x,c in [(7,14),(15,27),(23,4)]:rect(d,(x-2,18,x+2,22),c);rect(d,(x-1,16,x+1,17),12)
    rect(d,(3,13,28,14),12);rect(d,(3,24,28,26),12)
def hearth(d):
    rect(d,(2,12,45,30),17,16);rect(d,(5,11,42,14),19);rect(d,(10,16,36,27),9);rect(d,(12,25,34,28),10)
    poly(d,[(14,25),(14,20),(19,13),(20,20),(25,8),(29,18),(33,15),(34,25)],14)
    poly(d,[(18,25),(20,18),(23,21),(26,14),(30,25)],22);poly(d,[(23,25),(25,20),(27,25)],21)
    for x in (3,37):line(d,(x,17,x+6,17),19);line(d,(x,24,x+6,24),16)
def wheat(d):
    rect(d,(4,12,26,27),10,9);rect(d,(6,10,24,13),12);line(d,(6,15,24,15),11);line(d,(6,25,24,25),9)
    for x,y in [(8,4),(13,1),(17,5),(22,2)]:line(d,(x,12,x,y),22,2);rect(d,(x-2,y,x+2,y+2),23);rect(d,(x-1,y+4,x+1,y+5),22)
def arch(d):
    rect(d,(2,16,29,30),18,16);rect(d,(8,16,23,30),9);poly(d,[(2,16),(2,10),(8,4),(23,4),(29,10),(29,16),(23,16),(23,12),(19,9),(12,9),(8,12),(8,16)],19)
    line(d,(3,11,8,6,23,6,28,11),20);rect(d,(2,24,7,27),17);rect(d,(24,24,29,27),17);rect(d,(14,5,17,8),27);rect(d,(15,6,16,7),29)
def wild(d):
    for x,y in [(3,12),(7,6),(11,13),(15,8),(20,5),(25,11),(28,14)]:
        line(d,(x,20,x,y),1,2);line(d,(x,18,x-2,15),4);rect(d,(x-2,y,x+2,y+3),31 if x%2 else 23);rect(d,(x,y+1,x+1,y+2),21)
    for x in range(1,31,4):line(d,(x,21,x+2,16),2)
def vein(d):
    poly(d,[(0,12),(3,6),(9,4),(12,7),(18,4),(24,5),(30,10),(31,26),(23,30),(7,30),(0,25)],16)
    for x,y in [(8,12),(16,5),(23,16)]:
        poly(d,[(x-4,y+9),(x-3,y+2),(x,y-3),(x+4,y+2),(x+4,y+9),(x,y+12)],24)
        poly(d,[(x-2,y+7),(x-2,y+2),(x,y-1),(x+2,y+2),(x,y+9)],27);line(d,(x,y,x-1,y+4),29)
def path(d):
    for x,y in [(1,2),(8,3),(5,10),(12,12)]:rect(d,(x,y,x+1,y+1),12);rect(d,(x,y+2,x+1,y+2),11)
art('forge_anvil',(48,32),anvil,[24,29],'solid furniture: 40 x 12')
art('mill_grindstone',(48,32),grind,[24,29],'solid furniture: 40 x 12')
art('workshop_shelf',(32,32),shelf,[16,29],'solid furniture: 26 x 10')
art('forge_hearth',(48,32),hearth,[24,29],'solid furniture: 40 x 12')
art('wheat_crate',(32,32),wheat,[16,29],'solid furniture: 26 x 10')
art('stone_arch',(32,32),arch,[16,29])
art('wildflower_border',(32,32),wild,[16,16])
art('aether_vein',(32,32),vein,[16,16])
art('path_gravel',(16,16),path)
file=root/'docs/art/V76_WORLD_MANIFEST.json'; previous=json.loads(file.read_text()); names={a['path'] for a in manifest}; file.write_text(json.dumps([a for a in previous if a['path'] not in names]+manifest,indent=2)+'\n')
