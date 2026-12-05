# Build & Export

## Môi trường

Godot 4.7.2 .NET, .NET SDK 10.0.401, target Windows Desktop x64 `net8.0`. Đặt `$godot` thành đường dẫn Godot .NET console executable. Chạy từ thư mục project. Các lệnh build, import, smoke và suite bên dưới đã chạy trong Day 007. Giữ build và editor import chạy tuần tự.

```powershell
dotnet build
& $godot --headless --path . --editor --import
& $godot --headless --path . --quit-after 15
& $godot --headless --path . res://tests/game_manager_test.tscn --quit-after 7000
& $godot --headless --path . res://tests/scene_manager_test.tscn --quit-after 7000
& $godot --headless --path . res://tests/player_controller_test.tscn --quit-after 7000
& $godot --headless --path . res://tests/prototype_world_test.tscn --quit-after 7000
& $godot --headless --path . res://tests/week01_integration_test.tscn --quit-after 7000
dotnet build -c ExportRelease -p:GodotTargetPlatform=windows --force
```

Kiểm tra đủ ID PASS theo [Test Report](reviews/WEEK_01_TEST_REPORT.md). Giới hạn frame chỉ là cầu chì, exit 0 khi hết frame chưa chứng minh test chạy đủ. Trong sandbox Day 007, APPDATA và TEMP cho Godot được trỏ tới thư mục riêng trong cache workspace. Nếu import báo `Safe save failed`, kiểm tra exit, hash `project.godot`, Main Scene, Autoload, Input Map, layer, UID và metadata. Day 007 vẫn tái hiện lỗi này, 0 resource tracked đổi hash.

## Windows x64

