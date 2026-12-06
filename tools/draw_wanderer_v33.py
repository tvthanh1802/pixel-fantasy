"""Original 32px sprites, drawn from project character concept; no resampled concept pixels."""
from pathlib import Path
from PIL import Image, ImageDraw
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'assets/sprites/player/wanderer'
C={'o':'#492C1F','d':'#2E1A14','h':'#794B32','l':'#AE794C','shine':'#D9B47C','skin':'#FFF0D2','shade':'#D9B47C','blush':'#F0A16A','gold':'#E8B85D','cream':'#DED6BB','pants':'#794B32','boot':'#794B32'}
STYLES={'classic':('#344D32','#506933','#768A43','#A34C32','#D96E41'),
        'azure':('#244B57','#337378','#FFF0D2','#244B57','#75B7B7'),
        'ember':('#344D32','#406554','#768A43','#344D32','#B5C66B'),
        'violet':('#492C1F','#77689B','#B9A4DA','#77689B','#B9A4DA'),
        'sunset':('#794B32','#AE794C','#F6D889','#A34C32','#F0A16A')}
def frame(style,direction,phase,walking,female=False, mask=False, ownership=False):
    im=Image.new('RGBA',(32,32));d=ImageDraw.Draw(im)
    owners=Image.new('RGBA',(32,32)); od=ImageDraw.Draw(owners); owner='#FFFF00'
    dark,mid,light,scarf,scarf_hi=STYLES[style]
    front=direction in ('down','down_right','down_left')
    back=direction in ('up','up_right','up_left')
    side=direction in ('left','right')
    right=direction.endswith('right')
    # Draw left-facing profile, then mirror geometry for right. Diagonals use a slight facial offset.
    dx=1 if direction.endswith('left') and not side else 0
    if right and not side:dx=-1
    bob=1 if walking and phase in (1,3) else 0
    if not walking and phase==2:bob=1
    def p(points,col):
        d.polygon(points,fill=col);od.polygon(points,fill=owner)
    def r(box,col):
        d.rectangle(box,fill=col);od.rectangle(box,fill=owner)
    def line(points,fill,width):
        d.line(points,fill=fill,width=width);od.line(points,fill=owner,width=width)
    o=C['o'];h=C['h'];l=C['l'];skin=C['skin'];gold=C['gold']
    # Boots and trousers: grounded anchor y=29, alternating forward foot.
    step=(1 if phase==0 else -1 if phase==2 else 0) if walking else 0
    for x,k in [(11,step),(17,-step)]:
        y=26- max(0,k)
        r((x,23,x+4,y+3),o);r((x+1,23,x+3,y),C['pants'])
        r((x,y+1,x+4,y+3),o);r((x+1,y+1,x+3,y+2),h)
        if k<=0:r((x+1,y+1,x+2,y+1),l)
    # Coat outline, sleeves, leather gloves, belt.
    p([(11,15+bob),(20,15+bob),(23,19),(22,24),(9,24),(8,20)],o)
    p([(11,16+bob),(20,16+bob),(21,22),(10,23)],dark)
    p([(12,16+bob),(18,16+bob),(18,22),(11,22)],mid)
    r((12,17+bob,14,20),light)
    for x in (7,21):
        p([(x+1,17+bob),(x+3,18+bob),(x+3,21),(x+2,23),(x,22),(x,19)],o)
        r((x+1,19,x+2,20),mid);r((x+1,21,x+2,21),gold);r((x+1,22,x+2,22),h)
    r((10,21,21,22),o)
    if not back:r((16,21,18,22),gold);r((17,21,17,21),o)
    owner="#FF0000"
    # Scarf/cape with trailing edge.
    p([(10,14+bob),(21,14+bob),(21,16+bob),(18,18),(10,17+bob),(7,20),(7,17)],o)
    p([(11,14+bob),(20,14+bob),(20,16+bob),(12,17),(8,19),(8,17)],scarf)
    r((11,15+bob,18,15+bob),scarf_hi)
    if style=='ember':
        p([(9,16),(12,17),(10,24),(6,25),(7,20)],o);p([(9,17),(11,18),(9,23),(7,24)],mid)
    owner='#FFFF00'
    if style=='azure':
        r((11,17,14,20),C['cream']);r((19,17,20,20),C['cream']);r((15,23,17,24),C['cream']);r((10,19,11,20),gold);r((19,19,20,19),gold)
    owner="#FF0000"
    # Satchel and diagonal strap.
    if back:r((13,18,19,23),o);r((14,19,18,22),h);r((15,19,17,20),l)
    else:
        line([(19,16),(15,20),(12,21)],fill=o,width=2)
        p([(8,21),(13,20),(15,22),(14,25),(8,25),(7,23)],o)
        r((9,22,13,24),h);r((9,22,12,22),l);r((11,23,12,23),gold)
    owner="#FFFF00"
    # Deliberate seam highlights keep tunic and boot silhouette readable at 32px.
    r((11,23,11,23),gold);r((19,23,19,23),gold)
    r((12,27,12,27),C['l']);r((18,27,18,27),C['l'])
    owner="#00FF00"
    # Hair silhouette: sweeping spiky chestnut fringe.
    if mask: h,l='#FF00FF','#FF0080';skin='#00FFFF'
    y=bob
    p([(8,6+y),(10,4+y),(12,3+y),(15,3+y),(15,1+y),(19,3+y),(21,3+y),(23,5+y),(24,7+y),(23,8+y),(25,10+y),(23,12+y),(22,14+y),(19,15+y),(11,15+y),(8,13+y),(7,10+y),(6,9+y),(8,8+y)],o)
    p([(9,6+y),(12,4+y),(16,4+y),(17,3+y),(21,5+y),(23,8+y),(22,12+y),(19,14+y),(12,14+y),(9,12+y),(8,9+y)],h)
    p([(10,6+y),(14,4+y),(17,4+y),(15,6+y),(12,7+y),(10,9+y)],l)
    p([(17,5+y),(20,6+y),(19,8+y),(17,8+y)],l)
    if not back:
        owner="#0000FF"
        if side:
            p([(9,9+y),(16,8+y),(19,10+y),(18,14+y),(15,15+y),(10,14+y),(7,12+y),(8,11+y)],('#0080FF' if mask else C['shade']))
            p([(9,10+y),(15,9+y),(17,11+y),(16,14+y),(11,14+y),(8,12+y)],skin)
            owner='#00FFFF';r((9,10+y,9,12+y),'#FF8000' if mask else o);owner='#0000FF';r((10,13+y,12,13+y),('#00FF80' if mask else C['blush']))
            owner="#00FF00"
            p([(9,7+y),(17,6+y),(19,8+y),(15,11+y),(14,9+y),(11,10+y)],h)
        else:
            p([(10+dx,9+y),(20+dx,9+y),(21+dx,12+y),(19+dx,15+y),(12+dx,15+y),(9+dx,12+y)],('#0080FF' if mask else C['shade']))
            p([(11+dx,9+y),(19+dx,9+y),(20+dx,12+y),(18+dx,14+y),(12+dx,14+y),(10+dx,12+y)],skin)
            owner="#00FFFF"
            for ex in (12+dx,18+dx):
                r((ex,10+y,ex,12+y),'#FF8000' if mask else o)
            owner="#0000FF"
            r((14+dx,13+y,16+dx,13+y),('#00FF80' if mask else C['blush']));r((15+dx,14+y,15+dx,14+y),C['h'])
            owner="#00FF00"
            p([(10,7+y),(20,6+y),(21,8+y),(18,9+y),(18,8+y),(14,9+y),(13,8+y),(10,9+y)],h)
    else:
        line([(11,8+y),(12,12+y),(16,14+y),(20,12+y)],fill=l,width=1)
    owner="#00FF00"
    # One-pixel crown highlight follows the semantic hair highlight mask.
    r((14,5+y,15,5+y),l)
    if female:
        # Distinct longer chestnut locks and tied braid; same body/pivot and clothes.
        if back:
            p([(18,10+y),(21,11+y),(22,17),(20,20),(17,19),(18,15)],o)
            p([(19,12+y),(20,13+y),(21,17),(19,18),(19,15)],h)
            r((19,15,20,15),l);r((18,18,20,18),gold)
        elif side:
            p([(19,8+y),(23,10+y),(24,15),(22,18),(19,17)],o)
            p([(20,10+y),(22,11+y),(23,15),(21,16),(20,15)],h)
            r((21,15,22,15),l);r((21,17,22,17),gold)
        else:
            p([(8,9+y),(10,11+y),(10,16),(8,18),(6,17),(7,13)],o)
            p([(8,11+y),(9,13+y),(9,16),(7,17),(8,14)],h)
            p([(21,9+y),(23,10+y),(24,15),(23,18),(21,17),(20,14)],o)
            p([(22,11+y),(23,14),(23,16),(22,17),(21,14)],h)
            r((22,16,23,16),gold)
    if style=='ember':
        r((9,5+y,10,6+y),'#B5C66B');r((8,6+y,9,7+y),'#FFF0D2')
    if side and right:
        im=im.transpose(Image.Transpose.FLIP_LEFT_RIGHT);owners=owners.transpose(Image.Transpose.FLIP_LEFT_RIGHT)
    return owners if ownership else im
