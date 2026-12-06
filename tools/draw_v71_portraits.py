"""Legacy 64px prototype portraits. Never overwrite production portraits by default."""
from pathlib import Path
import sys
if "--legacy-overwrite" not in sys.argv:
    raise SystemExit("Legacy prototype generator: use import_v71_alden_portraits.py for production Alden; explicit --legacy-overwrite required.")
from PIL import Image,ImageDraw
root=Path(__file__).resolve().parents[1]/'assets/sprites/npc'
for name,hair,cloth,skin in [('elara','#AE794C','#768A43','#FFF0D2'),('garrick','#794B32','#794B32','#D9B47C'),('lyra','#77689B','#337378','#FFF0D2'),('alden','#92958B','#506933','#D9B47C')]:
 for happy in (False,True):
    im=Image.new('RGBA',(64,64));d=ImageDraw.Draw(im)
    d.ellipse((2,2,61,61),fill='#D4DF9A',outline='#794B32',width=2)
    d.polygon([(8,57),(13,45),(25,39),(39,39),(51,45),(56,57),(47,61),(17,61)],fill=cloth,outline='#492C1F')
    d.rounded_rectangle((14,8,50,45),8,fill=hair,outline='#492C1F',width=2)
    d.rounded_rectangle((19,18,45,43),7,fill=skin,outline='#794B32')
    d.polygon([(14,19),(17,10),(24,7),(34,7),(48,10),(50,20),(39,15),(31,21),(23,16),(19,24)],fill=hair,outline='#492C1F')
    d.line((20,12,29,9,39,10),fill='#D9B47C',width=2)
    if name in ('garrick','alden'):
        d.polygon([(19,32),(24,37),(28,34),(35,34),(40,37),(45,32),(43,43),(32,49),(21,43)],fill=hair,outline='#492C1F')
        d.line((26,42,32,45,38,42),fill='#D9B47C')
    if name=='elara':
        d.ellipse((43,12,53,22),fill='#768A43',outline='#344D32');d.ellipse((45,14,51,20),fill='#FFF0D2');d.point((48,17),fill='#E8B85D')
    if name=='lyra':
        d.rectangle((22,25,30,32),outline='#244B57');d.rectangle((34,25,42,32),outline='#244B57');d.line((30,28,34,28),fill='#244B57')
    for x in (26,38):
        if happy:d.line((x-2,29,x,27,x+2,29),fill='#492C1F',width=2)
        else:d.rectangle((x-1,26,x+1,30),fill='#492C1F');d.point((x,26),fill='#FFF0D2')
    if happy:d.arc((28,31,36,38),0,180,fill='#A34C32',width=2)
    else:d.line((30,35,34,35),fill='#A34C32')
    d.polygon([(24,45),(32,51),(40,45),(37,54),(27,54)],fill='#E8B85D',outline='#794B32')
    folder=root/name;folder.mkdir(exist_ok=True);im.save(folder/('production_happy.png' if happy else 'production_neutral.png'))
