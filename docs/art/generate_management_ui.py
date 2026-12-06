"""Original pixel UI production textures; palette-locked and nine-slice safe."""
from pathlib import Path
from PIL import Image, ImageDraw
import json
root=Path(__file__).resolve().parents[2]
out=root/'assets/sprites/ui/management'
out.mkdir(parents=True,exist_ok=True)
p=json.loads((root/'docs/art/bright_cozy_palette.json').read_text())
def frame(name,inside,wood=True):
    im=Image.new('RGBA',(48,48));d=ImageDraw.Draw(im)
    d.polygon([(4,0),(43,0),(47,4),(47,43),(43,47),(4,47),(0,43),(0,4)],fill=p[0])
    d.rectangle((2,4,45,43),fill=p[2] if wood else p[13]);d.rectangle((4,2,43,45),fill=p[2] if wood else p[13])
    d.rectangle((4,4,43,43),outline=p[3] if wood else p[14])
    d.rectangle((7,7,40,40),fill=inside)
    d.rectangle((6,6,41,41),outline=p[9] if wood else p[12])
    if wood:
        for ox,oy,sx,sy in [(0,0,1,1),(47,0,-1,1),(0,47,1,-1),(47,47,-1,-1)]:
            def q(x,y,c): d.point((ox+x*sx,oy+y*sy),fill=p[c])
            for x,y in [(3,8),(4,7),(5,6),(6,5),(7,4),(8,3),(3,9),(4,8),(7,5),(8,4),(9,3)]:q(x,y,14)
            for x,y in [(4,7),(5,6),(7,4),(8,3)]:q(x,y,16)
            q(5,5,9);q(6,6,5)
    im.save(out/f'{name}.png')
frame('frame_wood',p[0]);frame('frame_moss',p[12]);frame('card_moss',p[12],False)
for name,edge,high,fill in [('normal',13,14,12),('hover',14,16,13),('pressed',3,9,12),('selected',8,5,12)]:
    im=Image.new('RGBA',(32,32));d=ImageDraw.Draw(im)
    d.rounded_rectangle((0,0,31,31),radius=3,fill=p[0])
    d.rounded_rectangle((1,1,30,30),radius=3,fill=p[edge])
    d.rounded_rectangle((3,3,28,28),radius=2,fill=p[fill])
    d.line((4,2,27,2),fill=p[high]);d.line((2,4,2,27),fill=p[high])
    d.line((4,29,27,29),fill=p[0]);im.save(out/f'slot_{name}.png')
# Richer carved borders: grain only in fixed corner patches, uninterrupted slice lines.
for name,inside in [('frame_wood',p[12]),('frame_moss',p[12])]:
    im=Image.open(out/f'{name}.png');d=ImageDraw.Draw(im)
    for x in range(11,37):
        d.point((x,2),fill=p[3]);d.point((x,3),fill=p[2]);d.point((x,44),fill=p[6])
    for y in range(11,37):
        d.point((2,y),fill=p[3]);d.point((3,y),fill=p[2]);d.point((44,y),fill=p[6])
    im.save(out/f'{name}.png')
# Standalone header plaque, repeating center with fixed leaf ornaments.
im=Image.new('RGBA',(64,24));d=ImageDraw.Draw(im)
d.rounded_rectangle((0,0,63,23),radius=5,fill=p[0]);d.rounded_rectangle((1,1,62,22),radius=5,fill=p[2]);d.rounded_rectangle((3,3,60,20),radius=4,fill=p[1]);d.line((7,2,56,2),fill=p[9]);d.line((7,21,56,21),fill=p[3])
for ox,sx in [(0,1),(63,-1)]:
    for x,y in [(2,5),(3,4),(4,3),(4,6),(5,5),(6,4),(7,3),(3,8),(4,9),(5,8)]:
        d.point((ox+sx*x,y),fill=p[14])
    for x,y in [(4,3),(5,5),(7,3)]:d.point((ox+sx*x,y),fill=p[16])
im.save(out/'header_plaque.png')
