# V4.9 release quality — AI06
Base: V4.0 RC d211870 (AI05 integrated). V4.2–V4.8 work not yet integrated is outside this evidence.
## Scope and acceptance
- Regression: gameplay, save/load, transitions, no missing suites or engine ERROR.
- Save soak: 56 in-game calendar days, 116 assertions. Female profile, outfit, guide state, old missing gender, future/invalid schema rejection and backup preservation. This is synthetic V4-compatible data, not real player saves or 56 days of realtime play.
- Scene soak: 60 switches, 90 assertions, 1279 nodes before and after; headless elapsed 18975 ms, transition p95 510.01 ms, maximum 775.59 ms. Managed snapshot 7098128 bytes, Godot static 88275425 bytes. Not OS RSS or GPU metrics; parallel workload may affect latency.
- UI: 24 checks including viewport mapping at 720p/1080p/1440p/4K, hotbar/vitals non-overlap, Vietnamese sample glyphs and simulated input. Not a rendered visual pass.
- 306 PNGs decoded, 2 TTFs readable, zero asset audit errors. Estimated RGBA 7176656 bytes; not VRAM. Delta from V3.2: 40 changed PNGs, no palette violations, 40 geometry-review flags (new or changed canvas/alpha bounds); no automatic visual certification.
- Import: initial cold cache reports missing imported textures/fonts; subsequent import clear. CI now requires the verification import to have zero engine errors.
## Release policy
- Block on failed regression, engine errors, missing evidence, unreadable resources, mismatching package manifest or invalid archive.
- Technical PASS is not release certification. `--require-certified` fails closed while hardware/manual checks remain pending. No automated public release is authorized.
- Manual gates: Windows launch and gameplay, real player saves (copy only), physical input, actual rendered 4 resolutions, visual overlap/glyph/pivot check, uncapped FPS/RAM/draw calls on target GPU. No display or GPU device available in this run.
- Repeat after V4.2–V4.8 integration; proposed p95 frame budget 16.67 ms for 60 FPS.
## Reproduce
```sh
python3 -m pip install Pillow
dotnet build
godot --headless --editor --import
python tools/qa_assets.py
python tools/qa_run.py --godot /path/to/godot-mono --jobs 2
python tools/qa_render.py --godot /path/to/godot-mono
python tools/qa_package.py --godot /path/to/godot-mono
python tools/qa_release_gate.py --summary builds/qa/summary.json --assets builds/qa/assets.json --package <zip> --require-certified
```
## Results
Full baseline run 71/71, 2227 checks, followed by focused reruns replacing updated QA suites: combined 72/72 suites and 2407 checks; zero engine error markers in retained suite logs. Build zero warnings/errors. Windows export 189 files, 75463781 bytes, 13/13 technical checks; packaged local f28feba is runtime-equivalent to remote QA files. Strict certification returns 1 pending manual checks; missing archive returns 1 with BLOCKED. Evidence under evidence/v4.9.