Cài export templates của đúng bản Godot **4.7.2 .NET** qua **Editor → Manage Export Templates**. Có thể dùng Install from File với gói .NET tương ứng. Godot tìm `windows_debug_x86_64.exe` và `windows_release_x86_64.exe` dưới `Godot/export_templates/4.7.2.stable.mono` trong AppData hiệu lực. Hai file thiếu ở môi trường đã kiểm tra. [Tài liệu export Godot](https://docs.godotengine.org/en/stable/tutorials/export/exporting_projects.html)

Preset **Windows Desktop** dùng x86_64, PCK riêng, metadata số Windows `0.1.0.0`, mô tả có `0.1.0-dev` và cấu hình renderer hiện tại. Filter loại tests, docs, README và builds. MSBuild loại `tests/**/*.cs` khỏi ExportRelease và ExportDebug. Debug vẫn chạy full suite. Resource audit đối chiếu filter và kiểm tra trực tiếp DLL ExportRelease để xác nhận test classes bị loại. [Tùy chọn Windows của Godot](https://docs.godotengine.org/en/stable/classes/class_editorexportplatformwindows.html)

```powershell
New-Item -ItemType Directory -Force builds/windows/v0.1.0-dev, builds/packages
& $godot --headless --path . --export-release "Windows Desktop" "builds/windows/v0.1.0-dev/PixelFantasy.exe"
```

Lệnh đã thử và trả exit 1 vì thiếu templates. EXE, PCK phát hành và dependencies chưa có. Sau khi export đạt, giữ nguyên EXE, PCK và mọi DLL hoặc thư mục Godot .NET sinh ra. Chạy EXE từ thư mục export khi editor đã đóng, kiểm tra spawn, movement, collision, đổi scene, đóng rồi mở lại. Kiểm tra trên Windows sạch trước khi kết luận về yêu cầu runtime ngoài thư mục build.

Nén toàn bộ thư mục export thành `builds/packages/PixelFantasy-v0.1.0-dev-windows-x64.zip`, giải nén sang thư mục khác và chạy lại. Ghi kích thước build/ZIP, commit, ngày export và SHA-256. Các bước chạy EXE và đóng gói standalone chưa chạy vì export BLOCKED.

## Resource audit Day 007

`--export-pack "Windows Desktop" builds/packages/week01-resource-audit.zip` exit 0 với cảnh báo export. Archive cục bộ có 41 entry, 22.744 byte. Kiểm tra thấy Main, Player, World, TestWorld, TileSet và texture import. Không thấy tests, docs, EXE hoặc DLL. Đây là bằng chứng filter tài nguyên. SHA-256 `C285BBF02F2B3230ADB5E4610BE0FBF1A1796DD5E528BC204532BA5A17D26064`. Thư mục builds được Git ignore.


## Week 02 candidate · 0.2.0-dev

Sau khi chạy năm suite trên, chạy thêm:

```powershell
& $godot --headless --path . res://tests/week02_visual_test.tscn --quit-after 7000
```

Kiểm tra **131 PASS** (110 hồi quy và 21 mới). Preset lịch sử Week 02 là 0.2.0.0; export vào `builds/windows/v0.2.0-dev/PixelFantasy.exe`. Các lệnh v0.1.0 ở trên là hồ sơ lịch sử của Week 01, không phải đường dẫn build mới. Export Windows x64 Week 02 đã thành công sau khi cài templates đúng phiên bản; ZIP 189 file đã kiểm tra toàn vẹn. Standalone chưa chạy trên Windows. Xem [Review Week 02](reviews/WEEK_02_REVIEW.md).


## Week 03 candidate · 0.3.0-dev

Chạy đủ sáu suite trước và thêm:

```powershell
& $godot --headless --path . res://tests/week03_living_world_test.tscn --quit-after 7000
dotnet build -c ExportRelease -p:GodotTargetPlatform=windows --force
& $godot --headless --path . --export-release "Windows Desktop" "builds/windows/v0.3.0-dev/PixelFantasy.exe"
```

Mục tiêu 158 test, xác nhận mỗi suite có đủ ID. F5 → Enter Greenhaven; kiểm tra E, I, Esc, 1–8, nhặt đủ gỗ/đá, chuyển stack sang rương và lấy lại, quay về Prototype rồi trở lại để xác nhận trạng thái. Xem report Week 03 cho kết quả thực tế.


## Week 04 candidate · 0.4.0-dev
Run all previous suites plus `res://tests/week04_farming_test.tscn` (32 additional cases, target 190). Export to `builds/windows/v0.4.0-dev/PixelFantasy.exe`. On Windows: Enter Greenhaven, take six seeds, plant/water, rest twice with watering between, harvest and replant, verify scene transition retention and date.

## Week 05 candidate · 0.5.0-dev
Run all previous suites plus `res://tests/week05_npc_test.tscn` (32 additional cases, target 222).
ExportRelease Windows desktop target: `builds/windows/v0.5.0-dev/PixelFantasy.exe`.
Windows acceptance: enter Greenhaven, talk to Elara, accept mission, trade, close modal, leave and return, verify bag/coins/quest. Actual Windows manual acceptance remains pending.

## Week 06 · 0.6.0-dev
Run ten suites including `res://tests/week06_greenwood_test.tscn` (34 new cases, target 256). Export to `builds/windows/v0.6.0-dev/PixelFantasy.exe`. Manual acceptance: accept quest, enter forest, test attack and avoidance, inspect channel, return, verify Elara dialogue and persistence; test safe retreat and inventory modal. 

## Week 07 · 0.7.0-dev
Run eleven suites including `res://tests/week07_aethercraft_test.tscn` (36 new cases, target 292). Export to `builds/windows/v0.7.0-dev/PixelFantasy.exe`. Manual playtest: follow puzzle clue, activate water, check both source and village, receive seeds once, sleep and revisit garden.

## Week 08 · 0.8.0-dev
All twelve suites including `res://tests/week08_save_test.tscn` (38 new cases). Additional cold-save probe runs twice in distinct headless processes in an isolated data directory on Linux:
```sh
probe=$(mktemp -d)
XDG_DATA_HOME="$probe" "$godot" --headless --path . res://tests/week08_cold_save_probe.tscn -- --write
XDG_DATA_HOME="$probe" "$godot" --headless --path . res://tests/week08_cold_save_probe.tscn -- --read
```
Six additional checks, target 336 total. Export to `builds/windows/v0.8.0-dev/PixelFantasy.exe`. Save slot `user://first_flow_v1.json`, manual Save, confirm overwrite, Continue at region spawn. Test three checkpoints and close executable between each load. Never overwrite a player's real save in a test. F5 opens title menu; legacy bootstrap fixture remains for prior regression suites.

## Week 09 · 0.9.0-dev
Run all previous suites plus `res://tests/week09_onboarding_test.tscn` (31 checks), plus one extra check on cold reader, target 368 total. Export to `builds/windows/v0.9.0-dev/PixelFantasy.exe`. On Windows, test cancel/back, name entry, three outfits, prologue, guide action feedback, outfit across map transitions, schema 1 loading and save/reload. Verify actual audio and visual legibility.

## Week 10 · 0.10.0-dev
Run all prior suites plus `res://tests/week10_ux_test.tscn` (31 checks). Cold probe adds two checks for settings persistence, target 401 total. Export directory `builds/windows/v0.10.0-dev`. Manual test Settings from title and world, slider/mute, reduced ambient motion, large dialogue, contrast, map controls M/F1/Esc, safe pause in Greenwood, persistence after executable restart. Preference file independent of save: `user://preferences_v1.json`.

## Week 11 · 0.11.0-dev
Run all prior suites plus `res://tests/week11_audio_test.tscn` (32 checks); cold reader adds one mixer check, target 434. Export directory `builds/windows/v0.11.0-dev`. Manual test headphones/speakers, master/SFX/ambience mute and restart, walk/collision footsteps, positive vs rejected interaction, forest combat, pause and restore, check positional water at both sites, reload without repeated completion chime. Inspect wind-chime scale and reduced-motion sparkle suppression.

## Week 12 · 0.12.0-dev
Run all prior main suites plus `res://tests/week12_bilingual_test.tscn` (44 checks). Cold reader verifies the Vietnamese setting survives a process restart (+1 check). Total 479. Export to `builds/windows/v0.12.0-dev/PixelFantasy.exe`. Manual acceptance: title Settings → Language → Tiếng Việt → Apply; check Vietnamese diacritics, character creation, dialogue (including large font), inventory, journal, puzzle, notifications and English switch-back. Restart and check language persistence. Use a disposable test save to verify Recover backup; never corrupt a real player's save.

## Week 13 · 0.13.0-dev
Run all prior main suites plus `res://tests/week13_profiles_test.tscn` (32 checks); cold writer/reader add four checks for independent profile files, target 515. Export `builds/windows/v0.13.0-dev/PixelFantasy.exe`. Manual acceptance: use disposable saves to check slot 1 legacy discovery, start slot 2, save, return to menu, open slot 1, switch language, verify each preview and per-slot backup, restart and select slot 2. Verify text clipping under long Vietnamese names. No deletion UI. 

## Week 14 · 0.14.0-dev
Run all prior suites plus `res://tests/week14_day_night_test.tscn` (37 checks), +1 cold check for per-slot clocks, target 553. Export `builds/windows/v0.14.0-dev/PixelFantasy.exe`. Manual: start 06:00, observe sky tint through afternoon/evening/night, inspect glowing lanterns at village, verify Elara's three stations and journal markers, inventory/modal pause, forest transition, overnight farm growth, save at night and restart. Validate HUD legibility and evening lighting on Windows; time speed subject to playtest.

## Week 15 · 0.15.0-dev
Run all previous suites plus `res://tests/week15_weather_test.tscn` (36 checks), +1 cold test for deterministic weather across save slots. Target 590. Export `builds/windows/v0.15.0-dev/PixelFantasy.exe`. Manual: sleep from day 5 to 6; inspect rain, puddles, sky tint, HUD, forecast, automatic watering, planting during rain, cross-region continuity, reduced motion and Ambience mixer; save/restart same weather. Seasonal weighting and subjective sound/light quality require playtest.

## Week 16 · 0.16.0-dev
Run all prior suites plus `res://tests/week16_crafting_test.tscn` (37 checks) and two new cold save checks. Target 629. Export `builds/windows/v0.16.0-dev/PixelFantasy.exe`. Manual: follow Week 16 plan; inspect sprites, workshop spacing, modal input, affordability, wand watering, both languages and restart.

## Week 17 · 0.17.0-dev
Run all prior suites plus `res://tests/week17_gathering_test.tscn` (52 checks) and two added independent process checks. Target 683. Export `builds/windows/v0.17.0-dev/PixelFantasy.exe`. Manual acceptance: follow Week 17 plan, check both maps, tool crafting pages, sale and cooldown before/after quit/restart. Actual Windows visual/audio review remains pending.

## Week 18 · 0.18.0-dev
Run all prior suites plus `res://tests/week18_land_test.tscn` (50 checks) and two extra independent process checks. Target 735. Export `builds/windows/v0.18.0-dev/PixelFantasy.exe`. Manual acceptance: land board, cancellation and exact charge, unlocked plots and new sprite; check rain/wand and save/reload on Windows.

## Week 19 · 0.19.0-dev
Run all prior suites plus `res://tests/week19_crop_test.tscn` (39 checks) and two added cold-save probes. Target 776 PASS. Export `builds/windows/v0.19.0-dev/PixelFantasy.exe`. Manual: check both shop pages/languages, selected seeds, crop render and season change, harvest and restart.

## Week 20 · 0.20.0-dev
Run all prior suites plus `res://tests/week20_cooking_test.tscn` (40 checks) and two added cold-save probes. Target 818 PASS. Export `builds/windows/v0.20.0-dev/PixelFantasy.exe`. Manual: inspect hearth, map, both languages, modal lock, craft and consume on low/full HP, cooldown and restart.

## Week 21 · 0.21.0-dev
Run all prior suites plus `res://tests/week21_friendship_test.tscn` (44 checks) and two added cold-save probes. Target 864 PASS. Export `builds/windows/v0.21.0-dev/PixelFantasy.exe`. Manual: NPC proximity, both languages, gift caps and time, migration and restart.

## Week 22 · 0.22.0-dev
Run all previous suites plus `res://tests/week22_requests_test.tscn` (39 checks) and two added cold-save probes. Target 905 PASS. Export `builds/windows/v0.22.0-dev/PixelFantasy.exe`. Manual: board collision, both languages and large dialogue, acceptance/delivery after restart, reward balance.

## Week 23 · 0.23.0-dev
Run all previous suites plus `res://tests/week23_mine_test.tscn` (42 checks) and two added cold-save probes. Target 949 PASS. Export `builds/windows/v0.23.0-dev/PixelFantasy.exe`. Manual: walkable route and collisions, mine visuals/lighting, bilingual journal and workshop, new region checkpoint.

## Week 24 · 0.24.0-dev
Run all prior suites plus `res://tests/week24_memory_test.tscn` (39 checks) and two added cold-save probes. Target 990 PASS. Export `builds/windows/v0.24.0-dev/PixelFantasy.exe`. Manual: walk to Lyra/tablets, J journal and review buttons, both languages and large text; save/restart.

## Week 25–26 · 0.26.0-dev
Run all prior suites plus `res://tests/week25_cartography_test.tscn` (26 checks), `res://tests/week26_forge_test.tscn` (24 checks), and two additional cold probes. Target 1042 PASS. Export `builds/windows/v0.26.0-dev/PixelFantasy.exe`. Manual: compass and bearings, survey terrain, chart display, forge and three-page workshop, recipe balance and restart.

## Week 27–28 · 0.28.0-dev
Run all prior suites plus `res://tests/week27_construct_test.tscn` (26), `res://tests/week28_mill_test.tscn` (24), and two additional cold probes. Target 1094 PASS. Export `builds/windows/v0.28.0-dev/PixelFantasy.exe`. Manual: sentinel encounter and dodge timing, walking route, mill, crop visuals, shop and cooking layout at 640×360 both languages; save/restart.

## Week 29–30 · 0.30.0-dev
Run all prior suites plus `res://tests/week29_sanctuary_test.tscn` (25), `res://tests/week30_care_test.tscn` (24) and two added cold probes. Target 1145 PASS. Export `builds/windows/v0.30.0-dev/PixelFantasy.exe`. Manual Windows acceptance: wildlife/sanctuary terrain, shelter collision, both languages and large dialogue, day/night, gift and sale.

## Week 31–32 · 0.32.0-dev
Run prior suites and week31_tea_garden_test (21), week32_tea_friendship_test (16), two new cold probes. Target 1184 PASS. Export Windows x64 v0.32.0-dev. Manual: walking to pavilion, UI fit, tea crop and tea sharing.

## Weeks 33–34
Run all previous suites plus week33_expedition_test (20), week34_farm_helper_test (18), and two cold-process checks in the existing probe. Target 1224 PASS. Export Windows x64 v0.34.0-dev. Manual: check board and station reachability, localized panel fit, day/night helper and assignment across regions.

## Week 35–36
Run 40 main suites plus cold writer/reader; target 1262 PASS. Windows x64 export v0.36.0-dev. Manual: pump channel position, dock entry/exit, island plot/chest/rest interactions, map and language fit.

## Week 37–38
Run 42 main suites and two cold probes, target 1306 PASS. Export v0.38.0-dev Windows x64. Manual orchard sign and three growth stages, honey indicator, rain delay and trade page.

## Week 39–42 candidate
Run 44 main suites and two cold probes, target 1366 PASS. Export v0.42.0-dev Windows x64. Manual check: island shelter sprites, care modal and input lock, product readiness, fishing dock, pond progression and localized cooking/trade pages.

## Week 43–52 candidate
Run 47 main suites and two cold probes, target 1442 PASS. Export v0.52.0-dev Windows x64. Manual check: duck habitat, greenhouse structure/three plots, new crop frames, shop and cooking both-direction paging, weekly board, island gathering sites, lighthouse before/after, emitter, save compatibility.

## Week 60 — Quality and Tide Cove
Week 60: 48 main suites and two cold probes, target 1486 PASS. Export v0.60.0-dev Windows x64. Manual check: legacy save migration on copies; second bag and third chest page; return from greenhouse; collision; timing fishing; alternate order menu; tide shrine and flower.
