# AI06 V7.9 — Beta quality gate (internal candidate, NOT certified)

Baseline: `6ff0a81cb88d5ce9265db2f6e9f722109c46c41a`; branch `feature/v7.9-beta-quality-gate`. The integration owner must rerun after merging all V7 packages. No version bump, public release, or change to canon/gameplay.

## Changes
- Detect duplicate localization keys (10 found; preserve previous last-write translations). Inventory hashes 404 runtime media assets; no new art/audio and no new asset licensing claims. Existing asset registry/provenance still applies; rights signoff remains manual.
- Strengthen Meadow transaction assertions: rejected tier and duplicate purchase must preserve money/materials as appropriate. Existing First Flow scene/save/reward and 100-transition probes retained.
- Measure actual serialized peak over existing 100-day save soak; limit remains 65,536 bytes. This is not a worst-case all-system capacity proof.
- Read-only metadata inspection of private real save copies, plus isolated Godot migration/round-trip probe. No real profiles committed; synthetic Python test checks boundary/privacy only.
- Full SHA in package manifest and inventory, revision consistency check, complete suite gate, new CI branch triggers. Do not upload Windows ZIP from public repositories; internal package only. Public release certification remains blocked by manual acceptance.

## Local evidence (2026-12-06)
- Python beta evidence tests 2/2; art audit unit suite 1/1.
- 365 PNGs, 100 literal C# asset references, zero detected missing/invalid assets; 16,338,704 estimated RGBA bytes (not VRAM). Six duplicate-content groups retained.
- 10 autoloads, 9 dependencies, zero static architecture errors; 46 event review candidates; no exact repeated named subscriptions found (heuristic).
- Localization duplicate keys: 10 before, 0 after.
- Baseline 77/77 suites and 2,817 assertions are historical, not results for this branch. Local machine has standard Godot 4.7.2 only; no Mono/.NET SDK/export templates or physical GPU display. C# build, runtime tests, export, screenshots, frame timing, measured save sizes and 120-minute gameplay NOT run here. CI is configured but not yet verified. No private real V4–V7 copies provided.
- No asset created/changed in this package; screenshot evidence is pending actual runtime, not substituted with mockups.

## Reproduction / acceptance
On a trusted Godot 4.7.2 Mono + .NET SDK machine, run warning-as-error build, import twice (second zero errors), `python tools/qa_run.py --godot <mono> --jobs 2` and inspect the QA_SAVE_BYTES line in the soak log. Run the workflow package/gate steps against the same revision. Run `python tools/qa_render.py --godot <mono>` on a physical Windows target; retain 720p/1080p/1440p/4K captures and raw FPS, p95/p99, RAM, VRAM and draw calls; record GPU, CPU, driver, settings, exact output size. Existing probe measures static Greenhaven, not active gameplay.

For each privately obtained disposable V4/V5/V6/V7 save copy, record version separately from schema, run `python tools/qa_beta_evidence.py inspect-copy <copy>` and `godot --headless --path . res://tests/qa_real_save_probe.tscn -- <absolute-copy>`. Confirm expected progression manually; never publish raw saves or screenshots with personal data. Source file is never modified by probe.

120-minute active Windows play: complete the six First Flow scenes; save/reload before and after water restoration and after sleep, revisit Greenwood without duplicate rewards, confirm Elara reaction and voluntary next-day play; optionally buy and configure Meadow, verify currency/materials and free movement. Record timestamps, crashes, RAM/VRAM every five minutes, accessibility (VI/EN, keyboard/mouse/controller, motion reduction, contrast, focus, touch if applicable) and visual/audio/license signoffs. 3–5 hours is a design target, not verified duration.

**Decision: BLOCKED / insufficient evidence.** No public release, no claim of 60 FPS, real save migration, visual acceptance or completed 120 minutes. Internal QA Windows artifact may be shared privately only.

## Follow-up CI evidence — run 47632326462
Actual Godot Mono build succeeded (0 warnings, 0 errors); 76/77 suites, 2,818 passing assertions, zero failed assertions. Cartography was rejected for a Mono finalizer Handle is not initialized engine error; initial scene now enters through SceneManager instead of independent load (candidate fix, rerun required). Save soak 207/207, measured peak 6,232 bytes / 65,536 bytes. Scene stress 151/151, nodes 1421→1421, p95 235.44 ms; RSS 239,411,200→283,066,368 bytes, peak 285,671,424. Not GPU performance. Windows export skipped on failed regression. Added CI software-rendered gameplay screenshot step (not hardware certification); current run did not render. Real-save probe additionally compares inventory, plots, runes, combat and Meadow state. Per-file provenance candidate links aid review but do not establish legal rights.

CI run 47632634030: Cartography passed after the scene-entry fix, but Awakening exposed a related Mono handle error at GreenhavenWorld._Ready loading gate.png. All 2,818 assertions passed; 76/77 suites passed. Runtime village texture references now remain rooted across scene visits (fixed finite path set); this is a candidate lifecycle fix, not yet verified. Render/export steps can collect evidence after a successful build even if regression fails, while the release gate still rejects failed suites.

## Independent review follow-up
Previous HEAD b350bbb. Preserve the strong, static texture cache in scripts/world/GreenhavenWorld.cs: RuntimeTextures and VillageTexture(path) must survive the three-way AI04/05/06 merge. CI 47632326462 reported "Mono Handle is not initialized"; CI 47632634030 reported GreenhavenWorld texture failure. Keep managed Texture2D references alive for process lifetime, route dynamic village texture loads through VillageTexture, never Clear/Dispose the shared cache at scene exit. Keep other AI scene changes and event unsubscriptions. Re-run strict regression and inspect qa_scene_stress_test plus Greenhaven/world suites after integration; no runtime verification claimed here.

The 40 images in docs/qa/reference are documentation-only AI-generated comparison plates; not runtime screenshots, not gameplay proof, not release certification. The directory is excluded from Godot import via .gdignore. Source and derivative hashes are recorded in inventory.json. The release gate remains release_certified=false until owner signs off. See V7_9_OWNER_ACCEPTANCE.md for the exact post-integration procedure.

### V8 asset inventory
Independent review branch figures (PNG, runtime + reference): AI00 117; AI01 19; AI02 9; AI03 10; AI04 28; AI05 43. These are branch review figures, not distinct integrated totals; do not add them to the V7 baseline or imply all paths are new. Run `py tools/qa_beta_evidence.py inventory --output builds/qa/beta-inventory.json` on the final integration HEAD to enumerate each tracked runtime asset and documentation reference by path, SHA256, provenance candidates, classification and actual PNG count. Owner verifies licenses individually; references are not required to have runtime screenshots. No integrated total is asserted before integration.

The branch figures were independently reproduced against actual remote Git trees compared with 6ff0a81; docs/qa/v8-branch-asset-inventory.json lists each changed media path, status, source branch SHA and Git blob SHA (including non-PNG). No source branch was merged.
