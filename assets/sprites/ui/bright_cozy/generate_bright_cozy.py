"""Recreate the original PixelFantasy Bright Cozy pixel UI textures (Pillow)."""
from pathlib import Path
from PIL import Image, ImageDraw

HERE = Path(__file__).resolve().parent
AETHER = HERE.parent / "aether"

def clipped_box(draw, bounds, color, cut=2):
    x0, y0, x1, y1 = bounds
    draw.polygon([(x0+cut,y0), (x1-cut,y0), (x1,y0+cut),
                  (x1,y1-cut), (x1-cut,y1), (x0+cut,y1),
                  (x0,y1-cut), (x0,y0+cut)], fill=color)

def frame(w, h, center, highlight="#f6d49a", wood="#d6a06a",
          shade="#8e5c36", outer="#503b2e", accent=None, pressed=False):
    im = Image.new("RGBA", (w,h))
    d = ImageDraw.Draw(im)
    clipped_box(d, (0,0,w-1,h-1), outer, 4)
    clipped_box(d, (1,1,w-2,h-2), shade, 3)
    clipped_box(d, (2,2,w-3,h-3), wood, 3)
    # Lit upper and left bevel, warm side grain.
    d.line((6,2,w-7,2), fill=highlight)
    d.line((3,5,3,h-7), fill=highlight)
    d.line((w-3,6,w-3,h-7), fill="#af784b")
    d.line((6,h-3,w-7,h-3), fill="#af784b")
    clipped_box(d, (5,5,w-6,h-6), shade, 2)
    clipped_box(d, (6,6,w-7,h-7), center, 1)
    # Inner inset distinct from fill; preserve 9slice seams.
    d.line((7,6,w-8,6), fill=accent or "#f1ca90")
    d.line((6,7,6,h-8), fill=accent or "#c08b59")
    d.line((7,h-7,w-8,h-7), fill=accent or "#72553e")
    if accent:
        d.line((w-7,7,w-7,h-8),fill=accent)
    # Hand-placed pixel grain near corners only; keep stretch axis seam plain.
    d.point([(4,3),(5,4),(w-5,3),(w-6,4),(4,h-4),(w-5,h-4)], fill=highlight)
    d.point([(4,6),(w-5,6),(4,h-7),(w-5,h-7)], fill=shade)
    if pressed:
        # Inverted bevel communicates a real inset, not just a color shift.
        d.line((7,6,w-8,6), fill="#684a32")
        d.line((7,h-7,w-8,h-7), fill=highlight)
    return im

roles = [
    ("#416456", "#527d65", "#304c46", "#f4d2a6"),
    ("#376b4c", "#427e54", "#2d563d", "#f7dda8"),
    ("#38677c", "#44768b", "#2d5063", "#f5dbb0"),
    ("#805043", "#995b43", "#613c33", "#ffd3a4"),
    ("#326773", "#3d7b86", "#28535d", "#f2dfa8")
]
atlas=Image.new("RGBA",(160,120))
for i,(normal,hover,pressed,hi) in enumerate(roles):
    selected=i==4
    common=dict(highlight=hi, accent="#98dfdc" if selected else None)
    for row, fill in enumerate((normal,hover,pressed)):
        atlas.paste(frame(32,24,fill,pressed=row==2,**common),(i*32,row*24))
    atlas.paste(frame(32,24,"#505a54",highlight="#b5b29c",
       wood="#8a8977",shade="#656b61",outer="#3b4741"),(i*32,72))
    # Focus is an overlay and must not obscure the actual button state.
    focus=Image.new("RGBA",(32,24))
    d=ImageDraw.Draw(focus)
    d.line([(4,1),(27,1),(30,4),(30,19),(27,22),(4,22),(1,19),(1,4),(4,1)],fill="#fff1b0",width=1)
    d.line((6,2,25,2),fill="#fffde1",width=1)
    atlas.paste(focus,(i*32,96))
