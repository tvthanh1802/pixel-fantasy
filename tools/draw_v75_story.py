"""Original Bright Cozy story sprites. No external images."""
from PIL import Image, ImageDraw
from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
palette=json.loads((root/'docs/art/PALETTE_BRIGHT_COZY.json').read_text())
out=root/'assets/sprites/story_v75';out.mkdir(exist_ok=True)
def draw(name,kind,active):
    im=Image.new('RGBA',(32,32));d=ImageDraw.Draw(im)
    def poly(p,c):d.polygon(p,fill=palette[c])
    def box(p,c):d.rectangle(p,fill=palette[c])
    def line(p,c,w=1):d.line(p,fill=palette[c],width=w)
    if kind in ('root','canopy','seed'):
        poly([(4,24),(5,7),(10,3),(21,3),(26,8),(28,24),(24,29),(7,29)],8)
        poly([(7,23),(8,8),(12,5),(20,5),(24,9),(25,23),(22,27),(9,27)],16)
        poly([(9,22),(10,8),(13,6),(20,6),(22,9),(23,22),(20,25),(11,25)],17)
        line([(9,22),(13,24),(20,24),(23,22)],18)
        c=28 if active else 19;h=29 if active else 20
        if kind=='root':
            line([(16,9),(16,15),(11,20),(8,21)],c,2);line([(16,15),(21,20),(23,21)],c,2);line([(16,15),(16,23)],h)
        elif kind=='canopy':
            poly([(16,8),(8,14),(11,19),(16,17),(21,19),(24,14)],c);line([(16,11),(16,22)],h,2)
        else:
            poly([(16,8),(21,15),(19,20),(13,20),(11,15)],c);line([(16,10),(13,15),(15,18)],h,2)
        if active:
            for x,y in [(5,5),(26,4),(28,14)]:line([(x-1,y),(x+1,y)],23);line([(x,y-1),(x,y+1)],23)
    elif kind=='sign':
        box((14,11,17,29),8);box((15,12,16,28),11)
        poly([(2,5),(23,5),(29,12),(23,19),(2,19)],8)
        poly([(4,7),(22,7),(26,12),(22,17),(4,17)],11)
        line([(5,8),(21,8)],12);poly([(9,10),(20,10),(20,8),(25,12),(20,16),(20,14),(9,14)],28 if active else 23)
    else:
        poly([(3,25),(7,20),(25,20),(29,25),(24,29),(8,29)],8)
        poly([(5,25),(9,22),(23,22),(27,25),(22,27),(10,27)],17)
        for x,y in [(8,21),(13,18),(19,20),(24,17)]:
            line([(x,y+5),(x,y-3)],2,2);poly([(x,y),(x-4,y-4),(x-3,y-6),(x,y-2)],4)
            poly([(x,y-2),(x+3,y-7),(x+5,y-5)],5)
            if active:box((x-1,y-7,x+1,y-5),23);box((x,y-6,x,y-6),21)
    im.save(out/(name+'.png'))
for kind in ('root','canopy','seed'):
    for active in (False,True):draw(kind+('_lit' if active else '_dormant'),kind,active)
draw('trail_marker','sign',False);draw('flow_marker','sign',True);draw('garden_bloom','garden',True);draw('garden_sprout','garden',False)
