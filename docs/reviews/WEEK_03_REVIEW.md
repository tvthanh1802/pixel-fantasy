# Week 03 · Living World Foundation · v0.3.0-dev

Ngày 05/12/2026. Base asset commit `fb70e32`. **Technical candidate; Windows runtime and visual review pending.**

## Day 015–021

| Day | Kết quả |
|---|---|
| 015 | Greenhaven map mới 640×352 px (880 tiles, 62 water cells), 28 props, 8 pickups; 12 environmental sprites + 16 tile atlas. |
| 016 | E tương tác đối tượng gần nhất trong bán kính 24 px; rương mở đúng ngữ cảnh; bị chặn khi pause hoặc panel đang mở. |
| 017 | Wood/Stone pickups with stable IDs; full bag leaves pickup intact; no duplicate after reload of scene. |
| 018 | ItemDefinition Resource, InventoryModel 16 slot per bag/chest, max stack 99 (playtest hypothesis); atomic transfer and events. |
| 019 | HUD, 8-slot hotbar, 16-slot bag + chest panel. Four new original pixel-art UI PNGs. I/Esc close/open, click stack transfer. |
| 020 | SessionInventory Autoload keeps collected IDs and inventories across scene transitions; feedback, movement lock; no disk save yet. |
| 021 | Debug/ExportRelease and 158 headless automatic checks passed; Windows package validated. |

## Test evidence

Environment: Godot 4.7.2 .NET and SDK 10.0.401, target net8.0, Linux host with DOTNET_ROLL_FORWARD=LatestMajor. Exact Godot engine and SDK downloaded; official Windows x64 template files extracted from corresponding .NET template archive.

| Suite | IDs | PASS | Exit |
|---|---|---:|---:|
| GameManager | TC-001–015 | 15 | 0 |
| SceneManager | TC-016–035 | 20 | 0 |
| PlayerController | TC-036–060 | 25 | 0 |
| PrototypeWorld | TC-061–090 | 30 | 0 |
| Week01Integration | TC-091–110 | 20 | 0 |
| Week02Visual | TC-111–131 | 21 | 0 |
| Week03LivingWorld | TC-132–158 | 27 | 0 |
| **Tổng** | | **158** | **0 mỗi suite** |

Debug and ExportRelease builds: 0 warnings / 0 errors. Smoke exit 0. First editor import aborted on engine editor singleton teardown after assets imported; subsequent import exit 0 and no errors in final smoke/suite logs. First Week03 suite stopped after 16 checks due to test runner accessing an already disposed node after switching scenes; fixed test runner ownership, then all 27 passed. TC-154 exercises actual inventory UI button callback. After decorative prop placement was adjusted, reran Week03 suite 27/27 and Windows export.

## Windows package

Export exit 0, no ERROR/WARNING; PE32+ x86-64 GUI EXE, PCK and .NET runtime files. ZIP integrity PASS, 190 entries, 73,114,314 bytes. Export DLL checked for test class names (not present). SHA-256:

`7696be3c422b80e2488e07c1e33e3aa19c8ca5ab30bf02868f11bc7604b75dac`

Package not committed to Git. Windows standalone runtime has not been run in this Linux environment.

## Manual acceptance (pending)

- [ ] F5/EXE → Enter Greenhaven; movement and camera, feet anchors, water and prop collision.
- [ ] E near wood/stone; test full bag, nearest target, feedback, no duplicate.
- [ ] I/Esc, 1–8, chest transfer both directions, UI readability at integer scale.
- [ ] Prototype → Greenhaven again, state retained. Exit/restart resets session as designed.
- [ ] Visual approval of art, tile transitions and placement on Windows; map preview is composite of actual scene assets, not runtime screenshot.
- [ ] Standalone Windows launch with complete extracted package.

## Next milestone

Week 04: Homestead and Moonroot, 6 usable plots: seeds, planting, watering, growth/harvest and day progression as needed. No boss, full open world, land expansion or other out-of-slice work. The First Flow remains the acceptance target, not yet achieved.
