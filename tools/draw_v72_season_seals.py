"""Original four-season 16×16 UI badges. Four frames per row, alpha 0/255."""
from pathlib import Path
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "assets/sprites/ui/v72/season_seals.png"
COLORS = {
    "outline": "#503B2E", "wood": "#8E5C36", "honey": "#D6A66D",
    "cream": "#FFF1C1", "gold": "#EBC56F", "amber": "#E2A74F",
    "rose": "#E6A184", "terra": "#B96C50", "deep": "#2D563D",
    "leaf": "#72A854", "lightleaf": "#AFD485", "soft": "#D9EAD2",
    "blue": "#386E88", "ice": "#98DFDC", "white": "#E0F6FF",
}
def c(key): return COLORS[key]
def seal(season, frame):
    image = Image.new("RGBA", (16,16), (0,0,0,0))
    d = ImageDraw.Draw(image)
    def poly(points, fill, outline="outline"):
        d.polygon(points, fill=c(fill), outline=c(outline))
    def line(points, fill, width=1): d.line(points, fill=c(fill), width=width)
    def dot(x,y,color): d.point((x,y),fill=c(color))
    # Consistent stepped copper/wood silhouette; semantic pictogram inside.
    poly([(4,0),(11,0),(15,4),(15,11),(11,15),(4,15),(0,11),(0,4)], "honey")
    poly([(4,2),(11,2),(13,4),(13,11),(11,13),(4,13),(2,11),(2,4)], ["deep","wood","wood","blue"][season])
    line([(4,1),(11,1)], "gold")
    line([(1,4),(1,10)], "cream")
    if season == 0:  # spring: pink blossom with leaf
        poly([(7,5),(10,4),(12,7),(10,10),(7,10),(5,8)], "rose")
        poly([(5,3),(7,3),(8,6),(6,8),(4,6)], "rose")
        poly([(8,9),(12,8),(11,11),(8,12)], "leaf", "deep")
        dot(7,7,"gold"); dot(8,7,"cream")
    elif season == 1:  # summer: golden sun, stepped rays
        for ray in [(7,3),(8,3),(7,12),(8,12),(3,7),(3,8),(12,7),(12,8),(4,4),(11,4),(4,11),(11,11)]:
            dot(*ray,"cream")
        poly([(6,5),(9,5),(11,7),(11,9),(9,11),(6,11),(4,9),(4,7)], "amber")
        poly([(6,6),(9,6),(10,8),(9,9),(6,9),(5,8)], "gold", "amber")
        dot(6,7,"cream")
    elif season == 2:  # autumn: copper leaf
        poly([(8,3),(9,5),(11,4),(11,7),(13,8),(10,11),(8,10),(6,12),(5,10),(3,9),(5,7),(4,5),(7,6)], "terra")
        line([(6,11),(8,8),(9,5)], "gold")
        line([(8,8),(11,8)], "amber")
        dot(6,7,"rose")
    else:  # winter: snow crystal
        for pts in [[(7,3),(7,12)],[(3,7),(12,7)],[(4,4),(10,10)],[(4,10),(10,4)]]:
            line(pts,"ice")
        line([(5,4),(7,6),(9,4)], "white")
        line([(5,10),(7,8),(9,10)], "white")
        dot(7,7,"white")
    # Four distinct frames: a tiny traveling highlight on the trim (no position shift).
    for x,y in [(4,1),(11,1),(14,5),(10,14)][frame:frame+1]:
        dot(x,y,"white" if season==3 else "cream")
    return image

atlas=Image.new("RGBA",(64,64),(0,0,0,0))
for season in range(4):
    for frame in range(4): atlas.paste(seal(season,frame),(frame*16,season*16))
OUT.parent.mkdir(parents=True,exist_ok=True)
atlas.save(OUT)
