"""Original Bright Cozy 16x16 status glyphs; pixel-aligned, no external art."""
from pathlib import Path
from PIL import Image, ImageDraw
root=Path(__file__).resolve().parents[1]/'assets/sprites/ui/qa_feedback'
root.mkdir(parents=True,exist_ok=True)
for name,base,light in [('saved','#2D563D','#AFD485'),('warning','#8E5C36','#EBC56F'),('error','#B96C50','#FFF1C1')]:
    im=Image.new('RGBA',(16,16));d=ImageDraw.Draw(im)
    d.polygon([(5,1),(10,1),(14,5),(14,10),(10,14),(5,14),(1,10),(1,5)],fill='#503B2E')
    d.polygon([(5,2),(10,2),(13,5),(13,10),(10,13),(5,13),(2,10),(2,5)],fill=base)
    d.line([(2,5),(5,2),(10,2)],fill=light)
    if name=='saved': d.line([(4,8),(6,10),(11,5)],fill=light,width=2)
    elif name=='warning':
        d.rectangle((7,4,8,8),fill=light);d.rectangle((7,10,8,11),fill=light)
    else:
        d.line([(5,5),(10,10)],fill=light,width=2);d.line([(10,5),(5,10)],fill=light,width=2)
    im.save(root/(name+'.png'))
