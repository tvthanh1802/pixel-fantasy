import tempfile
import unittest
from pathlib import Path
from PIL import Image
from art_style_audit import inspect

class AuditTests(unittest.TestCase):
    def test_transparency_palette_and_grid(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "sample.png"
            im = Image.new("RGBA", (16, 16), (255, 0, 255, 0))
            im.putpixel((0, 0), (1, 2, 3, 255))
            im.putpixel((1, 0), (10, 20, 30, 127))
            im.save(path)
            result = inspect(path, {"#010203"}, 16)
            self.assertEqual(result["visible_colors"], 2)
            self.assertEqual(result["partial_alpha_pixels"], 1)
            self.assertEqual(result["outside_palette"], ["#0A141E"])
            self.assertTrue(result["grid_aligned"])
            self.assertFalse(inspect(path, grid=32)["grid_aligned"])

if __name__ == "__main__":
    unittest.main()
