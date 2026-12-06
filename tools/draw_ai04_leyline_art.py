"""Generate five original 32px elemental badges from the Bright Cozy palette."""
from PIL import Image, ImageDraw
from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
p=json.loads((root/'docs/art/bright_cozy_palette.json').read_text())
out=root/'assets/sprites/ui/leyline_badges.png'
im=Image.new('RGBA',(160,32))
for i,(base,bright,highlight) in enumerate([(18,21,23),(12,15,17),(1,7,9),(19,22,23),(2,9,5)]):
    a=Image.new('RGBA',(32,32));d=ImageDraw.Draw(a)
    def poly(pts,c):d.polygon(pts,fill=p[c])
    def line(pts,c,w=1):d.line(pts,fill=p[c],width=w)
    poly([(15,0),(29,8),(29,24),(15,31),(2,24),(2,8)],0)
    poly([(15,2),(27,9),(27,23),(15,29),(4,23),(4,9)],9)
    poly([(15,4),(25,10),(25,22),(15,27),(6,22),(6,10)],base)
    if i==0:
        poly([(15,7),(9,16),(9,20),(13,23),(18,23),(22,19),(20,15)],bright);line([(13,14),(11,18),(13,20)],highlight,2)
    elif i==1:
        line([(15,24),(15,9)],highlight,2);poly([(14,15),(8,8),(8,15),(14,19)],bright);poly([(16,15),(23,8),(23,15),(16,19)],bright)
    elif i==2:
        poly([(8,20),(12,10),(16,16),(20,7),(24,20),(20,24),(11,24)],bright);poly([(12,10),(16,16),(12,19),(10,17)],highlight);poly([(20,7),(23,15),(19,13)],highlight)
    elif i==3:
        line([(8,12),(17,12),(21,9),(19,7),(16,7)],bright,2);line([(7,17),(22,17),(24,14)],highlight,2);line([(10,22),(18,22),(21,24)],bright,2)
    else:
        poly([(15,6),(17,13),(24,15),(17,17),(15,25),(13,17),(7,15),(13,13)],highlight);line([(10,10),(20,20)],bright);line([(20,10),(10,20)],bright)
    im.paste(a,(32*i,0))
im.save(out)
