"""Original PixelFantasy 16x16 status badges, using the locked UI palette."""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[1] / "assets/sprites/ui/v72"
ROOT.mkdir(parents=True, exist_ok=True)
PALETTE = {"o": "#503B2E", "h": "#EBC56F", "g": "#2D563D", "l": "#72A854",
           "c": "#FFF1C1", "r": "#B96C50", "p": "#E6A184"}
SHAPES = {
    "requirement_ready": [
        "................", ".....oooooo.....", "...oohhhhhhoo...", "..ohllllllllho..",
        ".ohllggggggllho.", ".ohlgggggccglho.", ".olgggggcccgglo.", ".olggggcccggglo.",
        ".olccccccgggglo.", ".olggcccggggglo.", ".ohgggcggggglho.", ".ohllggggggllho.",
        "..ohllllllllho..", "...oohhhhhhoo...", ".....oooooo.....", "................"],
    "requirement_missing": [
        "................", ".....oooooo.....", "...oohhhhhhoo...", "..ohppppppppho..",
        ".ohpprrrrrrppho.", ".ohrrrccrrrrpho.",
        ".oprrrccrrrrrpo.", ".oprrrccrrrrrpo.", ".oprrrccrrrrrpo.", ".oprrrrrrrrrrpo.",
        ".ohrrrccrrrrpho.", ".ohpprrrrrrppho.", "..ohppppppppho..", "...oohhhhhhoo...",
        ".....oooooo.....", "................"]
}
# Pixel-art sprites are drawn directly from intentional palette cells.
for name, rows in SHAPES.items():
    assert len(rows) == 16 and all(len(row) == 16 for row in rows), name
    image = Image.new("RGBA", (16, 16))
    for y, row in enumerate(rows):
        for x, symbol in enumerate(row):
            if symbol != ".":
                color = PALETTE[symbol]
                image.putpixel((x, y), tuple(bytes.fromhex(color[1:])) + (255,))
    image.save(ROOT / (name + ".png"))
