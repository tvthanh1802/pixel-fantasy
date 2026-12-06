from PIL import Image, ImageDraw
from pathlib import Path
import json
from PIL import ImageColor
palette=[ImageColor.getrgb(c) for c in json.loads((Path(__file__).resolve().parents[1]/"docs/art/PALETTE_BRIGHT_COZY.json").read_text())]
out=Path(__file__).resolve().parents[1]/'assets/sprites/environment/meadow'
out.mkdir(parents=True,exist_ok=True)
def art(name, size, draw):
    im=Image.new('RGBA',size); draw(ImageDraw.Draw(im))
    im.putdata([(*min(palette,key=lambda c:sum((c[i]-px[i])**2 for i in range(3))),px[3]) if px[3] else px for px in im.getdata()])
    im.save(out/(name+'.png'))
def bench(d):
    d.rectangle((3,14,28,17),fill='#514138'); d.rectangle((5,3,26,12),fill='#694735')
    d.rectangle((6,4,25,7),fill='#b77b4c'); d.rectangle((6,9,25,11),fill='#d29c60')
    d.rectangle((3,12,28,15),fill='#8d5f42'); d.line((4,12,27,12),fill='#e9bc7c',width=1)
    for x in (6,24): d.rectangle((x,16,x+2,20),fill='#49352e')
def bed(d, herb=False):
    d.polygon([(2,9),(6,5),(25,5),(30,9),(28,20),(4,20)],fill='#49382f')
    d.rectangle((4,9,27,17),fill='#996443'); d.rectangle((6,8,25,15),fill='#604638')
    for x,y in [(9,11),(16,9),(23,12),(13,15),(20,16)]:
        d.line((x,y,x,y-4),fill='#54865a',width=2)
        d.rectangle((x-2,y-3,x+1,y-2),fill='#86ae60')
        if not herb:
            d.rectangle((x-1,y-6,x+1,y-4),fill='#e1a1af');d.point((x,y-5),fill='#f8e2a9')
def bird(d):
    d.polygon([(1,5),(4,2),(8,3),(11,1),(10,6),(7,8),(3,8)],fill='#638c9a')
    d.rectangle((4,4,7,6),fill='#c3dfc8');d.point((2,4),fill='#222e3b');d.point((0,5),fill='#e6b96c')
art('bench',(32,24),bench)
art('flower_bed',(32,24),bed)
art('herb_bed',(32,24),lambda d:bed(d,True))
art('bird',(12,10),bird)
def waystone(d):
    d.polygon([(2,15),(4,5),(8,1),(13,4),(14,15)],fill='#3b5358')
    d.polygon([(4,13),(5,5),(8,3),(11,5),(12,13)],fill='#788e85')
    d.line((8,5,8,11),fill='#a5d7cf',width=1);d.line((6,7,10,7),fill='#a5d7cf',width=1)
    d.rectangle((2,14,13,15),fill='#567448')
def basket(d):
    d.rectangle((3,6,12,13),fill='#654737');d.rectangle((4,7,11,12),fill='#ba8651')
    d.line((4,9,11,9),fill='#e2b676');d.line((4,11,11,11),fill='#8d5e3d')
    for x,y in [(5,5),(8,4),(11,5)]:
        d.rectangle((x-1,y-1,x+1,y+1),fill='#cf775d');d.point((x,y-2),fill='#66935d')
art('waystone',(16,16),waystone)
art('basket',(16,16),basket)
