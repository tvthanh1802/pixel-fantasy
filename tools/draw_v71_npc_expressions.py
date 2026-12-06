"""Author the eight V7.1 expression cells from the canonical neutral PNGs.

The coordinates below are native-pixel brush strokes, not transforms or a
whole-portrait recolor. Colors are sampled from the same opaque portrait.
Hair, clothing, silhouette, and the original neutral/happy files are untouched.
"""
from pathlib import Path
from PIL import Image, ImageDraw
import argparse

ROOT = Path(__file__).resolve().parents[1]
SIZES = {"elara": 96, "garrick": 96, "lyra": 64, "alden": 64}


def paint(source, npc, mood):
    im = source.copy()
    draw = ImageDraw.Draw(im)

    def color(xy):
        return source.getpixel(xy)

    def poly(points, sample):
        draw.polygon(points, fill=color(sample))

    def line(points, sample, width=1):
        draw.line(points, fill=color(sample), width=width)

    def dot(point, sample):
        draw.point(point, fill=color(sample))

    concerned = mood == "concerned"

    if npc == "elara":
        # Forehead and visible brow; left brow is partially hidden by the fringe.
        poly([(59,24),(64,24),(65,25),(64,27),(61,27),(59,28)], (56,24))
        if concerned:
            line([(59,24),(60,24),(62,25),(64,26),(65,27)], (61,26), 2)
            line([(43,33),(45,32),(47,31),(48,32)], (46,34))
            line([(61,29),(63,29)], (60,28))
        else:
            line([(59,25),(60,23),(62,22),(64,23)], (61,26), 2)
            dot((65,24),(64,24))
            line([(44,32),(46,31),(48,32)], (46,34))
            # Small highlight reinforces an attentive wide gaze.
            dot((63,34),(60,34))
        # Replace the smile with a frown or a small questioning, open mouth.
        poly([(54,47),(60,46),(61,47),(60,50),(58,51),(55,51),(52,50),(52,48)], (51,46))
        poly([(57,46),(60,46),(61,47),(60,48),(57,48)], (55,45))
        if concerned:
            line([(53,49),(55,48),(57,47),(59,48),(60,49)], (58,47), 2)
            line([(54,50),(56,49),(58,49)], (56,50))
            dot((61,50),(60,46))
        else:
            poly([(56,47),(58,47),(60,49),(59,51),(56,51),(55,49)], (58,47))
            poly([(56,49),(58,48),(59,50),(57,50)], (57,50))
            dot((57,48),(58,48))
    elif npc == "garrick":
        # Thick brows are characteristic; recolor only the existing brow area
        # and adjacent forehead, then author their new contours.
        poly([(40,23),(43,21),(48,21),(50,22),(50,26),(47,26),(44,27),
              (42,29),(39,31),(37,30),(38,27)], (51,22))
        poly([(58,20),(60,19),(64,19),(66,20),(68,22),(68,25),
              (65,25),(64,24),(60,25),(58,25)], (55,21))
        if concerned:
            poly([(37,29),(39,25),(42,23),(46,21),(49,20),(50,22),
                  (49,25),(45,26),(41,28),(39,31)], (47,26))
            line([(39,27),(43,24),(47,22),(49,22)], (45,24), 2)
            poly([(58,19),(60,19),(64,21),(67,23),(68,25),(65,25),
                  (62,23),(59,23),(58,22)], (60,24))
            line([(60,20),(64,22),(66,23)], (63,22), 2)
            line([(51,22),(52,24)], (49,28))
            line([(56,21),(55,24)], (49,28))
            # Downturned mouth nestled between the moustache and beard.
            poly([(56,47),(58,46),(61,46),(63,47),(64,48),(62,49),
                  (59,49),(56,49)], (59,47))
            line([(56,48),(58,46),(60,45),(62,46),(63,48)], (59,45), 2)
            line([(58,49),(61,49)], (58,48))
        else:
            poly([(38,27),(40,23),(43,21),(46,20),(49,20),(50,22),
                  (49,24),(45,24),(42,25),(39,28)], (47,26))
            line([(40,24),(44,22),(48,21)], (45,24), 2)
            poly([(58,22),(59,18),(62,17),(65,18),(67,20),(68,22),
                  (66,23),(63,21),(60,21)], (60,24))
            line([(60,19),(62,18),(65,19),(67,21)], (63,22), 2)
            dot((48,31),(47,33))
            dot((65,29),(66,30))
            poly([(59,46),(62,46),(64,48),(63,50),(60,50),(58,48)], (60,44))
            poly([(60,48),(62,48),(63,49),(60,49)], (59,47))
    elif npc == "lyra":
        # Preserve the tilted head, hair and hand-on-chin pose.
        poly([(29,19),(30,18),(32,17),(35,17),(35,19),(33,19),(30,20)], (28,18))
        if concerned:
            line([(29,18),(31,18),(33,19),(35,19)], (30,18), 2)
            line([(22,24),(24,23),(25,23)], (25,22))
            line([(31,21),(33,20)], (30,21))
            poly([(28,34),(30,33),(32,32),(33,32),(33,34),(31,35),(28,35)], (28,32))
            line([(28,34),(30,33),(32,33),(33,34)], (28,34))
            dot((30,35),(30,31))
        else:
            line([(29,19),(30,17),(32,16),(34,17)], (30,18))
            line([(22,24),(24,22),(25,22)], (25,22))
            dot((35,24),(32,25))
            poly([(28,34),(30,33),(32,32),(33,32),(33,34),(31,35),(28,35)], (28,32))
            poly([(30,32),(32,32),(33,33),(32,35),(30,35),(29,34)], (28,34))
            dot((31,34),(30,33))
    elif npc == "alden":
        # Exact approved silver hair and green/gold outfit are preserved.
        poly([(29,17),(33,17),(33,19),(29,19),(28,18)], (34,16))
        poly([(37,17),(40,17),(41,18),(41,19),(37,19)], (36,16))
        if concerned:
            line([(28,19),(30,18),(32,17),(33,17)], (30,18), 2)
            line([(37,17),(38,17),(40,18),(41,19)], (38,18), 2)
            line([(28,19),(30,19)], (29,17))
            line([(37,18),(39,19)], (38,17))
            # Mouth and beard edge; frown under the silver moustache.
            poly([(35,29),(40,29),(40,30),(37,31),(35,30)], (36,28))
            line([(35,30),(37,29),(39,29),(40,30)], (39,29))
            dot((37,31),(36,30))
        else:
            line([(28,18),(30,16),(32,16),(33,17)], (30,18), 2)
            line([(37,17),(38,15),(40,16),(41,17)], (38,18))
            line([(29,18),(31,17)], (29,17))
            line([(38,16),(40,17)], (38,17))
            poly([(36,29),(39,29),(40,30),(39,32),(37,32),(36,30)], (39,29))
            dot((38,31),(37,30))
    else:
        raise ValueError(npc)

    # Preserve alpha (including hidden transparent RGB) exactly.
    im.putalpha(source.getchannel("A"))
    return im


def generate(root, preview=None):
    for npc, size in SIZES.items():
        folder = root / "assets/sprites/npc" / npc
        source = Image.open(folder / "production_neutral.png").convert("RGBA")
        if source.size != (size, size):
            raise ValueError(f"Unexpected {npc} dimensions {source.size}")
        for mood in ("concerned", "curious"):
            im = paint(source, npc, mood)
            im.save(folder / f"production_{mood}.png")
            if preview:
                preview.mkdir(parents=True, exist_ok=True)
                # Enlarged exact pixels for chat inspection; native assets stay native.
                scale = 4 if size == 96 else 6
                im.resize((size * scale, size * scale), Image.Resampling.NEAREST).save(
                    preview / f"{npc}_{mood}.png"
                )


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=ROOT)
    parser.add_argument("--preview", type=Path)
    args = parser.parse_args()
    generate(args.root, args.preview)
