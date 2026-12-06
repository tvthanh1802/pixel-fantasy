from PIL import Image, ImageDraw
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'assets/sprites/combat'
out.mkdir(parents=True,exist_ok=True)
P=['#344D32','#506933','#768A43','#95A034','#B5C66B','#D4DF9A','#406554','#507252','#2E1A14','#492C1F','#794B32','#AE794C','#D9B47C','#A34C32','#D96E41','#F0A16A','#434650','#676A70','#92958B','#B9B7AC','#DED6BB','#FFF0D2','#E8B85D','#F6D889','#244B57','#337378','#4B9295','#75B7B7','#A5D7CF','#DDF5EA','#77689B','#B9A4DA']
def canvas(n): 
    im=Image.new('RGBA',(n,n)); return im, ImageDraw.Draw(im)
def poly(d,coords,c): d.polygon(coords,fill=P[c])
def rect(d,coords,c): d.rectangle(coords,fill=P[c])
def line(d,coords,c,w=1): d.line(coords,fill=P[c],width=w)
def slime(row,frame):
    im,d=canvas(32)
    heights=[[15,16,17,16],[14,18,20,16],[18,16,14,19],[13,14,15,16]]
    widths=[[22,22,20,22],[24,20,18,22],[20,22,24,20],[24,24,22,22]]
    h,w=heights[row][frame],widths[row][frame]; x=16-w//2; r=x+w-1; bottom=29
    top=bottom-h+1; y=top
    # Body contour with flat stepped pixel clusters and stable foot anchor.
    poly(d,[(x+5,y),(r-5,y),(r-2,y+3),(r,y+7),(r,bottom-3),(r-3,bottom),(x+3,bottom),(x,bottom-3),(x,y+7),(x+2,y+3)],0)
    poly(d,[(x+5,y+1),(r-5,y+1),(r-2,y+4),(r-1,y+7),(r-1,bottom-4),(r-3,bottom-1),(x+3,bottom-1),(x+1,bottom-4),(x+1,y+7),(x+3,y+4)],2)
    poly(d,[(x+5,y+2),(r-5,y+2),(r-2,y+5),(r-2,bottom-6),(r-5,bottom-4),(x+3,bottom-4),(x+2,bottom-7),(x+3,y+5)],4)
    poly(d,[(x+5,y+3),(x+8,y+2),(x+10,y+3),(x+8,y+5),(x+4,y+7),(x+3,y+6)],5)
    rect(d,(x+4,bottom-2,r-4,bottom-1),1)
    # Leaf sprout, no detached pixels except warning accents.
    line(d,[(16,y+1),(16,y-3)],0)
    leaf=[(16,y-3),(19,y-5),(23,y-5),(22,y-3),(19,y-1),(16,y-1)]
    poly(d,leaf,0);poly(d,[(17,y-3),(20,y-4),(22,y-4),(20,y-2),(17,y-2)],3)
    # facial cues and warm cheek colors
    eyes=y+8 if h>15 else y+6
    if row==2:
        line(d,[(11,eyes-1),(13,eyes),(13,eyes+2)],8,1);line(d,[(20,eyes-1),(18,eyes),(18,eyes+2)],8,1)
        rect(d,(15,eyes+3,16,eyes+3),8)
        # amber warning flecks (not necessary to infer state: hostile face & crouch)
        if frame>=1:
            rect(d,(4,8,5,10),22);rect(d,(25,7,26,9),22);rect(d,(15,2,16,3),23)
    elif row==3:
        line(d,[(11,eyes+1),(13,eyes+1)],0);line(d,[(18,eyes+1),(20,eyes+1)],0)
        rect(d,(15,eyes+3,17,eyes+3),0)
    else:
        rect(d,(11,eyes,12,eyes+2),8);rect(d,(19,eyes,20,eyes+2),8)
        rect(d,(15,eyes+3,16,eyes+3),0)
        rect(d,(9,eyes+3,10,eyes+3),15);rect(d,(21,eyes+3,22,eyes+3),15)
    return im
