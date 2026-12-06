# V3.0 RC — AI 06 QA, Optimization & Build

Baseline: integration/v3.0-bright-cozy-rc at a7e9b82. QA changes live in feature/v3.0-rc-qa-build. Do not merge main or change version metadata until release gates pass.

## Defect log
| ID | Severity | Evidence | Action |
| --- | --- | --- | --- |
| RC-01 | High | Initial Week25 Cartography: 26 case markers PASS but Godot native GCHandle exceptions in World._Ready at Sprite2D.Texture getter | Author foundation widths explicitly (58, 36, 58 logical pixels) matching current cottage/forge/windmill sprites; avoid native texture handle access. |
| RC-02 | High | Next full run Week300: 60 markers PASS but GCHandle exceptions in direct SceneTree.ChangeSceneToFile | Route repeated transitions through production SceneManager with strong PackedScene references and await completion; preserve every existing assertion. Week25 also uses production routing. Focused reruns 60/60 and 26/26 with no engine errors. This mitigates observed trigger, not proof that the engine has no remaining GC race. |
| RC-03 | Medium | First editor import reported missing cached fontdata before font import | Both Noto fonts imported; subsequent import no errors and UI suites pass. Keep import before runtime. |
| RC-04 | Low | Title atmosphere redraw requested every process frame | Limit decorative redraw to 30 Hz while preserving elapsed motion and reduced-motion behavior; zero-width guard. |
| RC-05 | Release gate | No display/GPU or Windows runtime available in local environment | Add opt-in rendered probe and retain manual Windows gate. X server startup failed; no invented frame-time data. |

## Save migration
21 new checks: schema 1 and 2 game fixtures read, restore, re-save as schema 3, preserve original bytes in backup; schema 1–5 preferences load then write schema 6. Fixtures are synthetic legacy-shaped files in an isolated data directory; no player save is touched. Existing cold-save write/read and backup recovery suites retained.

## Art and performance
Art Direction specifies 16×16 tiles, 32×32 player frames, 640×360 logical viewport, nearest/integer scaling. It does not define a closed HEX palette, so palette compliance cannot be certified; do not invent or recolor assets. Audit found 271 PNGs, 819195 compressed bytes, 5570208 estimated uncompressed RGBA bytes, no missing direct resource references and one duplicate group. This is not actual VRAM. Effects can legitimately use fractional alpha; do not apply sprite-only opacity rules blindly.

Scene stress: 20 transitions, node count 1275 before and after, 30/30 checks. Sample headless managed memory 7125848 bytes and engine static memory 85999653 bytes; not a GPU benchmark. Do not compare timings from simultaneous workers as hardware performance.

## Rendered gate
Run on a machine that supports all four requested window sizes. From the repository root, build and import then:
```sh
python3 tools/qa_render.py --godot /path/to/godot-mono
```
The manual-only probe captures Greenhaven at 1280×720, 1920×1080, 2560×1440 and 3840×2160, records requested and actual window/capture dimensions, mean/p95 frame time, node count and memory samples. Different actual/capture dimensions are not a full-resolution pass. Inspect screenshots, menus, touch and combat separately. Logs and isolated user data under builds/qa-render. Headless checks cover logical HUD geometry, not rendered screenshots.

## Build policy
Run tools/qa_run.py with the baseline floor and tools/qa_package.py for Windows x64. Keep EXE, PCK, runtime and managed dependencies together. Windows export success does not certify actual Windows startup; test unzip, launch, settings, world, save/load, exit/restart on Windows before release. Version remains 2.60.1-dev.

## Final RC regression and Release Gate+
A third direct-transition GCHandle occurrence in stress fixture was addressed by using the production SceneManager for every hop. Full final run: **70/70 suites, 2181/2181 explicit checks, no engine ERROR markers, 0 compiler errors/warnings**. Stress trial: 20 transitions, 1275 nodes before/after, 3293 ms elapsed, managed sample 10634720 bytes, static sample 87421144 bytes. Timings are headless and not rendered FPS.

Windows export at runtime-equivalent local commit 4ce4ecb (subsequent changes are QA fixtures/tooling/docs): 189 files, 75401924 bytes, SHA-256 f2c66932efef9119c940db6748dc2209b7bb05f05d29c6f00ad65d733632c224. Archive CRC passed and 13 technical gate assertions passed; package contains x64 PE, GDPC pack, managed/runtime dependencies, safe unique filenames and matching manifest. CI now exports and checks the package after regression, retaining ZIP and reports. Local gate output is not a certification of physical tests.
