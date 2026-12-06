# V5.9 architecture and release quality
Base integration/v5.0-living-fantasy-rc (02dde1e); later V5.1–5.8 not certified.
## Plan and evidence
- Audit nine autoload definitions and seven direct dependencies, order and version/export metadata. No structural audit errors. Static event scan identifies 42 named-subscription review candidates (mostly scene-owned UI signals); not a proof of duplicate subscriptions or leaks. Avoid speculative cross-module refactoring on release branch.
- Stress 100 transitions via production SceneManager; verify old scene deletion, node budget, exact 100 changing/changed callbacks. Record p95/max latency and managed/static memory snapshots. Headless results do not measure GPU or process RSS.
- 100 save/load cycles across 100 days; retain coins, upgraded land, bag/chest slots, appearance and guide state. Synthetic legacy schema and missing fields; reject invalid gender/newer schema. Prevent newer schema overwrite and preserve backup.
- 4 logical resolution mappings, sample Vietnamese glyphs, mouse/keyboard and gamepad input mappings. Physical device and rendered UI approval pending.
- Asset inventory and provenance document index: 353 runtime asset files, 331 PNG, two readable fonts. License approval remains manual; no claim of commercial clearance. References provided by user are direction only, not shipped asset sources.
- Keep current runtime/export version aligned (2.60.1-dev/2.60.1.0); QA milestone V5.9 is not a public release version. Save schema 3 unchanged.
## Gate
Technical checks required; missing/broken archive, engine errors, missing suites, architecture or asset errors block. Strict publication gate fails closed pending Windows launch, physical controller/touch, actual V4/V5 player-save migration, visual and license approval, rendered FPS/RAM/VRAM/draw calls at 720p/1080p/1440p/4K. 60 FPS target requires target hardware measurement.
## Reproduce
Run dotnet build, Godot .NET import (verify second pass), tools/qa_assets.py, tools/qa_architecture.py, tools/qa_run.py, tools/qa_render.py, tools/qa_package.py. Release gate requires --architecture builds/qa/architecture.json in addition to --summary, --assets, --package; use --require-certified for publication.
## Final results
Full post-fix run: 73/73 suites, 2580 checks passed, zero engine errors. Build zero warnings/errors. 100 transitions, 1300 nodes before/after, elapsed 51033 ms, p95 1347.57 ms, max 2795.42 ms (shared headless environment); managed 6984048 bytes, static 90296612 bytes. Save soak 206/206; layout 25/25. Windows x64 package 190 entries, 75576133 bytes; verified 15/15 gate checks, including exact Noto font notice. Strict gate returns 1 pending manual review; missing package returns 1 with BLOCKED. Runtime compiled from local bf290c0; later commits only packaging, tooling and evidence. CI has not yet been verified remotely.
