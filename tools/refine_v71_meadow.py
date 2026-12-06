"""Pixel highlights for the exact seven V7 reconciliation assets.
Only opaque pixels receive palette-approved highlights; no geometry or collision changes."""
from pathlib import Path
from PIL import Image
ROOT=Path(__file__).resolve().parents[1]
base=ROOT/'assets/sprites/environment/meadow'
patches={
 'flower_bed':[(4,17,'AE794C'),(7,18,'D9B47C'),(9,17,'AE794C'),(20,17,'AE794C'),(24,18,'D9B47C'),(12,8,'D4DF9A'),(21,9,'FFF0D2')],
 'herb_bed':[(5,17,'AE794C'),(9,18,'D9B47C'),(17,17,'AE794C'),(26,18,'D9B47C'),(11,8,'B5C66B'),(17,7,'D4DF9A'),(23,9,'B5C66B')],
 'bench':[(8,8,'D9B47C'),(9,8,'D9B47C'),(10,8,'D9B47C'),(19,9,'D9B47C'),(20,9,'D9B47C'),(21,9,'D9B47C'),(6,13,'F0A16A'),(24,13,'F0A16A')],
 'bird':[(4,3,'A5D7CF'),(5,3,'A5D7CF'),(8,5,'75B7B7'),(3,4,'244B57'),(6,6,'DDF5EA')],
 'basket':[(5,9,'D9B47C'),(7,10,'D9B47C'),(9,9,'D9B47C'),(6,5,'E8B85D'),(8,4,'F0A16A')],
 'waystone':[(5,6,'B9B7AC'),(6,5,'B9B7AC'),(10,11,'B9B7AC'),(7,13,'768A43'),(11,13,'768A43')],
 'alden_v65':[(12,8,'FFF0D2'),(13,8,'FFF0D2'),(17,17,'D9B47C'),(10,22,'95A034'),(11,23,'B5C66B'),(22,25,'768A43'),(25,19,'F6D889')]
}
for name,points in patches.items():
    path=ROOT/'assets/sprites/world_overhaul/alden_v65.png' if name=='alden_v65' else base/f'{name}.png'
    im=Image.open(path).convert('RGBA')
    for x,y,c in points:
        if im.getpixel((x,y))[3]==255:im.putpixel((x,y),(*bytes.fromhex(c),255))
    im.save(path)
