"""Original deterministic pixel UI kit; run with Pillow from any directory."""
from pathlib import Path
from PIL import Image, ImageDraw
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'assets/sprites/ui/design_system'
OUT.mkdir(parents=True,exist_ok=True)
PALETTES={
 'greenhaven':('#35271c','#c48b4d','#ffe0a1','#213a31','#89ad62'),
 'aether':('#1c2839','#507b89','#9ee8e7','#20313f','#5ac8bd'),
 'frostlands':('#283849','#819eb2','#e0f6ff','#243d53','#a9d6e7'),
 'moonlight':('#2d233d','#856a9b','#ffe0a1','#342942','#b994cf'),
 'parchment':('#493021','#b98143','#ffe0a1','#503e2c','#d6b87a'),
 'high_contrast':('#000000','#ffffff','#ffdf55','#111111','#ffffff'),
}
for name,(shadow,wood,gold,interior,leaf) in PALETTES.items():
    im=Image.new('RGBA',(40,40));d=ImageDraw.Draw(im)
    d.polygon([(4,0),(35,0),(39,4),(39,35),(35,39),(4,39),(0,35),(0,4)],fill=shadow)
    d.rectangle((2,4,37,35),fill=wood);d.rectangle((4,2,35,37),fill=wood)
    d.rectangle((5,5,34,34),outline=gold,width=1)
    d.rectangle((6,6,33,33),fill=interior)
    d.line((9,3,30,3),fill=gold);d.line((9,37,30,37),fill=shadow)
    for ox,oy,sx,sy in [(0,0,1,1),(39,0,-1,1),(0,39,1,-1),(39,39,-1,-1)]:
        def px(x,y,c):d.point((ox+x*sx,oy+y*sy),fill=c)
        for x,y in [(3,7),(4,7),(5,6),(6,5),(7,4),(7,3),(8,3),(3,8)]:px(x,y,leaf)
        for x,y in [(6,6),(6,7),(7,6),(7,7)]:px(x,y,gold)
        px(3,4,shadow);px(4,3,shadow);px(9,2,gold)
    im.save(OUT/f'frame_{name}.png')