def guardian(row,f):
    im,d=canvas(48)
    # The feet stay fixed at y=45, body/head change pose by state.
    lift = ([0,0,1,0],[0,1,2,1],[0,1,2,3],[-3,-2,-1,0],[-2,-1,0,-1])[row][f]
    y=12-lift; torso=23-lift
    # Feet, shins, arms, blocky armor contours.
    for x in [12,27]:
        poly(d,[(x+2,32),(x+9,32),(x+11,36),(x+11,44),(x+9,45),(x,45),(x-1,42),(x,36)],16)
        poly(d,[(x+2,34),(x+8,34),(x+9,39),(x+8,43),(x+1,43),(x+1,38)],18)
        rect(d,(x+1,42,x+8,44),17);rect(d,(x+2,35,x+7,36),19)
    spread=1 if row==2 and f>=2 else 0
    for x in [5-spread,35+spread]:
        poly(d,[(x+2,20-lift),(x+8,19-lift),(x+10,23-lift),(x+9,33-lift),(x+7,37-lift),(x+1,36-lift),(x,30-lift),(x,24-lift)],16)
        poly(d,[(x+2,21-lift),(x+7,20-lift),(x+8,23-lift),(x+7,33-lift),(x+5,35-lift),(x+2,34-lift),(x+1,28-lift)],18)
        rect(d,(x+1,23-lift,x+5,25-lift),19);rect(d,(x+2,32-lift,x+7,33-lift),17)
    poly(d,[(13,torso-4),(34,torso-4),(38,torso+1),(35,torso+10),(30,torso+14),(17,torso+14),(12,torso+10),(9,torso+1)],16)
    poly(d,[(14,torso-3),(33,torso-3),(36,torso+1),(33,torso+10),(29,torso+12),(18,torso+12),(14,torso+9),(11,torso+1)],18)
    poly(d,[(14,torso-3),(33,torso-3),(35,torso),(31,torso+2),(15,torso+2),(12,torso)],20)
    rect(d,(16,torso+10,31,torso+12),17)
    # Head mask; squat rounded stone silhouette.
    poly(d,[(17,y-4),(30,y-4),(33,y),(34,y+7),(30,y+11),(17,y+11),(13,y+7),(14,y)],16)
    poly(d,[(18,y-3),(29,y-3),(32,y),(32,y+7),(29,y+9),(18,y+9),(15,y+6),(15,y)],19)
    poly(d,[(18,y-3),(29,y-3),(31,y),(25,y+2),(16,y+1)],20)
    rect(d,(18,y+4,29,y+7),16)
    if row==0: eye=17; core=17; highlight=18
    elif row==2: eye=22; core=14; highlight=23
    elif row==3: eye=26; core=25; highlight=27
    else: eye=28; core=26; highlight=29
    rect(d,(19,y+5,21,y+5),eye);rect(d,(26,y+5,28,y+5),eye)
    # Chest crystal and gilded socket
    poly(d,[(24,torso-1),(30,torso+5),(24,torso+11),(18,torso+5)],16)
    poly(d,[(24,torso),(29,torso+5),(24,torso+10),(19,torso+5)],22)
    poly(d,[(24,torso+1),(28,torso+5),(24,torso+9),(20,torso+5)],core)
    poly(d,[(24,torso+2),(24,torso+7),(21,torso+5)],highlight)
    # moss on left and right shoulders
    for x,dy in [(8,0),(31,1)]:
        poly(d,[(x,20-lift+dy),(x+2,17-lift+dy),(x+7,17-lift+dy),(x+9,20-lift+dy),(x+6,22-lift+dy),(x+3,21-lift+dy)],0)
        rect(d,(x+2,18-lift+dy,x+6,19-lift+dy),2);rect(d,(x+3,18-lift+dy,x+5,18-lift+dy),4)
    if row==2:
        for x,z in [(7,8),(38,9),(23,3)]:
            if f>=1: line(d,[(x,z),(x,z+2)],22,2)
        if f>=2:
            rect(d,(2,17,3,19),23);rect(d,(44,17,45,19),23)
    if row==4:
        for x,z in [(10,18-lift),(36,19-lift),(24,y-4)]:
            rect(d,(x,z,x+2,z),21);rect(d,(x+1,z-1,x+1,z+1),21);rect(d,(x+1,z,x+1,z),22)
    return im
def spark(row,f):
    im,d=canvas(16); cx=cy=8
    main=[22,22,27][row]; bright=[23,21,29][row]; shade=[14,10,25][row]
    if row==2:
        radius=[2,4,6,7][f]
        for x,y in [(8-radius,8),(8+radius,8),(8,8-radius),(8,8+radius)]:
            if 0<=x<16 and 0<=y<16: rect(d,(x,y,min(15,x+1),min(15,y+1)),main)
        if f<3:
            poly(d,[(8,8-radius),(8+radius,8),(8,8+radius),(8-radius,8)],shade)
            poly(d,[(8,9-radius),(7+radius,8),(8,7+radius),(9-radius,8)],main)
            rect(d,(7,7,9,9),bright)
    else:
        length=[2,4,6,7][f]
        if f<3:
            line(d,[(cx-length,cy),(cx+length,cy)],shade,3)
            line(d,[(cx,cy-length),(cx,cy+length)],shade,3)
            line(d,[(cx-length,cy),(cx+length,cy)],main,1)
            line(d,[(cx,cy-length),(cx,cy+length)],main,1)
            rect(d,(7,7,9,9),bright)
        if f>=1:
            for dx,dy in [(1,1),(-1,1),(1,-1),(-1,-1)]:
                pos=(cx+dx*(length-1),cy+dy*(length-1))
                rect(d,(pos[0],pos[1],pos[0],pos[1]),bright if f<3 else main)
    return im
def sheet(name,n,rows,fn):
    im=Image.new('RGBA',(4*n,rows*n))
    for row in range(rows):
        for f in range(4): im.paste(fn(row,f),(f*n,row*n))
    im.save(out/name)
    return im
s=sheet('slime_enemy_frames.png',32,4,slime)
g=sheet('guardian_enemy_frames.png',48,5,guardian)
v=sheet('combat_impact_frames.png',16,3,spark)
