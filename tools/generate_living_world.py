"""Author original small pixel sprites; run from repository root with Pillow."""
from pathlib import Path
from PIL import Image, ImageDraw
import json
from PIL import ImageColor

PALETTE = [ImageColor.getrgb(c) for c in json.loads(Path("docs/art/PALETTE_BRIGHT_COZY.json").read_text())]

OUT = Path("assets/sprites/environment/living_world")
OUT.mkdir(parents=True, exist_ok=True)
def sprite(name, size, paint):
    im = Image.new("RGBA", size)
    paint(ImageDraw.Draw(im))
    # Quantize only opaque pixels; centered padding preserves the original visual anchor.
    for y in range(im.height):
        for x in range(im.width):
            r,g,b,a = im.getpixel((x,y))
            if a:
                rgb = min(PALETTE, key=lambda c: sum((v-w)**2 for v,w in zip(c,(r,g,b))))
                im.putpixel((x,y),(*rgb,255))
    canvas = Image.new("RGBA", tuple((n+15)//16*16 for n in size))
    canvas.paste(im, ((canvas.width-im.width)//2,(canvas.height-im.height)//2))
    canvas.save(OUT / (name + ".png"))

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

# Two genuinely different silhouettes per insect, not just a moving static sprite.
def butterfly(d, opened):
    if opened:
        d.polygon([(5,4),(1,1),(0,3),(2,6),(5,7)],fill="#d99553")
        d.polygon([(6,4),(10,1),(11,3),(9,6),(6,7)],fill="#d99553")
        d.point((2,3),fill="#fff0ad")
        d.point((9,3),fill="#fff0ad")
    else:
        d.polygon([(5,4),(3,0),(3,4),(5,7)],fill="#e9b76c")
        d.polygon([(6,4),(8,0),(8,4),(6,7)],fill="#e9b76c")
    d.line((5,3,6,7),fill="#654858")
for frame in range(2):
    sprite("butterfly_"+str(frame),(12,9),lambda d, frame=frame: butterfly(d, frame==0))
def ripple(d):
    d.line((2,2,8,2),fill="#a5d7cf")
    d.line((0,3,1,3),fill="#75b7b7")
    d.line((9,3,11,3),fill="#75b7b7")
    d.line((4,5,7,5),fill="#7bc1bd")
sprite("pond_ripple",(12,7),ripple)
def fallen_leaf(d):
    d.polygon([(1,3),(3,0),(6,1),(7,3),(4,6),(2,6)],fill="#cc8650")
    d.line((2,5,5,2),fill="#f5bd74")
    d.point((6,1),fill="#edaa5e")
sprite("fallen_leaf",(8,7),fallen_leaf)
def snow_patch(d):
    d.polygon([(0,5),(2,2),(5,2),(7,0),(10,2),(12,2),(13,5),(10,7),(3,7)],fill="#a6c5cb")
    d.polygon([(1,4),(3,2),(6,3),(8,1),(11,3),(12,4),(10,5),(3,5)],fill="#e1eee7")
sprite("snow_patch",(14,8),snow_patch)
