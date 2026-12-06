from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'assets/sprites/ui'
im=Image.new('RGBA',(268,42));d=ImageDraw.Draw(im)
font=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf',24)
text='PIXELFANTASY'
x=(268-d.textlength(text,font=font))/2
d.text((round(x),5),text,font=font,fill='#FFF0D2',stroke_width=2,stroke_fill='#492C1F')
d.text((round(x),4),text,font=font,fill='#F6D889',stroke_width=1,stroke_fill='#794B32')
d.line((30,35,238,35),fill='#D9B47C',width=1)
d.polygon([(134,30),(138,35),(134,40),(130,35)],fill='#337378',outline='#FFF0D2')
for x,sgn in [(18,1),(250,-1)]:
    for y in (12,21,30):
        d.polygon([(x,y),(x+sgn*7,y-4),(x+sgn*5,y+3)],fill='#768A43',outline='#344D32')
im.save(OUT/'pixelfantasy_logo_v41.png')
# Regrade background rather than changing layout/menu contrast; preserve original source.
src=Image.open(OUT/'title_background.png').convert('RGBA')
for y in range(src.height):
    for x in range(src.width):
        r,g,b,a=src.getpixel((x,y));l=(r+g+b)//3
        w=max(0,min(1,(x-110)/110))*max(0,min(1,(l-40)/100))
        src.putpixel((x,y),(min(255,round(r+8*w)),min(255,round(g+5*w)),max(0,round(b-3*w)),a))
src.save(OUT/'title_background_v41.png')
