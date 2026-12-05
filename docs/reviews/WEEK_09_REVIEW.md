# Week 09 review — v0.9.0-dev (2026-12-06)

Base Week 08: `aeef0fd`.

| Suite | PASS |
|---|---:|
| GameManager | 15 |
| SceneManager | 20 |
| PlayerController | 25 |
| PrototypeWorld | 30 |
| Week01 integration | 20 |
| Week02 visual | 21 |
| Week03 living world | 27 |
| Week04 farming | 32 |
| Week05 NPC | 32 |
| Week06 Greenwood | 34 |
| Week07 Aethercraft | 36 |
| Week08 Save | 38 |
| Week09 Onboarding | 31 |
| Cold-save writer and reader | 7 |
| **Total** | **368** |

All 13 suites and 2 separate cold-save processes exited 0. TC-337–365 (three outfit variants counted separately) test profile validation, prologue/cancel, outfit previews, real interactions, nonblocking guide, schema 2 and schema 1 migration, Continue and map transition. TC-366 verifies profile across process restart. Debug/ExportRelease builds 0 warnings/errors; headless import and title smoke succeeded. Windows export and ZIP integrity succeeded. SHA-256: `e1bd75cd7c89c7a4f8531dbe65e07e53e97868e88085fbd9c2d0586edf649766`.

Manual acceptance still open: verify Windows clean machine, visual readability, keyboard/mouse flow, audio cue volume and timing, and playtest with new players. Audio playback is skipped on the headless display driver; automated test validates its resource. No final public-demo acceptance claim.

## Manual checklist
1. New adventure, invalid and valid names, click three outfit choices, Back/Cancel and Continue.
2. Read all prologue pages; confirm Greenhaven spawn and selected outfit in all directions.
3. Open chest, take seeds, plant, water, rest, meet Elara. Try in a different order; hide and show guide.
4. Enter Greenwood; verify player palette and ambient pixel motes. Save, close executable and Continue.
5. Load a backed-up Week 08 save; confirm prior quest/inventory/crops and default Wanderer.
