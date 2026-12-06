import unittest,json
from pathlib import Path
from PIL import Image
ROOT=Path(__file__).resolve().parents[1]
class ArtTest(unittest.TestCase):
 def test_actions(self):
    palette=set(json.loads((ROOT/'docs/art/PALETTE_BRIGHT_COZY.json').read_text()))
    atlases=sorted(p for p in (ROOT/'assets/sprites/player/production').glob('*.png') if not p.stem.endswith('_mask'))
    self.assertEqual(len(atlases),16)
    count=0
    for path in atlases:
      atlas=Image.open(path).convert('RGBA')
      self.assertEqual(atlas.size,(128,2176))
      for action in range(17):
       sequences=[]
       for direction in range(4):
        frames=[]
        for phase in range(4):
         cell=atlas.crop((32*phase,32*(action*4+direction),32*(phase+1),32*(action*4+direction+1)))
         self.assertIsNotNone(cell.getbbox())
         self.assertLessEqual(cell.getbbox()[3],30)
         for r,g,b,a in set(cell.getdata()):
          self.assertIn(a,(0,255))
          if a:self.assertIn(f'#{r:02X}{g:02X}{b:02X}',palette)
         frames.append(cell.tobytes());count+=1
        self.assertEqual(len(set(frames)),4,(path.name,action,direction))
        sequences.append(tuple(frames))
       self.assertEqual(len(set(sequences)),4,(path.name,action))
    self.assertEqual(count,4352)
 def test_portraits(self):
    for npc in ('elara','garrick','lyra','alden'):
     a,b=[Image.open(ROOT/f'assets/sprites/npc/{npc}/production_{m}.png') for m in ('neutral','happy')]
     self.assertGreaterEqual(a.width,64);self.assertEqual(b.size,a.size);self.assertNotEqual(a.tobytes(),b.tobytes())
if __name__=='__main__':unittest.main()
