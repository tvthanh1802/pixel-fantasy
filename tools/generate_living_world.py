"""Author original small pixel sprites; run from repository root with Pillow."""
from pathlib import Path
from PIL import Image, ImageDraw
import random

OUT = Path("assets/sprites/environment/living_world")
OUT.mkdir(parents=True, exist_ok=True)
def sprite(name, size, paint):
    im = Image.new("RGBA", size)
    paint(ImageDraw.Draw(im))
    im.save(OUT / (name + ".png"))

def fence(d):
    for y in (5, 10):
        d.rectangle((0,y,23,y+3),fill="#593f30")
        d.rectangle((0,y,23,y+1),fill="#ba8551")
        d.line((0,y,23,y),fill="#e3b77c")
    for x in (2,20):
        d.rectangle((x,2,x+3,15),fill="#674634")
        d.rectangle((x,2,x+1,14),fill="#c2925c")
        d.point((x+1,1),fill="#e7c58b")
sprite("fence", (24,16), fence)
def tuft(d):
    d.line((2,9,1,5),fill="#496b39")
    d.line((3,9,4,2),fill="#739b49")
    d.line((6,9,8,4),fill="#a8ba63")
    d.line((7,9,10,7),fill="#597d3e")
sprite("grass_tuft",(12,10),tuft)
def bloom(d):
    tuft(d)
    for x,y,c in [(4,2,"#f5dfaa"),(8,4,"#e8a7a8"),(1,5,"#e5c47c")]:
        d.point((x,y),fill=c)
        d.line((x-1,y+1,x+1,y+1),fill=c)
        d.point((x,y+1),fill="#f7e9bd")
sprite("meadow_bloom",(12,10),bloom)
def gravel(d):
    d.polygon([(1,6),(2,3),(5,2),(7,4),(7,6),(5,8),(2,8)],fill="#676557")
    d.polygon([(2,4),(5,3),(6,5),(3,5)],fill="#b8ad91")
    d.point((9,7),fill="#9f947e")
    d.point((10,8),fill="#776c59")
sprite("path_gravel",(12,10),gravel)
def smoke(d):
    d.polygon([(2,5),(2,3),(4,2),(7,2),(8,4),(10,4),(10,7),(8,8),(4,8),(4,6)],fill="#b9b7ac")
    d.rectangle((4,3,7,4),fill="#e1ddd0")
    d.rectangle((5,7,8,8),fill="#96998f")
sprite("chimney_smoke",(12,10),smoke)