atlas.save(AETHER/"button_atlas.png")
frame(32,32,"#34555a").save(AETHER/"panel_frame.png")
frame(32,32,"#446459").save(AETHER/"slot_normal.png")
frame(32,32,"#507d70",accent="#d9ead2").save(AETHER/"slot_hover.png")
frame(32,32,"#304940",pressed=True).save(AETHER/"slot_pressed.png")
frame(32,32,"#3b6b70",highlight="#fff0be",wood="#d8aa70",accent="#98dfdc").save(AETHER/"slot_selected.png")
for name,fill in (("sky","#386e88"),("moss","#445b45"),("wood","#795238")):
    frame(32,32,fill).save(HERE/("hub_"+name+".png"))

# 12px icons: broad dark silhouette, warm luminous highlights and distinct colors.
def icon(drawer):
    im=Image.new("RGBA",(12,12)); d=ImageDraw.Draw(im); drawer(d);return im
INK="#493d32"; GOLD="#e2a74f"; LIT="#fff1c1"; BLUE="#78c6db"; MOSS="#83bc71"
def play(d):
    d.polygon([(2,1),(10,6),(2,11)],fill=INK); d.polygon([(3,3),(8,6),(3,9)],fill=LIT)
def sprout(d):
    d.line((6,11,6,4),fill=INK,width=3);d.line((6,10,6,5),fill="#72a854")
    d.polygon([(1,1),(5,2),(6,6),(3,7),(1,4)],fill=INK)
    d.polygon([(2,2),(5,3),(5,5),(3,5)],fill=MOSS)
    d.polygon([(11,0),(11,4),(8,7),(6,6),(7,3)],fill=INK)
    d.polygon([(10,1),(10,4),(8,5),(7,5),(8,3)],fill="#afd485")
def gear(d):
    for rect in [(4,0,7,11),(0,4,11,7),(1,1,3,3),(8,8,10,10),(1,8,3,10),(8,1,10,3)]:
        d.rectangle(rect,fill=INK)
    d.ellipse((1,1,10,10),fill=INK)
    for rect in [(5,0,6,11),(0,5,11,6),(2,2,3,3),(8,8,9,9),(2,8,3,9),(8,2,9,3)]:
        d.rectangle(rect,fill=GOLD)
    d.ellipse((2,2,9,9), fill=LIT)
    d.ellipse((4,4,7,7), fill="#716044");d.rectangle((5,5,6,6),fill="#34504c")
def door(d):
    d.rectangle((0,0,7,11),fill=INK); d.rectangle((1,1,6,10),fill="#d8a36c")
    d.line((2,2,2,9),fill=LIT);d.line((5,6,8,6),fill=INK,width=3)
    d.polygon([(7,2),(11,6),(7,10)],fill=INK);d.line((6,6,9,6),fill=LIT)
    d.polygon([(8,4),(10,6),(8,8)],fill=LIT)
def save(d):
    d.polygon([(1,0),(9,0),(11,2),(11,11),(0,11),(0,1)],fill=INK)
    d.rectangle((1,1,9,10),fill="#638899")
    d.rectangle((3,1,8,4),fill=LIT);d.rectangle((6,1,7,3),fill=INK)
    d.rectangle((2,6,9,10),fill=LIT);d.line((4,8,7,8),fill=INK)
def bag(d):
    d.rectangle((3,0,8,3),fill=INK);d.rectangle((4,1,7,2),fill="#d2a265")
    clipped_box(d,(0,2,11,11),INK,2);clipped_box(d,(1,3,10,10),"#c89053",1)
    d.rectangle((2,3,9,6),fill="#eab96e");d.line((2,3,8,3),fill=LIT)
    d.rectangle((4,5,7,8),fill=INK);d.rectangle((5,6,6,7),fill=GOLD)
    d.line((2,9,9,9),fill="#8e603d")
def check(d):
    d.line([(1,5),(4,9),(10,2)],fill=INK,width=4);d.line([(1,5),(4,8),(10,2)],fill="#b7e39d",width=2)
def back(d):
    d.polygon([(0,6),(6,0),(6,3),(11,3),(11,9),(6,9),(6,11)],fill=INK)
    d.polygon([(2,6),(5,3),(5,5),(10,5),(10,7),(5,7),(5,9)],fill=LIT)
