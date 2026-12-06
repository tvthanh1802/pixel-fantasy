"""Static autoload and provenance inventory; review event findings, not proof of leaks."""
import json,re
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
def main():
    config=(ROOT/'project.godot').read_text()
    section=config.split('[autoload]',1)[1].split('[',1)[0]
    entries=re.findall(r'^(\w+)="\*res://([^"]+)"',section,re.M)
    errors=[]
    if not entries or len({name for name,_ in entries})!=len(entries): errors.append('Autoload names missing or duplicated')
    if len({path for _,path in entries})!=len(entries): errors.append('Duplicate autoload resource')
    version=re.search(r'Version = "([^"]+)"',(ROOT/'scripts/core/GameInfo.cs').read_text()).group(1)
    export=(ROOT/'export_presets.cfg').read_text()
    numeric=version.split('-')[0]+'.0'
    if any(f'application/{key}_version="{numeric}"' not in export for key in ('file','product')):
        errors.append('Runtime/export version mismatch')
    edges=[]
    for name,path in entries:
        source=ROOT/path
        if not source.is_file(): errors.append('Missing autoload: '+path);continue
        for target in sorted(set(re.findall(r'/root/(\w+)',source.read_text()))):
            if target not in dict(entries): errors.append(f'{name}: unknown autoload {target}')
            else: edges.append([name,target])
    order={name:i for i,(name,_) in enumerate(entries)}
    for source,target in edges:
        if order[target]>=order[source]:
            errors.append(f'Autoload dependency may initialize too late: {source} -> {target}')
    findings=[]
    repeated=[]
    for path in sorted((ROOT/'scripts').rglob('*.cs')):
        source=path.read_text()
        subscriptions=re.findall(r'([\w.]+)\.(\w+)\s*\+=\s*([A-Za-z_]\w*)\s*;',source)
        for sender,event,handler in sorted(set(subscriptions)):
            count=subscriptions.count((sender,event,handler))
            if count>1: repeated.append({'path':str(path.relative_to(ROOT)), 'event':f'{sender}.{event}', 'handler':handler, 'occurrences':count})
            if event == 'Elapsed' and handler == 'delta': continue # arithmetic, not event
            if not re.search(rf'{re.escape(sender)}\.{event}\s*-=\s*{handler}\s*;',source):
                findings.append({'path':str(path.relative_to(ROOT)), 'event':f'{sender}.{event}', 'handler':handler})
    assets=[str(p.relative_to(ROOT)) for p in sorted((ROOT/'assets').rglob('*')) if p.suffix.lower() in {'.png','.ttf','.wav','.ogg','.mp3'}]
    docs=[str(p.relative_to(ROOT)) for p in sorted((ROOT/'docs/art').glob('*')) if 'PROVENANCE' in p.name or 'MANIFEST' in p.name or p.name=='ASSET_REGISTRY.md']
    report=dict(runtime_version=version,qa_milestone="6.9",autoloads=entries,dependencies=edges,event_review=findings,repeated_subscription_review=repeated,assets=assets,provenance_documents=docs,license_files=[str(p.relative_to(ROOT)) for p in (ROOT/'assets').rglob('*LICENSE*')],errors=errors,license_certified=False)
    out=ROOT/'builds/qa/architecture.json';out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(report,indent=2))
    print(f'{len(entries)} autoloads, {len(edges)} dependencies, {len(findings)} event review candidates, {len(assets)} assets; {len(errors)} errors')
    return bool(errors)
if __name__=='__main__':raise SystemExit(main())
