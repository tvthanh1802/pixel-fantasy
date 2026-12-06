"""Project-original native timber wall trim, using the locked palette."""
from pathlib import Path
from PIL import Image,ImageDraw
import json
root=Path(__file__).resolve().parents[1]
colors=json.loads((root/'docs/art/PALETTE_BRIGHT_COZY.json').read_text())
im=Image.new('RGBA',(32,24));d=ImageDraw.Draw(im)
def rect(box,c):d.rectangle(box,fill=colors[c])
def line(points,c,width=1):d.line(points,fill=colors[c],width=width)
# Thick lintel with a shaded lower edge; braces and upright posts.
rect((0,1,31,7),9);rect((1,1,30,5),10);rect((2,2,29,3),12);rect((1,5,30,6),11)
for x in (2,25):
    rect((x-1,6,x+5,22),9);rect((x,6,x+4,21),10);rect((x,7,x+1,20),11)
    rect((x-1,20,x+5,23),16);rect((x,20,x+4,21),19)
    rect((x+2,7,x+3,8),19)
line([(7,7),(12,12)],9,4);line([(7,6),(12,11)],11,2)
line([(24,7),(19,12)],9,4);line([(24,6),(19,11)],11,2)
rect((14,3,17,5),16);rect((15,3,16,4),18)
path=root/'assets/sprites/environment/v76/polish/mine_support.png';im.save(path)
p=root/'docs/art/V76_WORLD_MANIFEST.json';m=json.loads(p.read_text());rel=str(path.relative_to(root))
m=[a for a in m if a['path']!=rel];m.append(dict(path=rel,source='Original authored pixel art: tools/draw_v76_mine_support.py',license='Project-owned original; no third-party source',size=[32,24],pivot=[16,24],collision='none added; drawn on existing solid wall tile, foot aligned to south edge',palette='PALETTE_BRIGHT_COZY.json',animation='static'));p.write_text(json.dumps(m,indent=2)+'\n')
