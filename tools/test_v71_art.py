import unittest,json,hashlib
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
 def test_production_manifest(self):
    manifest=json.loads((ROOT/'docs/art/V71_PRODUCTION_ASSET_MANIFEST.json').read_text())
    self.assertEqual(manifest['count'],105)
    self.assertEqual(len({row['path'] for row in manifest['assets']}),105)
    world=set(json.loads((ROOT/'docs/art/PALETTE_BRIGHT_COZY.json').read_text()))
    ui=set(json.loads((ROOT/'docs/art/bright_cozy_palette.json').read_text()))
    counters={'icon':0,'environment':0,'mask':0}
    for row in manifest['assets']:
      with self.subTest(asset=row['path']):
        path=ROOT/row['path']
        self.assertEqual(hashlib.sha256(path.read_bytes()).hexdigest(),row['sha256'])
        im=Image.open(path).convert('RGBA')
        self.assertEqual(im.size,(row['width'],row['height']))
        self.assertTrue(row['source'] and row['origin'] and row['license'])
        imp=Path(str(path)+'.import')
        if imp.exists():
          options=imp.read_text()
          self.assertIn('compress/mode=0',options)
          self.assertIn('mipmaps/generate=false',options)
          self.assertIn('process/size_limit=0',options)
        expected=None
        if '/ui/inventory/' in row['path']:
          counters['icon']+=1;expected=ui
        elif '/environment/' in row['path'] or '/world_overhaul/' in row['path']:
          counters['environment']+=1;expected=world
        elif row['path'].endswith('_appearance_mask.png'):
          counters['mask']+=1
          atlas=Image.open(Path(str(path).replace('_appearance_mask.png','.png'))).convert('RGBA')
          self.assertEqual(im.size,atlas.size)
          self.assertEqual(row['cell'],[32,32]);self.assertEqual(row['pivot'],[16,30])
          markers={(255,0,255,255),(255,0,128,255),(255,128,0,255),(0,255,255,255),(0,128,255,255),(0,255,128,255)}
          for marker,pixel in zip(im.getdata(),atlas.getdata()):
            if marker[3]: self.assertIn(marker,markers);self.assertEqual(pixel[3],255)
        if expected is not None:
          for r,g,b,a in set(im.getdata()):
            self.assertIn(a,(0,255))
            if a:self.assertIn(f'#{r:02X}{g:02X}{b:02X}',expected)
    self.assertEqual(counters,{'icon':58,'environment':7,'mask':16})

 def test_alden_source_conversion(self):
    source=ROOT/'docs/art/references/v71_review/alden_source.png'
    self.assertEqual(hashlib.sha256(source.read_bytes()).hexdigest(),'f23e8595e575ca185a0ec81ec60883b6b431910febb1d38cebbf976c7c5079ba')
    sheet=Image.open(source).convert('RGBA')
    self.assertEqual(sheet.size,(1774,887))
    for index,mood in enumerate(('neutral','happy')):
      expected=sheet.crop((887*index,0,887*(index+1),887)).resize((64,64),Image.Resampling.NEAREST)
      expected.putdata([(r,g,b,255) if a>=128 else (0,0,0,0) for r,g,b,a in expected.getdata()])
      actual=Image.open(ROOT/f'assets/sprites/npc/alden/production_{mood}.png').convert('RGBA')
      self.assertEqual(expected.tobytes(),actual.tobytes())
      self.assertIn(0,actual.getchannel('A').getdata())
      self.assertIn(255,actual.getchannel('A').getdata())

 def test_lyra_expression_preserves_identity(self):
    a,b=[Image.open(ROOT/f'assets/sprites/npc/lyra/production_{m}.png').convert('RGBA') for m in ('neutral','happy')]
    self.assertEqual(a.size,(64,64))
    self.assertEqual(a.getchannel('A').tobytes(),b.getchannel('A').tobytes())
    changed={(x,y) for y in range(64) for x in range(64) if a.getpixel((x,y))!=b.getpixel((x,y))}
    self.assertTrue(changed)
    self.assertTrue(all(20<=x<=37 and 21<=y<=35 for x,y in changed))
    for rect in ((20,25,26,29),(31,21,38,26),(28,31,34,36)):
      self.assertNotEqual(a.crop(rect).tobytes(),b.crop(rect).tobytes())

 def test_review_manifest(self):
    folder=ROOT/'docs/art/references/v71_review'
    manifest=json.loads((folder/'MANIFEST.json').read_text())
    self.assertEqual({r['path'] for r in manifest['assets']},{p.name for p in folder.glob('*.png')})
    for row in manifest['assets']:
      self.assertFalse(row['runtime'])
      self.assertEqual(hashlib.sha256((folder/row['path']).read_bytes()).hexdigest(),row['sha256'])
      self.assertEqual(list(Image.open(folder/row['path']).size),row['size'])
      self.assertTrue(row['source'] and row['license'])

 def test_portraits(self):
    for npc in ('elara','garrick','lyra','alden'):
     a,b=[Image.open(ROOT/f'assets/sprites/npc/{npc}/production_{m}.png') for m in ('neutral','happy')]
     self.assertGreaterEqual(a.width,64);self.assertEqual(b.size,a.size);self.assertNotEqual(a.tobytes(),b.tobytes())
if __name__=='__main__':unittest.main()
