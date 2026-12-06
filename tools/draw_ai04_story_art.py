"""Original pixel art for the First Flow journal. Requires Pillow."""
from pathlib import Path
import json
import random
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[1]
P = json.loads((ROOT / "docs/art/bright_cozy_palette.json").read_text())
UI = ROOT / "assets/sprites/ui"

def banner(restored, variant=0):
    im = Image.new("RGBA", (208,92), P[12])
    d = ImageDraw.Draw(im)
    r = random.Random(42 + variant)
    def rect(box,c): d.rectangle(box,fill=P[c])
    def poly(points,c): d.polygon(points,fill=P[c])
    def line(points,c,w=1): d.line(points,fill=P[c],width=w)
    rect((0,0,207,91),0)
    rect((3,3,204,88),20)
    rect((4,4,203,37),23)
    rect((4,20,203,42),22)
    d.ellipse((151,7,171,27),fill=P[9])
    for x in range(-20,205,27):
        poly([(x,43),(x+19,12+r.randrange(13)),(x+42,43)],20)
    for x in range(-8,208,15):
        h=r.randrange(14,29)
        poly([(x-9,49),(x,49-h),(x+9,49)],13)
        poly([(x-5,42),(x,49-h),(x+4,42)],14)
    rect((4,44,203,88),14)
    rect((4,64,203,88),13)
    for _ in range(100):
        x,y=r.randrange(5,203),r.randrange(46,88)
        rect((x,y,x+1,y),15 if y<64 else 14)
    # Water channel runs from distant village through the foreground garden.
    poly([(86,43),(108,43),(115,57),(150,72),(166,88),(91,88),(94,75),(77,62)],6)
    poly([(90,44),(104,44),(111,58),(144,74),(155,88),(99,88),(101,74),(82,62)],19 if restored else 1)
    poly([(94,45),(101,45),(105,58),(137,75),(147,88),(108,88),(108,74),(88,61)],21 if restored else 7)
    for x,y,w in [(95,49,7),(92,60,8),(117,75,12),(122,84,17)]:
        line([(x,y),(x+w,y)],23 if restored else 3)
    # Stone lining and broken sediment give the channel a constructed look.
    for x,y in [(85,46),(82,52),(78,59),(84,65),(91,70),(92,79),(92,85),
                (109,47),(113,54),(119,61),(130,68),(145,76),(156,85)]:
        rect((x,y,x+4,y+2),0)
        rect((x,y,x+3,y+1),3)
    # Cottage silhouette and roof.
    rect((17,35,62,65),0);rect((20,37,59,63),3)
    poly([(12,38),(38,17),(67,38)],0)
    poly([(17,35),(38,21),(61,35)],7)
    line([(25,29),(49,29)],3);line([(20,34),(56,34)],3)
    for y in (25,29,33):
        for x in range(23,57,8):
            if abs(x-38)<(y-18):
                line([(x,y),(x+3,y)],1)
    for x in (21,39,58):
        line([(x,38),(x,63)],6)
    rect((24,42,36,53),1);rect((26,44,34,51),9);line([(30,44),(30,51)],6)
    rect((44,43,55,63),1);rect((46,45,53,63),7);rect((51,54,51,55),9)
    # Shrine, rune and stone steps.
    rect((157,35,187,64),0);rect((160,37,184,62),20)
    poly([(154,37),(172,23),(190,37)],18)
    poly([(159,34),(172,27),(185,34)],21)
    rect((166,42,178,56),18)
    line([(172,44),(168,49),(172,54),(176,49),(172,44)],22 if restored else 3)
    rect((155,64,189,66),6);rect((151,67,193,69),3)
    for x,y in [(12,57),(66,57),(69,66),(151,55),(194,60),(143,52),(35,69)]:
        rect((x,y,x+5,y+3),12)
        rect((x+1,y-2,x+4,y),15)
        rect((x+2,y-2,x+3,y-1),9)
    # Moonroot garden beds.
    for bx,by in [(8,72),(50,75),(165,75)]:
        rect((bx,by,min(bx+34,201),84),1)
        line([(bx,by),(min(bx+34,201),by)],3)
        for x in range(bx+5,min(bx+32,201),8):
            line([(x,by+8),(x,by+3)],15)
            line([(x-2,by+4),(x,by+6),(x+2,by+3)],16)
            if restored: rect((x-1,by+1,x+1,by+3),23)
    if restored:
        for x,y in [(85,55),(115,66),(143,80),(172,42)]:
            line([(x-2,y),(x+2,y)],23);line([(x,y-2),(x,y+2)],23)
    # Inset rim, kept clear of 80px centered viewport crop.
    d.rectangle((3,3,204,88),outline=P[3])
    return im

def icon(book):
    im=Image.new("RGBA",(32,32));d=ImageDraw.Draw(im)
    def poly(points,c): d.polygon(points,fill=P[c])
    def rect(box,c): d.rectangle(box,fill=P[c])
    def line(points,c,w=1): d.line(points,fill=P[c],width=w)
    if book:
        poly([(5,4),(22,2),(28,7),(28,26),(9,30),(4,26)],0)
        poly([(7,5),(22,4),(26,8),(26,24),(9,27),(6,24)],7)
        poly([(9,7),(22,6),(24,9),(24,22),(10,25)],12)
        line([(9,7),(9,25)],3,2)
        poly([(17,10),(21,15),(17,21),(13,15)],18)
        line([(17,11),(20,15),(17,19),(14,15),(17,11)],22)
        rect((17,14,17,16),23)
        line([(10,27),(25,24)],5,2)
        rect((20,24,22,29),10)
    else:
        poly([(6,4),(24,4),(27,8),(24,12),(24,24),(27,27),(23,30),(5,28),(3,24),(7,20),(7,11),(4,8)],0)
        rect((8,7,22,25),4);rect((9,9,21,23),5)
        rect((5,5,24,8),3);rect((6,25,25,28),3)
        for y in (11,14,17): line([(10,y),(20,y)],7)
        poly([(15,18),(20,18),(22,22),(19,25),(15,24),(13,21)],10)
        rect((16,20,19,22),11);rect((17,21,18,22),9)
    return im

if __name__ == "__main__":
    import argparse
    p=argparse.ArgumentParser();p.add_argument("--preview",type=Path);args=p.parse_args()
    if args.preview:
        sheet=Image.new("RGBA",(416,92*4),P[0])
        for variant in range(4):
            for restored in (False,True): sheet.paste(banner(restored,variant),(208*restored,92*variant))
        sheet.resize((832,736),Image.Resampling.NEAREST).save(args.preview)
    else:
        banner(False).save(UI/"journal_art.png")
        banner(True).save(UI/"restored_garden_journal.png")
        icon(True).save(UI/"memory/journal.png")
        icon(False).save(UI/"requests/scroll.png")
