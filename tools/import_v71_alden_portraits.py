"""Package original AI-generated Alden art into the two existing 64px portrait paths.
Input: the 1774x887 RGBA source sheet from the V7.1 follow-up chat.
This is a deterministic asset conversion, not an image generator.
"""
from pathlib import Path
from PIL import Image
import argparse, hashlib

ROOT=Path(__file__).resolve().parents[1]
def import_sheet(source, root):
    if hashlib.sha256(source.read_bytes()).hexdigest()!='f23e8595e575ca185a0ec81ec60883b6b431910febb1d38cebbf976c7c5079ba':
        raise ValueError('Unexpected source SHA-256; only the approved Alden source is accepted')
    image=Image.open(source).convert('RGBA')
    if image.size!=(1774,887):
        raise ValueError('Expected the approved 1774x887 source sheet')
    folder=root/'assets/sprites/npc/alden'
    folder.mkdir(parents=True,exist_ok=True)
    for i,mood in enumerate(('neutral','happy')):
        portrait=image.crop((887*i,0,887*(i+1),887)).resize((64,64),Image.Resampling.NEAREST)
        # Pixel art transparency: no fractional coverage or hidden stray color.
        portrait.putdata([(r,g,b,255) if a>=128 else (0,0,0,0) for r,g,b,a in portrait.getdata()])
        portrait.save(folder/f'production_{mood}.png')

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('source',type=Path)
    parser.add_argument('--root',type=Path,default=ROOT)
    args=parser.parse_args()
    import_sheet(args.source,args.root)
    print('Source SHA-256:',hashlib.sha256(args.source.read_bytes()).hexdigest())
