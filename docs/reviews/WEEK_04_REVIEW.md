# Week 04 · Homestead & Farming · v0.4.0-dev

Ngày 05/12/2026. Base `09da049`. **Technical candidate; F5/Windows runtime and final art acceptance pending.**

## Day 022–028 results

| Day | Result |
|---|---|
| 022 | Cottage, seed pouch, watering can, sprout, young, mature crop and derived item icon: 7 PNGs with alpha. |
| 023 | Six uniquely indexed FarmPlot nodes, starter seed stock once in storage chest per session. |
| 024 | Plant consumes 1 seed; water once per day; dry plants do not grow. |
| 025 | Cottage rest advances day; 14 days/season, 56 days/year. No real-time clock, weather or season-specific growth yet. |
| 026 | Harvest mature Moonroot yields 1 crop + 1 seed atomically; full inventory prevents harvest without loss. |
| 027 | Wet/dry soil, 3 crop sprites, calendar HUD, state retained across scenes. |
| 028 | All 190 automatic checks PASS; Windows export and ZIP integrity PASS. |

## Test evidence

Godot 4.7.2 .NET; SDK 10.0.401; net8.0 project, Linux host with DOTNET_ROLL_FORWARD=LatestMajor.

| Suite | IDs | PASS | Exit |
|---|---|---:|---:|
| GameManager | TC-001–015 | 15 | 0 |
| SceneManager | TC-016–035 | 20 | 0 |
| PlayerController | TC-036–060 | 25 | 0 |
| PrototypeWorld | TC-061–090 | 30 | 0 |
| Week01Integration | TC-091–110 | 20 | 0 |
| Week02Visual | TC-111–131 | 21 | 0 |
| Week03LivingWorld | TC-132–158 | 27 | 0 |
| Week04Farming | TC-159–190 | 32 | 0 |
| **Total** | | **190** | **0 each** |

Debug and ExportRelease 0 warning / 0 error; editor import and smoke exit 0; final suite logs no ERROR/WARNING. Test TC-172 verifies rollback when only enough capacity for one of two harvest rewards. TC-181–190 cover scene interactions and actual chest button callback, farm growth, harvest, return to scene and starter supply non-duplication.

## Windows x64 package

Export exit 0, PE32+ x86-64 executable, PCK and .NET runtime. ZIP integrity PASS, 190 entries, 73,147,504 bytes. Test class names absent in export DLL. SHA-256:

`fce6e4e50bb2ab7ad2fc1d6148eb73ea499d5a886c31626af28b8839ebe85b27`

## Manual acceptance pending

- [ ] Windows executable runs from the extracted complete directory.
- [ ] Enter Greenhaven; reach cottage, chest and all six plots with keyboard.
- [ ] Transfer seeds, plant/water, sleep twice with watering in between; collect first crop.
- [ ] Visually validate sprites, cottage collision, soil contrast, daily HUD and scale.
- [ ] Leave/return preserves farm; restart resets session; disk save is not implemented.
- [ ] Confirm gameplay satisfaction in future end-to-end slice.

Week 05: Elara NPC, dialogue, garden and limited trade. The First Flow complete playtest is still later.
