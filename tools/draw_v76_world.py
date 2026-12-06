from PIL import Image, ImageDraw
from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
out=root/'assets/sprites/environment/v76';out.mkdir(exist_ok=True)
pal=json.loads((root/'docs/art/PALETTE_BRIGHT_COZY.json').read_text())
def make(name,fn):
 im=Image.new('RGBA',(16,16)); d=ImageDraw.Draw(im);fn(d);im.save(out/(name+'.png'))
def stone(d):
 d.polygon([(2,11),(3,7),(6,4),(12,5),(14,9),(12,13),(5,13)],fill=pal[16])
 d.polygon([(3,8),(6,5),(11,6),(12,8),(9,10),(4,10)],fill=pal[18])
 d.line((4,8,6,6,10,7),fill=pal[19]);d.point((9,11),fill=pal[17])
def crystal(d):
 d.polygon([(2,13),(4,6),(7,2),(10,5),(14,12),(10,15),(4,15)],fill=pal[24])
 d.polygon([(4,11),(6,5),(7,3),(10,8),(8,13)],fill=pal[26])
 d.polygon([(8,13),(10,8),(12,12),(10,14)],fill=pal[27]);d.line((6,6,7,4),fill=pal[29])
def fern(d):
 for x,y in [(3,5),(12,4),(5,2),(10,1),(2,9),(13,8)]:
  d.line((8,14,x,y),fill=pal[0],width=2);d.line((8,12,x,y),fill=pal[2]);d.point((x,y),fill=pal[4])
def planter(d):
 d.rectangle((2,9,13,14),fill=pal[9]);d.rectangle((3,9,12,12),fill=pal[11]);d.line((3,10,12,10),fill=pal[12])
 for x,y in [(5,5),(9,3),(11,6)]:
  d.line((x,10,x,y),fill=pal[1]);d.rectangle((x-1,y,x+1,y+2),fill=pal[14]);d.point((x,y),fill=pal[23])
for n,f in [('trail_stone',stone),('crystal_cluster',crystal),('forest_fern',fern),('flower_planter',planter)]:make(n,f)
def flower(d, hue):
 for x,y in [(3,9),(7,4),(11,8),(13,12)]:
  d.line((x,15,x,y),fill=pal[1],width=1)
  d.point((x-1,y+3),fill=pal[4])
  d.rectangle((x-1,y-1,x+1,y+1),fill=pal[hue])
  d.point((x,y),fill=pal[23])
def mushrooms(d):
 for x,y in [(5,6),(11,9)]:
  d.rectangle((x-1,y+2,x+1,14),fill=pal[20])
  d.ellipse((x-4,y-2,x+3,y+4),fill=pal[13])
  d.ellipse((x-3,y-2,x+2,y+2),fill=pal[14])
  d.point((x-1,y),fill=pal[21]);d.point((x+1,y+1),fill=pal[21])
def moss(d):
 stone(d)
 d.polygon([(3,8),(4,5),(8,4),(11,6),(10,9),(6,10)],fill=pal[1])
 d.line((5,6,8,5,10,6),fill=pal[4])
def ore(d):
 stone(d)
 for x,y in [(5,8),(9,6),(11,10)]:
  d.rectangle((x,y,x+1,y+1),fill=pal[22]);d.point((x,y),fill=pal[23])
def cobble(d):
 for x,y in [(1,2),(8,1),(3,8),(10,9)]:
  d.rounded_rectangle((x,y,x+5,y+4),radius=1,fill=pal[18],outline=pal[17])
  d.line((x+1,y+1,x+4,y+1),fill=pal[19])
def reeds(d):
 for x,y in [(3,6),(6,2),(9,5),(12,3)]:
  d.line((8,15,x,y),fill=pal[1],width=2);d.point((x,y),fill=pal[12])
  d.line((x,y+4,x-2,y+2),fill=pal[4])
def barrel(d):
 d.ellipse((3,2,12,6),fill=pal[12],outline=pal[9])
 d.rectangle((3,5,12,12),fill=pal[11]);d.ellipse((3,10,12,14),fill=pal[10])
 d.line((3,6,12,6),fill=pal[16]);d.line((3,11,12,11),fill=pal[16]);d.line((5,7,5,10),fill=pal[12])
def crate(d):
 d.rectangle((2,4,13,13),fill=pal[9]);d.rectangle((3,5,12,12),fill=pal[11])
 d.line((3,5,12,12),fill=pal[12],width=2);d.line((3,6,12,6),fill=pal[10])
def rug(d):
 d.rectangle((1,3,14,12),fill=pal[9]);d.rectangle((2,4,13,11),fill=pal[13])
 d.polygon([(8,4),(12,8),(8,11),(4,8)],fill=pal[22]);d.point((8,8),fill=pal[21])
 for x in range(2,14,2):d.point((x,2),fill=pal[12]);d.point((x,13),fill=pal[12])
def lantern(d):
 d.rectangle((6,2,9,4),fill=pal[9]);d.rectangle((5,5,10,11),fill=pal[16])
 d.rectangle((6,6,9,10),fill=pal[22]);d.rectangle((7,7,8,9),fill=pal[23])
 d.rectangle((4,12,11,13),fill=pal[9])
for name,fn in [('wild_bloom',lambda d:flower(d,31)),('sun_bloom',lambda d:flower(d,14)),('mushroom_patch',mushrooms),('moss_stone',moss),('ore_chips',ore),('cobble',cobble),('reeds',reeds),('barrel',barrel),('crate',crate),('rug',rug),('lantern',lantern)]:make(name,fn)
manifest=[dict(path=str(p.relative_to(root)),source='Original deterministic pixel art: tools/draw_v76_world.py',license='Project-owned original, no external source',size=[16,16],pivot=[8,8],collision='none; decorative sprite',palette='PALETTE_BRIGHT_COZY.json') for p in sorted(out.glob('*.png'))]
(root/'docs/art/V76_WORLD_MANIFEST.json').write_text(json.dumps(manifest,indent=2)+'\n')
