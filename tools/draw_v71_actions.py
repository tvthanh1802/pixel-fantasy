"""Original pixel-cluster action poses; no affine transform of idle art."""
from pathlib import Path
from PIL import Image, ImageDraw
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'assets/sprites/player/production'
OUT.mkdir(exist_ok=True)
HEADS={}
for gender in range(2):
    stem='wanderer_female' if gender else 'wanderer'
    base=ROOT/'assets/sprites/player/wanderer'
    src=Image.open(base/f'{stem}.png').convert('RGBA')
    owners=Image.open(base/f'{stem}_layer_map.png').convert('RGBA')
    marks=Image.open(base/f'{stem}_appearance_mask.png').convert('RGBA')
    for direction in range(4):
        head=Image.new('RGBA',(32,17)); mask=Image.new('RGBA',(32,17))
        for py in range(17):
         for px in range(32):
          o=owners.getpixel((px,direction*32+py))
          if o[3] and o[:3] in ((0,0,255),(0,255,0),(0,255,255)):
           head.putpixel((px,py),src.getpixel((px,direction*32+py)))
           mask.putpixel((px,py),marks.getpixel((px,direction*32+py)))
        HEADS[gender,direction]=(head,mask)
ACTIONS='Attack Chop Mine Water Plant Fish Harvest Craft Sit Sleep Interact Dodge Hit Bow Magic MineCopper WaterWand'.split()
DARK='#492C1F'; EDGE='#2E1A14'; SKIN='#FFF0D2'; SHADE='#D9B47C'; HAIR='#794B32'; LIGHT='#AE794C'
WARD=[('#344D32','#768A43'),('#344D32','#B5C66B'),('#434650','#92958B'),('#244B57','#75B7B7'),('#406554','#B5C66B'),('#AE794C','#F6D889'),('#794B32','#D96E41'),('#244B57','#DED6BB')]
def pose(g,w,a,d,p):
    im=Image.new('RGBA',(32,32)); mask=Image.new('RGBA',(32,32)); q=ImageDraw.Draw(im)
    c,l=WARD[w]; side=d in (1,2); s=-1 if d==1 else 1; back=d==3
    copper=a=='MineCopper'; wand=a=='WaterWand'
    if copper:a='Mine'
    if wand:a='Water'
    crouch= a in ('Plant','Harvest','Sit','Dodge','Sleep')
    y=4+(2 if crouch else 0)+(1 if p==2 and a in ('Mine','Chop','Attack') else 0)
    x=16+(s if p==2 and side and a in ('Attack','Dodge','Hit') else 0)
    if a=='Sleep':
        # Four resting orientations, a small breathing rise and eyelid detail.
        rise=p%2
        if d in (1,2):
            head=6 if d==1 else 25
            q.ellipse((3,24,28,29),fill=DARK)
            q.rounded_rectangle((10 if d==1 else 4,20-rise,27 if d==1 else 21,27),2,fill=c,outline=EDGE)
            q.ellipse((head-4,19,head+4,27),fill=HAIR,outline=EDGE)
            q.rectangle((head-2,23,head+2,26),fill=SKIN);q.line((head-1,24,head+1,24),fill=DARK)
        else:
            q.rounded_rectangle((10,15-rise,22,29),3,fill=c,outline=EDGE)
            heady=25 if d==0 else 14
            q.ellipse((10,heady-4,22,min(29,heady+4)),fill=HAIR,outline=EDGE)
            if d==0:q.rectangle((13,24,19,27),fill=SKIN);q.line((14,25,18,25),fill=DARK)
        q.point((26,15-p),fill='#A5D7CF')
        # Resting head has its own pixels, and remains customizable.
        for yy in range(32):
         for xx in range(32):
          pixel=im.getpixel((xx,yy))
          if pixel[:3]==(121,75,50):mask.putpixel((xx,yy),(255,0,255,255))
          elif pixel[:3]==(255,240,210):mask.putpixel((xx,yy),(0,255,255,255))
        return im,mask
    # Feet remain on the 30px baseline. Legs are independently drawn.
    stride= (2 if p in (1,2) else 0) if a in ('Attack','Dodge','Hit') else 0
    for lx in (x-4-stride,x+2+stride):
        q.rectangle((lx,25 if crouch else 23,lx+3,28),fill=DARK,outline=EDGE);q.rectangle((lx-1,27,lx+4,29),fill=HAIR,outline=EDGE);q.line((lx,28,lx+3,28),fill=LIGHT)
        if a=='Sit':q.rectangle((lx-2,25,lx+4,27),fill=DARK,outline=EDGE)
    # Distinct seasonal silhouettes: petal mantle, short sleeves, long coat, fur collar.
    bottom=25 if w in (6,7) else 23
    q.polygon([(x-5,y+11),(x+5,y+11),(x+6,bottom),(x-6,bottom)],fill=c,outline=EDGE)
    q.line((x-4,y+13,x-4,bottom-1),fill=l)
    if w==4:q.polygon([(x-7,y+12),(x,y+16),(x+7,y+12),(x+3,y+18),(x-3,y+18)],fill=l,outline=c)
    if w==5:q.rectangle((x-4,22,x+4,23),fill=l)
    if w==6:q.polygon([(x-5,21),(x-7,26),(x-1,25),(x,22),(x+2,25),(x+7,26),(x+5,21)],fill=c,outline=EDGE)
    if w==7:q.rectangle((x-6,y+11,x+6,y+13),fill=l,outline=EDGE)
    q.line((x-5,21,x+5,21),fill=DARK);q.point((x,21),fill='#E8B85D')
    # Reuse only the original independently owned head layer, never the idle body.
    # This keeps the established hero identity across action and walk sprites.
    head, headmask=HEADS[g,d]
    shift=(x-16, y-4)
    im.alpha_composite(head,shift)
    mask.alpha_composite(headmask,shift)
    head_reference=im.copy()
    # Scarf and golden buckle tie the new torso to the established hero design.
    if w==0:
        q.polygon([(x-6,y+11),(x+5,y+11),(x+5,y+13),(x-3,y+14)],fill='#A34C32',outline=DARK)
        q.line((x-4,y+12,x+3,y+12),fill='#D96E41')
    # Arm keyframes: wind-up, contact, follow-through, recovery.
    hand=[(7,18),(8,12),(11,20),(7,22)][p]
    if a in ('Water','Fish','Bow','Magic','Interact'):hand=[(6,19),(9,16),(11,17),(7,19)][p]
    if a in ('Plant','Harvest','Craft','Sit'):hand=[(6,21),(7,25),(8,24),(6,22)][p]
    hx=x+s*hand[0] if side else x+(hand[0]-2)*(1 if d==0 else -1);hy=hand[1]
    if back:hy-=3
    shoulder=(x+(4*s if side else (4 if d==0 else -4)),y+13)
    other=(x-(4*s if side else (4 if d==0 else -4)),y+14)
    q.line((other,(other[0],min(26,other[1]+5))),fill=EDGE,width=5);q.line((other,(other[0],min(26,other[1]+4))),fill=l,width=3)
    q.line((shoulder,(hx,hy)),fill=EDGE,width=5);q.line((shoulder,(hx,hy)),fill=l,width=3);q.rectangle((hx-1,hy-1,hx+1,hy+1),fill=SKIN,outline=SHADE)
    sign=s if side else (1 if d==0 else -1)
    if a in ('Attack','Chop','Mine','Fish','Magic','Bow','Water'):
        tx=max(2,min(29,hx+sign*(4 if p==2 else 0)));ty=max(2,hy-8 if p!=2 else hy-3)
        if a=='Bow':
            q.arc((max(0,hx-5),max(0,hy-7),min(31,hx+5),min(31,hy+7)),270 if sign>0 else 90,90 if sign>0 else 270,fill=LIGHT,width=2);q.line((hx,hy-6,hx,hy+6),fill='#DED6BB');q.line((hx-3,hy,hx+3,hy),fill='#92958B')
        elif a=='Water':
            q.rectangle((max(0,hx-3),hy-2,min(31,hx+3),hy+3),fill='#337378',outline=EDGE);q.line((hx,hy,hx+sign*4,hy-2),fill='#75B7B7',width=2)
            if p==2:q.point((min(31,max(0,hx+sign*5)),hy+4),fill='#75B7B7')
            if wand:
                q.line((hx,hy,max(2,min(29,hx+sign*4)),max(3,hy-8)),fill='#AE794C',width=2);q.ellipse((hx-2,max(0,hy-10),hx+2,max(2,hy-6)),fill='#A5D7CF',outline='#337378')
        else:
            q.line((hx,hy,tx,ty),fill=EDGE,width=3);q.line((hx,hy,tx,ty),fill=LIGHT)
            if a=='Attack':
                tx=max(2,min(29,hx+sign*(8 if p==2 else 2)));ty=max(1,hy-(3 if p==2 else 11))
                q.line((hx,hy,tx,ty),fill='#434650',width=3);q.line((hx,hy,tx,ty),fill='#DED6BB',width=2);q.point((tx,ty),fill='#FFF0D2');q.line((hx-2,hy,hx+2,hy),fill='#E8B85D')
            elif a=='Chop':
                q.polygon([(tx,ty-2),(max(0,tx-sign*3),ty-3),(max(0,tx-sign*4),ty+2),(tx,ty+1)],fill='#92958B',outline='#434650')
                q.point((max(0,tx-sign*3),ty),fill='#DED6BB')
            elif a=='Mine':
                q.line((max(0,tx-4),ty+2,tx,ty-1,min(31,tx+4),ty+2),fill='#D96E41' if copper else '#92958B',width=2);q.point((tx,ty-1),fill='#F6D889' if copper else '#DED6BB')
            elif a=='Magic':
                ty=max(3,hy-10);q.line((hx,hy,tx,ty),fill='#AE794C',width=2);q.polygon([(tx,ty-2),(tx+2,ty),(tx,ty+2),(tx-2,ty)],fill='#A5D7CF',outline='#337378')
            else:q.line((tx,ty,min(31,max(0,tx+sign*3)),min(29,ty+8)),fill='#DED6BB')
    if a=='Plant':
        q.point((hx, min(29,hy+3)),fill='#E8B85D');q.point((min(31,hx+1),min(29,hy+4)),fill='#D9B47C')
    if a=='Harvest':
        q.line((hx,hy,hx,max(0,hy-5)),fill='#506933');q.ellipse((hx-2,max(0,hy-6),hx+2,max(0,hy-3)),fill='#B5C66B')
    if a=='Craft':
        q.rectangle((hx-3,hy-4,hx+2,hy-2),fill='#92958B',outline=EDGE);q.line((hx,hy,hx,hy-4),fill=LIGHT)
    # Any newly drawn foreground gear occludes the head mask. Hands use the skin ramp.
    for yy in range(32):
      for xx in range(32):
       if mask.getpixel((xx,yy))[3] and im.getpixel((xx,yy))!=head_reference.getpixel((xx,yy)):
        mask.putpixel((xx,yy),(0,0,0,0))
    for yy in range(max(0,hy-1),min(32,hy+2)):
      for xx in range(max(0,hx-1),min(32,hx+2)):
       rgb=im.getpixel((xx,yy))
       if rgb[:3]==(255,240,210):mask.putpixel((xx,yy),(0,255,255,255))
       elif rgb[:3]==(217,180,124):mask.putpixel((xx,yy),(0,128,255,255))
    return im,mask
for gender in range(2):
 for wardrobe in range(8):
    atlas=Image.new('RGBA',(128,32*4*len(ACTIONS))); masks=Image.new('RGBA',atlas.size)
    for ai,a in enumerate(ACTIONS):
     for d in range(4):
      for p in range(4):
       art,mask=pose(gender,wardrobe,a,d,p); atlas.paste(art,(p*32,(ai*4+d)*32));masks.paste(mask,(p*32,(ai*4+d)*32))
    atlas.save(OUT/f'action_{gender}_{wardrobe}.png');masks.save(OUT/f'action_{gender}_{wardrobe}_appearance_mask.png')
