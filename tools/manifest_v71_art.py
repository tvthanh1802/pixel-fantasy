"""Generate the V7.1 per-file provenance manifest from the branch working tree."""
from pathlib import Path
from PIL import Image
import json,subprocess,hashlib,io
ROOT=Path(__file__).resolve().parents[1]
base='6ff0a81cb88d5ce9265db2f6e9f722109c46c41a'
changed=set(subprocess.check_output(['git','diff','--name-only',base,'--','assets'],cwd=ROOT,text=True).splitlines())
changed.update(subprocess.check_output(['git','ls-files','--others','--exclude-standard','assets'],cwd=ROOT,text=True).splitlines())
rows=[]
for path in sorted(changed):
 if not path.endswith('.png'):continue
 p=ROOT/path; im=Image.open(p).convert('RGBA')
 original='Project original V7.1 artwork; no third-party input'
 license='Project repository terms; no independent third-party license; no SPDX license declared in baseline'
 if '/player/production/' in path:
    source='tools/draw_v71_actions.py; separate action body/gear drawings and existing project-owned Wanderer head layer'
    pivot=[16,30];cell=[32,32];palette='PALETTE_BRIGHT_COZY.json'
    if path.endswith('_appearance_mask.png'):palette='semantic appearance markers (not visible artwork)'
 elif '/npc/' in path:
    source='OpenAI image generation, original Alden two-expression source sheet; tools/import_v71_alden_portraits.py' if '/alden/' in path else 'tools/refine_v71_portraits.py; existing NPC portrait and locally painted expression, Elara existing happy art'
    if '/alden/' in path:
        original='Original AI-generated artwork for PixelFantasy; cropped from equal halves of 1774×887 RGBA source, nearest resized to 64×64, binary alpha'
        license='Project repository terms for output; no third-party artwork introduced; no SPDX license declared'
    else:original='Derived from project baseline portrait artwork; inherited provenance and rights; see ASSET_REGISTRY and Elara provenance'
    if path.endswith(('production_concerned.png','production_curious.png')):
        source='tools/draw_v71_npc_expressions.py; native-pixel character facial brush strokes from the canonical production_neutral.png at bbec622'
        original='Derived from the same project NPC neutral illustration; sampled existing opaque RGBA colors, retained alpha and silhouette, no external artwork'
        license='Inherited project repository terms and original portrait provenance; no independent third-party license; no SPDX license declared'
    pivot=[im.width//2,im.height//2];cell=list(im.size);palette='illustration scope, nearest-filtered'
 elif '/ui/inventory/' in path:
    source='tools/refine_v71_icons.py; preserve original icon silhouettes and normalize UI palette; dedicated crystal/lantern drawn from scratch'
    if not path.endswith(('aether_crystal.png','aether_lantern.png')):original='Derived from project baseline inventory icons; inherited provenance and rights'
    pivot=[im.width//2,im.height//2];cell=list(im.size);palette='bright_cozy_palette.json'
 else:
    source='tools/refine_v71_meadow.py; original V6/V7 asset, palette-safe pixel highlight patches'
    original='Derived from V7.0 project art; alpha and dimensions unchanged'
    pivot=[im.width//2,im.height];cell=list(im.size);palette='PALETTE_BRIGHT_COZY.json'
    # Environment scene transforms are not changed; bottom anchor is semantic metadata only.
 rows.append(dict(path=path,width=im.width,height=im.height,cell=cell,pivot=pivot,pivot_note='cell-local feet' if '/player/production/' in path else 'UI center' if '/ui/' in path or '/npc/' in path else 'visual bottom anchor; existing scene transform retained',palette=palette,source=source,origin=original,license=license,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
 if path.endswith(('production_concerned.png','production_curious.png')):
    parent=p.with_name('production_neutral.png')
    rows[-1]['derivedFrom']={'path':str(parent.relative_to(ROOT)), 'commit':'bbec6227081cb1d7be7fdcae33d9d026ab70dd7b','sha256':hashlib.sha256(parent.read_bytes()).hexdigest()}
out=ROOT/'docs/art/V71_PRODUCTION_ASSET_MANIFEST.json'
out.write_text(json.dumps(dict(baseline=base,branch='feature/v7.1-7.8-production-character-art',count=len(rows),assets=rows),indent=2,ensure_ascii=False)+'\n')
print(len(rows))