def map_icon(d):
    d.polygon([(0,1),(4,2),(7,0),(11,2),(11,10),(7,9),(4,11),(0,10)],fill=INK)
    d.polygon([(1,2),(4,3),(7,1),(10,3),(10,9),(7,8),(4,10),(1,9)],fill=LIT)
    d.line([(2,7),(4,5),(7,7),(9,5)],fill="#549b8d",width=2)
    d.point((3,3),fill="#985e40");d.point((8,4),fill="#985e40")
def book(d):
    d.polygon([(0,1),(5,2),(6,2),(11,1),(11,10),(6,11),(5,11),(0,10)],fill=INK)
    d.rectangle((1,2,5,9),fill=LIT);d.rectangle((6,2,10,9),fill="#e8c88a")
    for y in (4,6,8):
        d.line((2,y,4,y),fill="#a57b4f");d.line((7,y,9,y),fill="#ad7c53")
    d.line((5,2,6,10),fill=INK)
def hand(d):
    d.polygon([(2,6),(3,4),(4,5),(4,1),(7,1),(7,4),(9,4),(11,6),(10,11),(5,11)],fill=INK)
    d.polygon([(3,6),(5,6),(5,2),(6,2),(6,6),(8,5),(10,6),(9,10),(6,10)],fill=LIT)
    d.point((8,9),fill=GOLD)
def sun(d):
    for p in [(5,0),(6,0),(5,11),(6,11),(0,5),(0,6),(11,5),(11,6),(1,1),(10,1),(1,10),(10,10)]:
        d.point(p,fill="#fdd875")
    d.ellipse((2,2,9,9),fill=INK);d.ellipse((3,3,8,8),fill="#f5bc4e");d.point((4,4),fill="#fff6cd")
def coin(d):
    d.ellipse((1,1,10,10),fill="#805233");d.ellipse((2,2,9,9),fill=GOLD)
    d.ellipse((3,2,8,8),outline="#ffe9a4");d.line((4,5,7,5),fill="#8d6034",width=2);d.point((3,3),fill=LIT)
def cloud(d):
    d.ellipse((1,5,7,9),fill="#405a63");d.ellipse((4,2,10,9),fill="#405a63");d.rectangle((2,6,10,9),fill="#405a63")
    d.ellipse((2,5,6,8),fill="#f9f4df");d.ellipse((5,3,9,8),fill="#f9f4df");d.rectangle((3,6,9,8),fill="#f9f4df")
def rain(d):
    cloud(d)
    d.point((2,10),fill=BLUE);d.point((5,11),fill=BLUE);d.point((8,10),fill=BLUE)
def moon(d):
    d.ellipse((1,1,10,10),fill=INK);d.ellipse((2,2,9,9),fill="#f6e1a1")
    d.ellipse((5,0,11,7),fill=(0,0,0,0));d.point((2,4),fill=LIT);d.point((10,9),fill="#ffefac")
def heart(d):
    d.polygon([(5,2),(2,0),(0,2),(0,5),(5,11),(11,5),(11,2),(9,0),(6,2)],fill=INK)
    d.polygon([(5,3),(2,1),(1,2),(1,5),(5,9),(10,5),(10,2),(9,1),(6,3)],fill="#e4776c")
    d.line((2,3,3,3),fill="#ffd4c7")
def quest(d):
    d.polygon([(5,0),(11,5),(6,11),(0,6)],fill=INK)
    d.polygon([(5,2),(9,5),(6,9),(2,6)],fill=GOLD)
    d.polygon([(5,3),(8,5),(6,8),(3,6)],fill=LIT)
def bolt(d):
    d.polygon([(6,0),(2,6),(5,6),(3,11),(10,4),(7,4),(9,0)],fill=INK)
    d.polygon([(6,1),(4,5),(6,5),(5,8),(8,5),(7,5),(8,1)],fill="#f7cd61")
def save_icons(path, painters):
    im=Image.new("RGBA",(12*len(painters),12))
    for i,painter in enumerate(painters): im.paste(icon(painter),(12*i,0))
    im.save(path)
save_icons(AETHER/"icon_atlas.png",(play,sprout,gear,door,save,bag,check,back,map_icon,book,hand))
save_icons(HERE/"hud_icons.png",(sun,coin,sprout,cloud,rain,moon,heart,quest,bolt))
