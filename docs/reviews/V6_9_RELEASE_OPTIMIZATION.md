# V6.9 — Release engineering / V7.0 candidate

Base: integration/v6.0-living-aetheria-rc (d6675f9). No gameplay content, art direction, shared UI or version bump. Save format remains schema 3 (game versions and serialization schemas are distinct).

## Scope and release conditions

- Preserve future-schema primary **and backup**; corrupt/truncated files do not replace last valid backup. Regression covers staging I/O failure at both paths, stale staging files and downgrade protection.
- Existing 100 scene transitions and 100 save/restore days retained. Scene transition probe records node count, events, post-GC managed bytes, Godot static memory, RSS start/end/peak. These are diagnostic, not a claim of zero memory leakage.
- Asset audit now scans literal C# asset references as well as scene/resource references. Existing provenance notices remain required; dynamic references and ownership require manual review.
- CI activates on V6.9 and V7 integration branches; warning-as-error build and complete discovered-suite coverage prevent silent regression.
- No new visual asset is required for these engineering changes. Existing integrated save feedback and Bright Cozy art remain untouched.

## Target-device manual acceptance (not certified by headless CI)

Use a Windows x64 target PC, record OS, CPU, GPU, RAM, driver, build revision/hash and settings. Run the exported EXE in an isolated profile; retain screenshots and raw telemetry. Record 720p/1080p/1440p/4K, actual capture size, mean FPS, p95/p99 frame time, draw calls, RAM, VRAM and input latency. Run tools/qa_render.py on a graphics-enabled Godot installation for repeatable measurements; measure actual gameplay separately. 60 FPS target corresponds to 16.67 ms per frame; record worst-case Greenwood combat and Greenhaven HUD as well as idle.

Play continuously for at least 120 minutes (not merely an idle window): cycle morning farm, noon Greenwood/combat/Aether, afternoon crafting/land, evening NPC/save/sleep. Record timestamped transitions, memory samples every 5 minutes, any errors, save/reload checkpoints, transaction and land consistency. Reopen the Windows process at end and verify checkpoint. Exercise VI/EN and mouse/keyboard/gamepad. Test real copied saves from V4/V5/V6 separately; never run against originals. Asset/license and gameplay visual review must be signed off before public release.

Block release on crash, save loss, incompatible migration, missing required asset, failed test, build warning/error or missing manual acceptance. A verified archive is an internal QA artifact only.

## Local results (2026-12-06)

- Godot 4.7.2 Mono, .NET build warning-as-error: 0 warnings, 0 errors. Second clean import: zero engine errors.
- 76/76 suites, 2,653 assertions. The initial run had 75/76 due to a test identifier containing a dot (two passing cases not counted); after correcting IDs, recovery suite passed 25/25, and updated stress probe passed 151/151. Evidence summary explicitly combines the initial full run and these two reruns. Gameplay code was unchanged between runs.
- 100 scene transitions: 1,399 nodes before/after, exactly 100 changing and changed notifications; old instances freed. Headless concurrent export workload: p95 1,116.59 ms, maximum 2,728.63 ms; not a target-device benchmark. Managed memory 1,841,960 → 2,281,288 bytes; Godot static 88,487,060 → 93,930,448 bytes; RSS 224,198,656 → 245,825,536 bytes, peak 246,657,024. Cache warm-up versus leak not established by this run.
- 100 in-game days and 100 save/load cycles: existing soak passed 206/206; legacy migration 21/21. Real V4/V5/V6 user saves remain pending.
- 10 autoloads, 9 dependencies, zero static architecture errors; 44 event review candidates (not confirmed leaks); no repeated exact named subscriptions found by heuristic.
- 357 PNGs, 84 literal asset references, zero detected missing/invalid assets; 6 duplicate-content groups retained (shared art ownership and potential semantic differences). Estimate 16,286,000 RGBA bytes, not measured VRAM.
- Windows x64 export verified: 191 files, 76,283,674 bytes, PE x64, PCK, managed runtime, CRC and audio/font notices. Archive built from the base plus working changes; filename/revision reflects base, not final remote commit. CI regenerates from committed branch.
- Technical gate PASS (17 checks); public release WAITING_MANUAL, not certified. No Windows runtime or physical GPU available here. 2-hour and 3–5-hour real gameplay, FPS and visual sign-off remain pending.

Evidence: `evidence/v6.9/summary.json`, `gate.json`, `scene-metrics.txt`.