# Each glyph uses a 16×16 canvas, transparent surround and a dark outline.
# 25 silhouettes × four action variants × four states yields 400 cells; 32px is exact nearest scaling.
SHAPES={
 'bag':[(4,5),(5,2),(10,2),(11,5),(13,7),(13,13),(2,13),(2,7)],
 'sword':[(12,1),(14,1),(14,3),(7,10),(9,12),(7,13),(5,11),(2,14),(1,13),(4,10),(2,8),(3,7),(6,9)],
 'leaf':[(13,2),(13,7),(10,11),(5,12),(2,14),(1,13),(4,10),(4,6),(8,3)],
 'map':[(1,3),(5,1),(10,4),(14,2),(14,12),(10,14),(5,11),(1,13)],
 'hammer':[(3,2),(11,2),(13,5),(11,7),(8,7),(8,14),(5,14),(5,7),(2,7),(1,5)],
 'pot':[(3,5),(12,5),(14,7),(12,8),(11,13),(4,13),(3,8),(1,7)],
 'heart':[(1,5),(3,2),(6,2),(8,5),(10,2),(13,2),(15,5),(14,8),(8,14),(2,8)],
 'crystal':[(8,1),(13,5),(12,11),(8,15),(3,10),(3,5)],
 'sun':[(7,0),(9,0),(9,4),(13,2),(14,4),(11,6),(15,7),(15,9),(11,10),(14,13),(12,14),(9,11),(9,15),(7,15),(7,11),(3,14),(1,12),(5,10),(0,9),(0,7),(5,6),(2,3),(4,2),(7,4)],
 'person':[(6,1),(10,1),(12,3),(12,6),(10,8),(14,11),(14,14),(2,14),(2,11),(6,8),(4,6),(4,3)],
 'book':[(1,3),(6,2),(8,4),(10,2),(15,3),(15,13),(10,12),(8,14),(6,12),(1,13)],
 'gear':[(6,1),(10,1),(10,4),(13,3),(15,6),(12,8),(15,10),(13,13),(10,12),(10,15),(6,15),(6,12),(3,13),(1,10),(4,8),(1,6),(3,3),(6,4)],
 'coin':[(5,1),(11,1),(14,4),(14,11),(11,14),(5,14),(2,11),(2,4)],
 'home':[(8,1),(15,7),(13,8),(13,14),(3,14),(3,8),(1,7)],
 'fish':[(1,5),(5,7),(8,3),(12,3),(15,7),(12,11),(8,11),(5,9),(1,11)],
 'water':[(8,1),(13,8),(13,11),(10,14),(6,14),(3,11),(3,8)],
 'moon':[(10,1),(6,5),(6,9),(10,12),(14,11),(11,14),(6,14),(2,11),(1,6),(4,2)],
 'flame':[(8,1),(12,5),(11,8),(14,7),(14,11),(11,14),(5,14),(2,11),(3,6),(6,8)],
 'lock':[(5,1),(11,1),(13,4),(13,6),(14,6),(14,14),(2,14),(2,6),(3,6),(3,4)],
 'check':[(1,8),(4,5),(7,8),(12,2),(15,5),(7,14)],
 'close':[(2,1),(8,6),(14,1),(15,3),(10,8),(15,13),(13,15),(8,10),(3,15),(1,13),(6,8),(1,3)],
 'arrow':[(8,1),(15,8),(8,15),(8,11),(1,11),(1,5),(8,5)],
 'chest':[(3,2),(12,2),(14,5),(14,13),(1,13),(1,5)],
 'potion':[(5,1),(11,1),(11,5),(14,9),(13,13),(10,15),(5,15),(2,12),(2,9),(5,5)],
 'star':[(8,0),(10,5),(15,5),(11,9),(13,15),(8,12),(3,15),(5,9),(0,5),(6,5)],
}
# Interior details distinct by glyph.
DETAILS={'book':[(8,5,8,12)],'map':[(5,3,5,10),(10,5,10,12)],'bag':[(4,8,11,8),(7,8,7,11)],'gear':[(6,6,10,6),(6,10,10,10)],'coin':[(8,4,8,11)],'home':[(7,10,7,13),(9,10,9,13)],'fish':[(12,6,12,6)],'lock':[(6,4,10,4),(8,8,8,11)],'chest':[(2,6,13,6),(7,7,9,9)],'crystal':[(8,3,8,12)],'potion':[(5,10,11,10)],'leaf':[(4,11,11,4)]}
states=[('#d6a65f','#ffedb3'),('#5da28b','#d1ffe3'),('#7c8177','#bdc2b8'),('#855945','#e3ad82')]
atlas=Image.new('RGBA',(16*len(SHAPES)*4,16*len(states)))
for x,(name,shape) in enumerate(SHAPES.items()):
    for y,(base,light) in enumerate(states):
        cell=Image.new('RGBA',(16,16));d=ImageDraw.Draw(cell)
        d.polygon(shape,fill=base,outline='#28231e')
        d.line(shape[:3],fill=light,width=1)
        for detail in DETAILS.get(name,[]):d.line(detail,fill='#493b2f',width=1)
        if y==3:
            d.rectangle((10,10,15,15),fill='#302822',outline='#d6a65f')
            d.rectangle((12,9,14,12),outline='#d6a65f')
        for action in range(4):
            variant=cell.copy(); badge=ImageDraw.Draw(variant)
            if action:
                badge.rectangle((9,9,15,15),fill='#28231e',outline='#c6a06a')
                badge.line((11,12,13,12),fill=light)
                if action==1: badge.line((12,11,12,13),fill=light)
                if action==3:
                    badge.point((11,11),fill=light);badge.point((13,13),fill=light)
            atlas.paste(variant,((x+action*len(SHAPES))*16,y*16))
atlas.save(OUT/'icons_16.png')
atlas.resize((atlas.width*2,atlas.height*2),Image.Resampling.NEAREST).save(OUT/'icons_32.png')
