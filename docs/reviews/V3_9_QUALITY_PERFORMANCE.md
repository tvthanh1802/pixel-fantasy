# V3.9 quality and performance — AI06
Scope: integration/v3.2-bright-cozy-rc at dddd816; later V3.3–V3.8 branches are not certified by this snapshot. No changes to main.
## Acceptance plan
1. Compare changed assets against the frozen V3.0 integration snapshot, use separate world/UI palettes and flag geometry drift.
2. Assert actual collision position, decorative anchors, save migration and full regression.
3. Measure rendered frame times, FPS, draw calls, VRAM and process working set at 720p/1080p/1440p/4K. Repeat on target GPU; 60 FPS/p95 <=16.67 ms is a proposed target, not a measured result.
4. Stress scene switches and export/validate Windows bundle; retain reports.
## Findings
- 24 changed PNGs: all scoped palette, binary-alpha and lossless/no-mipmap checks pass; 10 world assets have padded canvas/bounding-box differences, UI button atlas has one-pixel bounding-box difference. No blanket recolor. Art review of visual alignment remains open.
- 271 total PNGs, 815653 compressed bytes, 5576144 estimated uncompressed RGBA bytes (not VRAM). No missing direct references.
- 20 production scene transitions: 1276 nodes before/after, 4186 ms headless; managed 6400920 bytes, Godot static 86205056 bytes (not process RSS).
- Expanded living world regression: 21/21 checks; fence anchor and enabled, stationary oak collider verified.
- Render probe records uncapped FPS, mean/p95/p99/max, draw calls mean/max, peak VRAM and sampled process working set. Requires a display; headless cannot certify actual visual quality or GPU performance.
## Reproduce
```sh
python3 tools/qa_art_delta.py --base a7e9b82354623cd5a9f6a1b911d148771bca1b3b
python3 tools/qa_assets.py
dotnet build
python3 tools/qa_run.py --godot /path/to/godot-mono --jobs 2
python3 tools/qa_render.py --godot /path/to/godot-mono
python3 tools/qa_package.py --godot /path/to/godot-mono
```
## Open gates
- Q39-01: visual pivot/readability for 11 changed bounds; review captures and atlas cell edges.
- Q39-02: physical GPU + four actual resolutions; no display here.
- Q39-03: Windows launch, real input and real legacy player save; synthetic migration only.
- Q39-04: re-run after integration of later art/gameplay branches.

## Regression evidence
- Full baseline run: 70/70 suites, 2204 passing checks; focused updated living-world suite: 21/21 (replacing its previous 18 checks). Combined evidence: 2207 checks across 70 suites. Build: zero warnings/errors.
- Evidence JSON and selected logs are in `evidence/v3.9/`. The combined summary explicitly replaces only the rerun suite; no game runtime code changed.
- Windows export: 189 archive entries, 75409936 bytes; 13/13 technical gate checks passed. SHA256 and check details in release-gate.json. Package built from local 9015e01, runtime-equivalent to this remote QA commit; subsequent changes are evidence only. Native Windows execution remains pending.
