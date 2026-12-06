# V6.0 Living Aetheria — integration RC
Base 02dde1e (integration/v5.0-living-fantasy-rc). Seven upstream branches merged with their full commit history:
- AI00 93ea99d character and art
- AI01 ffb392e management UI
- AI02 65bc534 combat
- AI03 ae78bff cinematic and audio
- AI04 fbb4c7f living story
- AI05 3963c1b land and living world
- AI06 0b7634d release quality

## Reconciliation
Combined localization (no duplicate keys), map custom pin + nearest journal artwork, both asset registry sections, combined QA baseline with higher stress/soak floors. Version synchronized to 6.0.0-alpha. Updated two historical image checks to explicitly assert the new 640x360 art paths, not legacy 320x180 dimensions. Audio tests now emit countable TC IDs for all 26 checks. Management shows authoritative Leyline progress and mastery-aware crafting costs; reuses UI rows. Modal close cancels animation tweens. Kept both saved presentation metadata and character wardrobe fields; no save schema bump. Asset sheet review: UI illustration and journal card intentionally differ in detail from terrain sprites; runtime world sprites retain original canvas footprints. Visual approval requires rendered gameplay, not contact sheets.
## Scope limits
Branch docs explicitly identify remaining work: layered character masks are not full hidden silhouettes or a complete hand-drawn action atlas; five leyline categories map current milestones rather than new separate puzzles; Alden is board dialogue; audio score is procedural placeholder; land decoration uses existing owned land, not a complete new purchasable parcel. Do not certify full V5 plan or public demo merely from integration. Hardware, visual, real saves and player experience gates remain pending.

## Final acceptance evidence (2026-12-06)
Tested source tree: `edddddd1d3f1ccf99f52bb3a92b1a33ff1018568` (local revision `2e2d137`, identical to remote merge `76399105cace0ce254b7f5d3e3e77a9f53b09572`). This evidence-only commit changes documentation, not runtime.
- Build: 0 errors, 0 warnings.
- Headless regression: 76/76 suites, 2,641 checks passed, 0 engine error markers. UI suite independently repeated three times (38/38 each).
- Architecture: 10 autoloads, 9 dependencies, 0 audit errors; 44 event review candidates require manual review.
- PNG audit: 344 images decoded, 0 errors. Remaining geometry/illustration review flags are not automatic approval; no palette failures.
- Windows x64 QA export: 191 files, 76,130,040 bytes; ZIP SHA256 `8e66e49c28061b14f4683d448f9c671fe4981b0f3af1e02b2158e5d3c3859e29`. CRC, required files, PE x64, PCK, managed runtime, license notices and manifest passed.
- Technical gate: PASS. Release certified: false. Decision: WAITING_MANUAL.
- Manual gates: rendered 720p/1080p/1440p/4K, Windows launch/play, physical touch and gamepad, GPU FPS/RAM/VRAM profiling, visual and asset license approval, actual V4/V5 player save migration.
No main-branch merge or public release was performed.
