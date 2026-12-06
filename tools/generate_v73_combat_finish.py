from PIL import Image, ImageDraw, ImageColor
from pathlib import Path
root=Path(__file__).resolve().parents[1]
out=root/'assets/sprites/combat'
P=['#344D32','#506933','#768A43','#95A034','#B5C66B','#D4DF9A','#406554','#507252','#2E1A14','#492C1F','#794B32','#AE794C','#D9B47C','#A34C32','#D96E41','#F0A16A','#434650','#676A70','#92958B','#B9B7AC','#DED6BB','#FFF0D2','#E8B85D','#F6D889','#244B57','#337378','#4B9295','#75B7B7','#A5D7CF','#DDF5EA','#77689B','#B9A4DA']
def frame(n):
    i=Image.new('RGBA',(n,n));return i,ImageDraw.Draw(i)
def p(d,xy,c):d.polygon(xy,fill=P[c])
def r(d,xy,c):d.rectangle(xy,fill=P[c])
def l(d,xy,c,w=1):d.line(xy,fill=P[c],width=w)
def sheet(name,n,rows,fn):
    im=Image.new('RGBA',(4*n,rows*n))
    for row in range(rows):
        for f in range(4):im.paste(fn(row,f),(f*n,row*n))
    im.save(out/name);return im
def projectile(row,f):
    im,d=frame(32)
    if row<2:
        # tip at (16,16), shaft behind it; no offset to collision centre
        tail=2 if row else 5
        l(d,[(tail,16),(14,16)],8,3);l(d,[(tail,16),(14,16)],12,1)
        p(d,[(11,12),(16,16),(11,20),(12,16)],10)
        p(d,[(12,13),(16,16),(12,19),(13,16)],23 if row else 20)
        p(d,[(tail,13),(tail+5,14),(tail+7,16),(tail+5,18),(tail,19),(tail+2,16)],22 if row else 12)
        if row:
            for x,y in [(3+f,10),(8+f,22),(11,8+f)]:r(d,(x,y,x+1,y+1),23)
    else:
        rad=4 if row==2 else 7
        p(d,[(16-rad,16),(16,16-rad),(16+rad,16),(16,16+rad)],24)
        p(d,[(16-rad+1,16),(16,17-rad),(15+rad,16),(16,15+rad)],26)
        p(d,[(16-rad+2,16),(16,18-rad),(14+rad,16),(16,14+rad)],28)
        r(d,(15,15,17,17),29)
        for i in range(3 if row==2 else 5):
            x=5+((i*7+f*3)%19);y=8+((i*11+f*2)%16)
            if abs(x-16)+abs(y-16)>rad:r(d,(x,y,x,y),27 if row==2 else 29)
    return im
def cue(row,f):
    im,d=frame(32);colors=[(10,22,23),(10,22,21),(25,27,29),(13,22,21)]
    shade,main,hi=colors[row]; pts=[(16,3),(25,7),(28,16),(25,24),(16,28),(7,24),(4,16),(7,7)]
    if row==3: # counter flash with crossed angular ribbons
        for k in range(2):
            x=3+f*2; y=6+k*10
            p(d,[(x,y+5),(x+11,y),(x+18,y+2),(x+9,y+3),(x+3,y+7)],shade)
            l(d,[(x+2,y+5),(x+11,y+1),(x+17,y+2)],main,2)
        r(d,(14,14,18,18),hi)
    else:
        for i in range(f+1):
            k=i*2;l(d,[pts[k],pts[(k+1)%8],pts[(k+2)%8]],shade,3)
            l(d,[pts[k],pts[(k+1)%8],pts[(k+2)%8]],main,1)
        for k in range(f+1):
            x,y=pts[k*2];r(d,(x-1,y-1,x+1,y+1),hi)
        if f==3:
            for x,y in [(16,1),(30,16),(16,30),(1,16)]:r(d,(x,y,x,y),hi)
    return im
def practice():
    im,d=frame(64)
    # flat stepping pattern, two timber direction signs, leaves in corners
    p(d,[(7,13),(56,13),(60,18),(60,50),(56,54),(7,54),(3,50),(3,18)],10)
    p(d,[(8,14),(55,14),(59,19),(59,49),(55,53),(8,53),(4,49),(4,19)],12)
    for y in range(19,52,8):
        for x in range(8,55,8):r(d,(x,y,x+4,y),11)
    for x in (8,55):
        r(d,(x-2,9,x+2,17),9);r(d,(x-4,7,x+4,11),10);r(d,(x-3,7,x+3,8),22)
    # rings / firing markers embedded in the flat mat
    d.ellipse((18,19,46,47),outline=P[10],width=1)
    d.ellipse((24,25,40,41),outline=P[22],width=1)
    for x in [10,52]:
        for y in [45,48]:
            p(d,[(x-3,y),(x,y-3),(x+3,y),(x,y+2)],1);r(d,(x,y-1,x+1,y),4)
    return im
a=sheet('projectile_frames.png',32,4,projectile)
b=sheet('combat_cue_frames.png',32,4,cue)
c=practice();c.save(out/'practice_court.png')
# Exact swaps of leaf/gel colours only; preserve silhouettes/alpha/amber telegraph.
base=Image.open(out/'slime_enemy_frames.png').convert('RGBA')

# indices for old: dark green, medium dark, green, olive, pale, palest
for name in ['summer','autumn','winter']:
    old=[0,1,2,3,4,5];new=([0,1,3,4,5,21] if name=='summer' else [9,10,13,14,15,23] if name=='autumn' else [24,25,26,27,28,29])
    table={ImageColor.getrgb(P[i]):ImageColor.getrgb(P[j]) for i,j in zip(old,new)}
    variant=base.copy();variant.putdata([(*table.get(px[:3],px[:3]),px[3]) for px in base.getdata()]);variant.save(out/f'slime_enemy_{name}.png')
