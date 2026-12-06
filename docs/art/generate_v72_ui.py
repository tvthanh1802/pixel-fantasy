"""Original Bright Cozy pixel UI. Run with Pillow from any directory."""
from pathlib import Path
from PIL import Image, ImageDraw
import json
ROOT = Path(__file__).resolve().parents[2]
P = json.loads((ROOT/'docs/art/bright_cozy_palette.json').read_text())
UI = ROOT/'assets/sprites/ui'
def canvas(w,h):
    im=Image.new('RGBA',(w,h)); return im,ImageDraw.Draw(im)
def rect(d,box,c): d.rectangle(box,fill=P[c])
def line(d,points,c): d.line(points,fill=P[c])
def poly(d,points,c): d.polygon(points,fill=P[c])
def save(im,name): im.save(UI/name,optimize=True)
def frame(w,h,fill,wood=True,leaves=True,slim=False):
    im,d=canvas(w,h)
    b=3 if slim else 7
    poly(d,[(3,0),(w-4,0),(w-1,3),(w-1,h-4),(w-4,h-1),(3,h-1),(0,h-4),(0,3)],0)
    rect(d,(3,1,w-4,h-2),2 if wood else 12)
    rect(d,(1,3,w-2,h-4),2 if wood else 12)
    rect(d,(3,2,w-4,2),9);rect(d,(2,3,2,h-4),8)
    rect(d,(3,h-3,w-4,h-3),1);rect(d,(w-3,3,w-3,h-4),1)
    rect(d,(b,b,w-1-b,h-1-b),fill)
    if not slim:
        line(d,[(5,5),(w-6,5),(w-6,h-6)],8)
        line(d,[(5,6),(5,h-6),(w-6,h-6)],1)
        line(d,[(7,7),(w-8,7)],14 if fill==12 else 3)
        for x,y in [(4,4),(w-5,4),(4,h-5),(w-5,h-5)]:
            rect(d,(x-1,y-1,x+1,y+1),1);rect(d,(x,y,x,y),9)
        if leaves:
            for x,y,sx,sy in [(1,1,1,1),(w-2,1,-1,1),(1,h-2,1,-1),(w-2,h-2,-1,-1)]:
                def t(a,b): return (x+a*sx,y+b*sy)
                poly(d,[t(0,6),t(1,2),t(4,0),t(6,1),t(5,4),t(2,6)],0)
                poly(d,[t(1,5),t(2,2),t(5,1),t(4,4)],14)
                line(d,[t(2,4),t(4,2)],16)
                poly(d,[t(2,6),t(6,3),t(7,5),t(5,7)],12)
                line(d,[t(3,6),t(6,5)],15)
    return im
for name,w,h,fill,wood,leaves,slim in [
 ('frame_wood',48,48,12,True,True,False),('frame_moss',48,48,12,False,True,False),
 ('card_moss',48,48,13,False,False,False),('header_plaque',64,24,1,True,True,False),
 ('frame_sky',48,48,18,False,False,False),('hud_compact',48,48,12,True,False,True),
 ('tooltip_frame',48,48,12,True,False,False),('search_field',32,24,12,False,False,True),
 ('meadow_card',48,48,13,True,True,False)]:
    save(frame(w,h,fill,wood,leaves,slim),'management/'+name+'.png')
def slot(state):
    im,d=canvas(32,32)
    if state=='focus':
        for x,y,sx,sy in [(0,0,1,1),(31,0,-1,1),(0,31,1,-1),(31,31,-1,-1)]:
            line(d,[(x+sx,y+sy*8),(x+sx,y+sy),(x+sx*8,y+sy)],5)
            line(d,[(x+sx*2,y+sy*7),(x+sx*2,y+sy*2),(x+sx*7,y+sy*2)],8)
        return im
    edge={'normal':14,'hover':16,'pressed':8,'selected':9,'disabled':13}[state]
    fill=13 if state=='hover' else 12
    poly(d,[(3,0),(28,0),(31,3),(31,28),(28,31),(3,31),(0,28),(0,3)],0)
    rect(d,(3,1,28,30),edge);rect(d,(1,3,30,28),edge)
    rect(d,(3,3,28,28),fill)
    line(d,[(4,4),(27,4)],15 if state=='hover' else 13)
    if state=='selected': line(d,[(2,5),(2,2),(29,2),(29,5)],5)
    return im
for state in ['normal','hover','pressed','selected','disabled','focus']:
    save(slot(state),'management/slot_'+state+'.png')
# Five variants x five states; focus is a transparent overlay.
atlas=Image.new('RGBA',(160,120))
for col,(fill,edge) in enumerate([(12,14),(1,9),(13,15),(1,10),(12,9)]):
    for row in range(5):
        im,d=canvas(32,24)
        if row==4:
            for x,y,sx,sy in [(0,0,1,1),(31,0,-1,1),(0,23,1,-1),(31,23,-1,-1)]:
                line(d,[(x+sx,y+sy*6),(x+sx,y+sy),(x+sx*6,y+sy)],5)
        else:
            e=13 if row==3 else 5 if row==1 else edge
            f=0 if row==3 else 1 if row==2 else fill
            poly(d,[(3,1),(28,1),(31,4),(31,20),(28,23),(3,23),(0,20),(0,4)],0)
            rect(d,(3,2,28,21),e);rect(d,(1,4,30,19),e)
            rect(d,(3,4,28,19),f)
            line(d,[(4,5),(27,5)],2 if f==1 else 13)
            line(d,[(4,18),(27,18)],0)
        atlas.paste(im,(col*32,row*24))
save(atlas,'aether/button_atlas.png')
