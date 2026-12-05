# Week 08 review — v0.8.0-dev (2026-12-05)

Base Week 07: `300e178`. The First Flow technical candidate, not public demo acceptance.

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
| Cold-save probe writer + reader | 6 |
| Total | 336 |

All twelve suites and two independent cold-save processes exited 0. TC-293–330 cover menu startup, missing/corrupt/incompatible/oversize saves, reject unknown item IDs, slots and crop state, checkpoint roundtrip, combat state, exactly-once reward, save overwrite confirmation, new session reset without deleting old save, next-day garden. TC-331–336 write and read three checkpoints across actual separate processes using isolated data directory. Legacy five suites now load the explicit bootstrap fixture; TC-293 verifies new startup scene.

Debug and ExportRelease builds 0 warnings/errors, headless editor import and startup smoke exit 0. Windows export exit 0, 190 ZIP entries, integrity OK. SHA-256: `0db0527f41ec9ebd3f20672cdc080c0abc84630ec5653a0110c11dce84c29850`.

## Technical scope and acceptance
- Full six-scene flow implemented and validated through automated integration, including scene re-entry and local disk save.
- No exact player/Slime position persistence; region spawn only, cooldowns reset, village heals.
- Single manual local slot. Save button requires re-click to overwrite existing save; New adventure leaves disk untouched.
- No claim of final 13/13 player acceptance; actual manual standalone Windows, subjective art and playtest pending.

## Manual playtest checklist
1. Start executable, choose New adventure. Walk, collision, camera, read control hints.
2. Take seeds from chest, plant, water, rest, harvest; gather and sell a resource.
3. Speak with Elara, accept quest. Enter Greenwood, avoid or fight Slime, inspect channel.
4. Save before restoration. Close game, reopen, Continue; verify runes, inventory, HP and dry channel.
5. Restore water, save, close and Continue; verify flowing source, return to village and claim reward.
6. Rest, see seedlings, save, close and Continue. Verify calendar, crop stages, garden, reward cannot repeat.
7. Ask player what they want to do next and why. Record usability/art issues and their willingness to continue.