DIRS=('down','left','right','up','down_right','down_left','up_right','up_left')
def main():
    for style in STYLES:
        atlas=Image.new('RGBA',(128,512))
        for block in range(4):
            for row in range(4):
                direction=DIRS[(block//2)*4+row];walking=block%2==1
                for phase in range(4):atlas.paste(frame(style,direction,phase,walking),(phase*32,(block*4+row)*32))
        atlas.save(OUT/('wanderer.png' if style=='classic' else f'wanderer_{style}.png'))
def female_atlases():
    for style in STYLES:
        atlas=Image.new('RGBA',(128,512))
        for block in range(4):
            for row in range(4):
                direction=DIRS[(block//2)*4+row]
                for phase in range(4):atlas.paste(frame(style,direction,phase,block%2==1,True),(phase*32,(block*4+row)*32))
        suffix='' if style=='classic' else '_'+style
        atlas.save(OUT/f'wanderer_female{suffix}.png')
        src=ROOT/'resources/player'/f'wanderer{suffix}_frames.tres'
        dst=ROOT/'resources/player'/f'wanderer_female{suffix}_frames.tres'
        dst.write_text(src.read_text().replace(f'wanderer{suffix}.png',f'wanderer_female{suffix}.png'))
if __name__=='__main__':
    main()
    female_atlases()
    for female in (False,True):
        for style in STYLES:
            atlas=Image.new('RGBA',(128,512))
            for block in range(4):
                for row in range(4):
                    for phase in range(4):
                        atlas.paste(frame(style,DIRS[(block//2)*4+row],phase,block%2==1,female,True),(phase*32,(block*4+row)*32))
            markers={(255,0,255),(255,0,128),(0,255,255),(0,128,255),(0,255,128),(255,128,0)}
            atlas.putdata([pixel if pixel[:3] in markers and pixel[3] else (0,0,0,0) for pixel in atlas.getdata()])
            suffix=('_female' if female else '')+('' if style=='classic' else '_'+style)
            atlas.save(OUT/f'wanderer{suffix}_appearance_mask.png')

