"""Original project UI recolor. Run after the two existing UI asset generators."""
from pathlib import Path
from PIL import Image, ImageDraw
import json
ROOT=Path(__file__).resolve().parents[2]
ART=ROOT/'assets/sprites/ui'
PALETTE=[tuple(bytes.fromhex(c[1:])) for c in json.loads((ROOT/'docs/art/bright_cozy_palette.json').read_text())]
def snap(im):
    out=im.convert('RGBA')
    out.putdata([(*min(PALETTE,key=lambda p:sum((a-b)**2 for a,b in zip(p,px[:3]))),255) if px[3]>=128 else (0,0,0,0) for px in out.getdata()])
    return out
def frame(w,h,fill,accent='#EBC56F',pressed=False):
    im=Image.new('RGBA',(w,h));d=ImageDraw.Draw(im)
    d.polygon([(3,0),(w-4,0),(w-1,3),(w-1,h-4),(w-4,h-1),(3,h-1),(0,h-4),(0,3)],fill='#503B2E')
    d.rectangle((2,3,w-3,h-4),fill='#D6A66D')
    d.rectangle((3,2,w-4,h-3),fill='#D6A66D')
    d.line((4,2,w-5,2),fill='#FFF1C1')
    d.line((2,4,2,h-5),fill='#FFF1C1')
    d.line((4,h-3,w-5,h-3),fill='#8E5C36')
    d.line((w-3,4,w-3,h-5),fill='#8E5C36')
    d.rectangle((5,5,w-6,h-6),fill=fill,outline=accent)
    d.line((6,6,w-7,6),fill='#503B2E' if pressed else accent)
    d.line((6,h-7,w-7,h-7),fill=accent if pressed else '#503B2E')
    for x,y in [(3,3),(w-4,3),(3,h-4),(w-4,h-4)]:d.point((x,y),fill='#EBC56F')
    return im
roles=[('#2D563D','#416456','#2D563D'),('#2D563D','#416456','#2D563D'),('#2D5063','#386E88','#2D5063'),('#62432B','#72553E','#503B2E'),('#2D5063','#386E88','#2D5063')]
atlas=Image.new('RGBA',(160,120))
for i,role in enumerate(roles):
    for j,fill in enumerate((*role,'#72553E')):
        im=frame(32,24,fill,'#98DFDC' if i==4 else '#E6A184' if i==3 else '#EBC56F',j==2)
        atlas.paste(im,(i*32,j*24))
    focus=Image.new('RGBA',(32,24));d=ImageDraw.Draw(focus)
    d.line([(4,1),(27,1),(30,4),(30,19),(27,22),(4,22),(1,19),(1,4),(4,1)],fill='#FFF1C1')
    atlas.paste(focus,(i*32,96))
atlas.save(ART/'aether/button_atlas.png')
def botanical(im):
    d=ImageDraw.Draw(im);w,h=im.size
    for ox,oy,sx,sy in [(0,0,1,1),(w-1,0,-1,1),(0,h-1,1,-1),(w-1,h-1,-1,-1)]:
        for x,y,c in [(3,5,'#2D563D'),(4,4,'#72A854'),(5,3,'#8CB875'),(3,6,'#8CB875'),(6,5,'#EBC56F'),(5,6,'#FFF1C1')]:
            d.point((ox+x*sx,oy+y*sy),fill=c)
    return im
botanical(frame(32,32,'#2D5063')).save(ART/'aether/panel_frame.png')
for name,fill,accent in [('normal','#416456','#EBC56F'),('hover','#2D563D','#FFF1C1'),('pressed','#2D563D','#EBC56F'),('selected','#2D5063','#98DFDC')]:
    frame(32,32,fill,accent,name=='pressed').save(ART/f'aether/slot_{name}.png')
for name,fill in [('greenhaven','#2D563D'),('aether','#2D5063'),('frostlands','#386E88'),('moonlight','#2D5063'),('parchment','#62432B')]:
    botanical(frame(40,40,fill)).save(ART/f'design_system/frame_{name}.png')
for path in [ART/'aether/icon_atlas.png',ART/'design_system/icons_16.png']:
    snap(Image.open(path)).save(path)
im=Image.open(ART/'design_system/icons_16.png')
im.resize((im.width*2,im.height*2),Image.Resampling.NEAREST).save(ART/'design_system/icons_32.png')
# Strict color + alpha validation. HighContrast is intentionally separate accessibility preset.
for path in [* (ART/'aether').glob('*.png'),* (ART/'design_system').glob('*.png')]:
    if path.stem=='frame_high_contrast':continue
    assert all(a==0 or (a==255 and (r,g,b) in PALETTE) for r,g,b,a in Image.open(path).convert('RGBA').getdata()), path
print('Bright Cozy palette and binary alpha PASS')
