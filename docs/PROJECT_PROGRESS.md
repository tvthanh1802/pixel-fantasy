# Tiến độ dự án

| Mục | Giá trị |
| --- | --- |
| Project | PixelFantasy |
| Phiên bản | v0.11.0-dev |
| Giai đoạn | Living World & Audio Polish |
| Tuần | Week 11 |
| Buổi | Day 077 candidate |
| Cập nhật | 2026-12-06 |

## Day 007 · Weekly Review & Windows Build

**Milestone BLOCKED.** `v0.1.0-dev` đã sẵn sàng kiểm thử từ editor. Windows executable, kiểm thử standalone và nghiệm thu thủ công còn chờ.

| Task | Kết quả |
| --- | --- |
| PF-001–010 | NOT RUN theo từng ID vì thiếu hồ sơ gốc. Commit Day 001, project, SDK, Git và build hiện tại đã xác minh. |
| PF-011–035 | PASS kỹ thuật theo checkpoint và 90 hồi quy. |
| PF-036 | PASS. Review kiến trúc Core, Player và World. |
| PF-037 | PASS. Không phát hiện crash hoặc lỗi cốt lõi trong luồng kiểm tra. |
| PF-038 | PASS. 90 hồi quy và 20 tích hợp, 10 vòng đổi qua lại. |
| PF-039 | BLOCKED. Thiếu Windows x64 templates .NET 4.7.2. |
| PF-040 | PASS. Hoàn thành tài liệu, audit và kế hoạch Week 02. |

- Debug build và ExportRelease cuối cùng đều exit 0, 0 warning, 0 error. Smoke exit 0. Năm suite exit 0, 110 PASS.
- Windows export exit 1, chưa có EXE hoặc ZIP standalone. Resource audit ZIP exit 0 với cảnh báo, đã kiểm tra filter. Kết quả F5 và standalone là NOT RUN.
- Giữ nguyên kiến trúc gameplay. Loại test khỏi export resource và assembly ExportRelease/ExportDebug. Debug build giữ đủ năm suite.
- ISSUE-001 OPEN · Safe save vẫn tái hiện. Hash source/resource tracked giữ nguyên, probe ghi/thay file đạt. ISSUE-002 OPEN · thiếu tài liệu thiết kế và hồ sơ Day 001. ISSUE-003 CLOSED · push Day 002. ISSUE-004 OPEN · thiếu template export x64.
- Nợ kỹ thuật còn lại gồm helper lặp giữa test, debug UI và art placeholder.

Chi tiết tại [Weekly Review](reviews/WEEK_01_REVIEW.md), [Test Report](reviews/WEEK_01_TEST_REPORT.md) và [Build & Export Guide](BUILD_AND_EXPORT.md).

### Buổi tiếp theo

Hoàn tất F5 và Windows export/standalone để nghiệm thu Week 01. Week 02 chuẩn bị Player sprite direction, idle/walk và Camera2D có bounds. Xác nhận art direction và chạy lại regression khi thay đổi.


## Day 006 · Prototype World

| Task | Kết quả |
| --- | --- |
| PF-031 | PASS. Bốn PNG tự tạo import được và cấu hình Nearest. |
| PF-032 | PASS. TileSet 16×16 có ba TileMapLayer và 880 ô nền. |
| PF-033 | PASS. Physics chặn cây, đá, nước và bốn cạnh. |
| PF-034 | PASS headless. Bootstrap, spawn, movement và đổi scene hoạt động trên World. |
| PF-035 | PASS. Build, smoke test, 60 hồi quy và 30 test mới đạt. |

Day 005 ở commit `8c23474`. Build và 60/60 test baseline đạt trước khi chỉnh sửa. Day 006 build exit 0 với 0 warning và 0 error. Smoke test và bốn suite đều exit 0 với 90/90 PASS. F5, đánh giá hiển thị bằng mắt và review còn chờ.

World dùng map 40×22 ô, giữ viewport và các Autoload. Layer 1 dành cho World, layer 2 dành cho Player. Bụi cây trang trí, gốc cây và đá có collision, hồ dùng TileSet physics và biên dùng StaticBody2D.

- ISSUE-001 · OPEN. Editor import tuần tự thoát 0 và tạo đủ bốn metadata import. Vẫn xuất hiện `Safe save failed`. Hash project.godot giữ nguyên và scene cũ không xuất hiện lại.
- ISSUE-002 · OPEN. Chưa tìm thấy GDD gốc hoặc ART_DIRECTION trong repo.

### Buổi tiếp theo

Day 007 — Weekly Review & Windows Build. Đối chiếu PF-001–PF-010 với hồ sơ Day 001 và tổng hợp PF-011–PF-035, 90 test và các issue còn mở. Repo chưa có Windows export preset. Chưa tìm thấy Windows export template trong thư mục tiêu chuẩn đã kiểm tra. Trước v0.1.0-dev, xác minh đúng template .NET 4.7.2, cấu hình preset Windows, chạy F5, xuất thử và chạy bản export độc lập.


## Day 005 · Input & Player Controller

| Task | Kết quả |
| --- | --- |
| PF-026 · Input Map | PASS. Bốn action có đúng mapping WASD vật lý và phím mũi tên. |
| PF-027 · Player Scene | PASS. Scene độc lập có CharacterBody2D, sprite Nearest và collision ở chân. |
| PF-028 · Movement | PASS. Tám hướng, tốc độ 80 pixel/giây, đo tốc độ chéo, dừng, hướng nhìn và pause/resume. |
| PF-029 · Spawn | PASS headless. World tạo một Player đúng marker, giải phóng khi rời scene và tạo lại khi quay về. |
| PF-030 · Kiểm thử và tài liệu | PASS. Build, smoke test, 35 regression và 25 test Player đạt. |

World sở hữu vòng đời Player và đổi tọa độ marker về không gian local của Entities. Player dùng Input Map và physics của Godot. Nút debug dùng chuột, loại bỏ keyboard focus để phím mũi tên tiếp tục điều khiển Player. Tốc độ mặc định được giữ ở 80 pixel/giây.

- Checkpoint Day 004 `0943f6a` đã push. Baseline build và 35/35 test đạt khi chạy lại.
- Day 005 build exit 0, 0 warning, 0 error. Smoke và ba test suite đều exit 0.
- TC-001–TC-035 và TC-036–TC-060 đều PASS. Mapping được kiểm tra qua cấu hình engine. Movement được kiểm tra bằng action mô phỏng và đo displacement qua physics frame.
- Manual F5 Day 003, Day 004 và Day 005 chưa có kết quả xác nhận. Day 005 còn review và kiểm thử bàn phím vật lý theo checklist README.

### Vấn đề cập nhật

- ISSUE-001 · OPEN. Import editor chạy sau build, sprite được import và tiến trình exit 0. Vẫn có `Safe save failed`. Hash project.godot, startup scene, Autoload và Input Map giữ nguyên. Scene cũ ở thư mục gốc không xuất hiện.
- ISSUE-002 · OPEN. GDD gốc và một số tài liệu Day 001 vẫn thiếu.

### Buổi tiếp theo

Day 006 — Prototype World. Dùng World, Entities và PlayerSpawn hiện có để dựng môi trường thử nghiệm.


## Day 004 · Scene Management

| Task | Kết quả |
| --- | --- |
| PF-021 · SceneManager | PASS. Một Autoload bền qua các lần đổi scene. |
| PF-022 · World và TestWorld | PASS. Hai scene tải được, nút debug đổi qua lại và PlayerSpawn tồn tại trong World. |
| PF-023 · Transition | PASS. Validation, pause, event và vòng đời scene đã được kiểm thử. |
| PF-024 · Bootstrap | PASS headless. Main tự chuyển sang World và GameManager vẫn Playing. |
| PF-025 · Kiểm thử và tài liệu | PASS. Build, smoke test và 35 case tự động đạt. |

SceneManager xử lý yêu cầu đổi scene qua API Godot, chờ `SceneTree.SceneChanged` để xác nhận. `CurrentScenePath` đọc scene thực tế từ SceneTree. GameManager giữ quyền sở hữu trạng thái và pause. Hai runner test tự chuyển ra root trước khi thay scene, rồi kết thúc qua exit code của SceneTree.

- `dotnet build` với SDK 10.0.401, target desktop `net8.0`, 0 warning, 0 error.
- Godot 4.7.2 .NET headless. Smoke test exit 0, log xác nhận World đã sẵn sàng.
- TC-001 đến TC-015 đạt 15/15. TC-016 đến TC-035 đạt 20/20. Hai suite exit 0.
- Kiểm thử F5 và review của người dùng còn chờ. Checklist nằm trong README.

## Vấn đề hiện tại

- ISSUE-001 · OPEN. `--headless --path . --editor --import` chạy sau khi build hoàn tất. Kiểm tra ghi file thử trong AppData của workspace thành công. Godot vẫn báo `Safe save failed` và thoát mã 0. Hash của `project.godot` không đổi và scene cũ không xuất hiện lại. Chưa xác định được file mà Godot không ghi được.
- ISSUE-002 · OPEN. GDD gốc và một số tài liệu Day 001 còn thiếu.
- ISSUE-003 · CLOSED. Commit Day 002 `18c9ef8` đã được push.
- Checkpoint Day 003 `64ba2c3` đã được push trước khi triển khai Day 004.

## Buổi tiếp theo

Day 005 — Input & Player Controller. Dùng `World/Entities` và `World/SpawnPoints/PlayerSpawn` để tích hợp Player.

## Lịch sử

- Day 001. Khởi tạo project Godot .NET và Git, commit `31954c9`.
- Day 002. Cấu trúc module, namespace, bootstrap và TDD, commit `18c9ef8`. PF-011 đến PF-015 đạt.

### Day 003 · Game Bootstrap & GameManager

## Đã hoàn thành

| Task | Kết quả |
| --- | --- |
| PF-016 · GameInfo | PASS. Tập trung tên và phiên bản, đồng bộ tài liệu. |
| PF-017 · GameState | PASS. Ba trạng thái và ba chuyển đổi hợp lệ. |
| PF-018 · GameManager | PASS. Đồng bộ pause, thông báo có previous và current. |
| PF-019 · Bootstrap | PASS. Một Autoload khởi tạo trước Main Scene. |
| PF-020 · Kiểm thử và tài liệu | PASS. Build, smoke test và 15 test case đạt. |

## Quyết định kiến trúc

GameManager sở hữu trạng thái phiên qua một Autoload. Main khởi động phiên thông qua `StartGame()`. C# event phát sau khi trạng thái và pause của cây đã đồng bộ. Scene kiểm thử riêng dùng Autoload thật và nạp Main Scene sau khi kiểm tra `Initializing`.

## Kiểm thử

- `dotnet build` với SDK 10.0.401, target desktop `net8.0`, 0 warning, 0 error.
- Godot 4.7.2 .NET, `--headless --path . --quit-after 5`. Exit 0, đủ năm dòng bootstrap đúng thứ tự.
- `--headless --path . res://tests/game_manager_test.tscn`. Exit 0, TC-001 đến TC-015 đều PASS.
- F5 trong Godot Editor. NOT RUN.

## Vấn đề đã biết và phần còn lại

- ISSUE-001 còn mở. Lần `--headless --path . --editor --import` chạy chồng với build báo lỗi tạo Autoload và thoát `0xC0000005`. Sau khi build xong, chạy lại với APPDATA trong workspace, import thoát 0, tạo được Autoload và vẫn báo `Safe save failed` ở bước ghi file. Nguyên nhân cụ thể của lỗi ghi chưa xác định.
- ISSUE-002 còn mở. GDD gốc và tài liệu Day 001 còn thiếu.
- ISSUE-003 đã xác nhận. Push Day 002 thành công và tại preflight `main` cùng `origin/main` trỏ đến `18c9ef8`.
- Trong lúc kiểm thử, một scene cũ trỏ tới `res://Main.cs` xuất hiện tại thư mục gốc và cấu hình bị ghi lại. Đã khôi phục cấu hình Main Scene và Autoload, giữ bản scene cũ tại `.godot/day003-legacy-root-main.tscn`.
- Còn review, kiểm thử F5 và xác nhận commit/push Day 003.

## Buổi tiếp theo

Day 004 — Scene Management. Xác định quyền sở hữu yêu cầu đổi scene và cách giữ trạng thái phiên qua các lần chuyển scene.

## Day 008 — Chốt thiết kế tiền sản xuất

Đã lưu World Bible v4.1, GDD v1.2, đặc tả The First Flow v1.0, định hướng mỹ thuật và roadmap Day 009–014. GDD v1.2 là bản tham chiếu hiện hành. Việc khôi phục tài liệu gốc Day 001 và xác nhận bản xuất Windows của tuần 1 vẫn còn mở. Tiến độ gameplay của lát cắt được theo dõi riêng theo 13 tiêu chí nghiệm thu.


## Day 009–014 · Visual Foundation candidate

- Day 009: khôi phục concept Greenhaven, Greenwood và các phương án Wanderer từ cuộc thảo luận dự án. Chọn A làm hướng thử nghiệm, chưa duyệt cuối.
- Day 010: đưa sprite idle nguồn gốc nội bộ vào atlas runtime.
- Day 011: nối thêm bốn frame walk mỗi hướng.
- Day 012: `PlayerAnimation` nhận trạng thái vật lý, không sửa controller movement hay collider.
- Day 013: World cấu hình camera giới hạn, Art Playground dùng cùng map để so sánh ánh sáng.
- Day 014: xem [Review Week 02](reviews/WEEK_02_REVIEW.md) để biết kết quả kiểm thử và các mục chờ nghiệm thu.

Demo vẫn theo The First Flow. Không thêm farming, NPC hoặc combat ngoài phạm vi tuần. ISSUE-002: canon/GDD hiện đã có bản v4.1/v1.2, tài liệu gốc Day 001 vẫn thiếu. ISSUE-001 không tái hiện Linux; ISSUE-004 đã gỡ blocker export bằng cách cài template .NET 4.7.2, Windows export exit 0. F5 và chạy standalone Windows vẫn chờ nghiệm thu.


## Day 015–021 · Living World candidate

- Day 015: Greenhaven có map riêng 40×22, sprite môi trường và atlas tự tạo.
- Day 016–017: E tương tác, pickup gỗ/đá theo khoảng cách, ID bền qua đổi scene.
- Day 018–019: ItemDefinition Resources, slot model, stack, chuyển đồ; UI túi/rương và hotbar với icon original.
- Day 020: tích hợp trạng thái phiên, phản hồi nhặt/transfer, khóa movement khi panel mở.
- Day 021: xem [Review Week 03](reviews/WEEK_03_REVIEW.md). Chưa nghiệm thu F5/standalone Windows; tiếp theo Week 04 Homestead & Moonroot.


## Day 022–028 · Homestead & Farming
Cottage, six plots, Moonroot seed/crop, wet soil, three crop stages, sleep/calendar, atomic harvest, persistent session. Review: [Week 04](reviews/WEEK_04_REVIEW.md). Next Week 05: Elara NPC and dialogue.

## Day 029–035 · Greenhaven & NPC
Elara's original atlas and garden, dialogue, initial The First Flow quest, seed shop, selling resources, state retention. See [Week 05](reviews/WEEK_05_REVIEW.md). Next Week 06: Greenwood exploration and Slime.

## Day 036–042 · Greenwood & Combat
Connected forest map, one optional Slime encounter, HP, swing/contact cooldown, safe retreat, resource gathering, source discovery and Elara response. [Week 06 review](reviews/WEEK_06_REVIEW.md). Next: Week 07 Aethercraft.

## Day 043–049 · Aethercraft
Rune puzzle, six original sprites, restored water at both ends, Elara reward and next-day garden response. [Week 07 review](reviews/WEEK_07_REVIEW.md). Next: Week 08 persistence and playtest.

## Day 050–056 · Vertical Slice & Save/Load
Title menu, original title art, schema 1 save, validated reload, overwrite and leave confirmation, three checkpoint tests. [Week 08 review](reviews/WEEK_08_REVIEW.md). Full playtest still pending.

## Week 09 — Onboarding

- New adventure: name, 3 outfits, Travelling Season/Hearthright, then village. Continue skips creation.
- Guide tracks chest, plant, water, rest, Elara without locking progression. Profile and guide persist across regions and disk.
- Schema 1 remains readable with Wanderer/classic/hidden guide defaults.
- Original prologue illustration, palette variants, original chime and ambient motes.
- Candidate technical acceptance; Windows manual and external playtest remain open. See [review](reviews/WEEK_09_REVIEW.md).

## Week 10 — UX and Accessibility

- Settings from title/world: master volume, reduced ambient animation, bigger Elara dialogue, high contrast map markers. Apply saves independently from gameplay, Cancel discards draft.
- Journal in Greenhaven/Greenwood shows actual terrain, landmarks, player and stage-aware objective. Both world dialogs pause all gameplay and respect existing modal locks.
- Original journal art. Game save schema unchanged (2), schema 1 compatible.
- See [Week 10 review](reviews/WEEK_10_REVIEW.md).

## Week 11 — Audio and world feel

- 11 original action clips, two regional loops, positional restored-water sound, visual burst effects and wind-chime sprite.
- Master/SFX/Ambience buses, preferences schema 2 compatible with schema 1.
- Real interaction and quest events only; no change to save schema, rewards or mechanics.
- See [Week 11 review](reviews/WEEK_11_REVIEW.md).

## Week 12 — Bilingual playtest and QA

- Language selector in title Settings, English default, Tiếng Việt translations throughout the playable slice. Preference schema 3; no game-save migration required.
- Valid previous checkpoint backup with explicit title recovery, cached region terrain and strengthened modal/transition guards.
- Original restored garden journal art. All 479 headless checks passed; manual Windows playtest / visual checks remain open.
- See [Week 12 plan](WEEK_12_PLAN.md) and [review](reviews/WEEK_12_REVIEW.md).

## Week 13 — Adventure profiles
- Three independent checkpoints and backups. Old save remains in slot 1, no game-save or preference schema change.
- Select and inspect profiles at the bilingual title menu; preview doesn't restore/mutate live state or disk. Returning from game retains selected slot, cold launch defaults to 1.
- Original menu illustration, in-game indicator and safe overwrite/recovery per slot.
- [Plan](WEEK_13_PLAN.md) · [Review](reviews/WEEK_13_REVIEW.md).

## Week 14 — Day/Night
- Active 06:00–24:00 clock, 16 real minutes per simulated day; rest skips to next morning. One growth update at rollover and no offline simulation.
- Bilingual clock HUD across both regions, daylight tint, original garden/cottage lanterns at night; Elara garden schedule with proximity protection and live Journal.
- Schema 3 stores exact fractional game minute; v1/v2 load at 06:00, existing slot paths and backups unchanged.
- [Plan](WEEK_14_PLAN.md) · [Review](reviews/WEEK_14_REVIEW.md).

## Week 15 — Weather
- Three calendar-defined weather states, different seasonal rain frequencies, tomorrow forecast. The first five days remain dry.
- Rain hydrates growing plants, including new seeds, and never advances them twice. Same weather in Greenhaven and Greenwood.
- Cloud/rain tint, scene-owned decorative puddles, bounded rain streaks, original Ambience-bus loop, reduced-motion compatibility.
- No extra save fields; older rainy-day snapshots hydrate only growing plants on restore. Bilingual UI and guide.
- [Plan](WEEK_15_PLAN.md) · [Review](reviews/WEEK_15_REVIEW.md).

## Week 16 — Crafting
- Garrick, his workbench, three recipes, six original sprites and bilingual workshop.
- Atomic crafting and output capacity preview. No extra save fields or mandatory quest gates.
- Watering wand improves manual watering for nearby plots while kept in bag; storage disables the benefit.
- [Plan](WEEK_16_PLAN.md) · [Review](reviews/WEEK_16_REVIEW.md).

## Week 17 — Gathering & economy
- Four renewable sites, 2/3 day recovery; preserved old pickups and living scenery.
- Optional axe/pickaxe triple corresponding material yield; crafting second page, full-bag protection.
- Original six assets, bilingual prompts/map/recipes and processed-material trade.
- Optional save stamp field preserves old saves; no offline recovery.
- [Plan](WEEK_17_PLAN.md) · [Review](reviews/WEEK_17_REVIEW.md).

## Week 18 — Homestead Upgrade
- Optional Homestead → Cottage purchase with live material/currency preview and confirmation.
- Six additional active farm plots with original state preserved, valid rain/wand/growth/sleep behavior.
- Original house upgrade and land-board artwork; bilingual management panel and journal marker.
- Backward-compatible tier field and extended validated crop snapshot, per-slot isolation.
- [Plan](WEEK_18_PLAN.md) · [Review](reviews/WEEK_18_REVIEW.md).

## Week 19 — Crop variety
- Sunberry and Frostbloom, distinct seasonal windows, three/four-day growth and ten original art assets.
- Select seeds from hotbar or bag; Elara's second trading page; bilingual prompts.
- Optional plot species/progress and item IDs are validated on save/load; legacy Moonroot retains behavior.
- [Plan](WEEK_19_PLAN.md) · [Review](reviews/WEEK_19_REVIEW.md).

## Week 20 — Cooking & Food
- Three produce-based recipes with 2/3/4 HP capped recovery; no changes to combat cooldown or retreat.
- Original outdoor hearth and three food icons; bilingual modal and journal marker 10.
- Food selection with hotbar/bag; F during active gameplay. Save bag/chest using existing schema.
- [Plan](WEEK_20_PLAN.md) · [Review](reviews/WEEK_20_REVIEW.md).

## Week 21 — NPC Friendship
- Optional, platonic relationship progression for Elara and Garrick; four ranks, daily conversation and personalized gift preferences.
- Bilingual relationship panel and rank dialogue, two original UI icons; G opens, E unchanged.
- Optional compatible relationship fields, profile isolation, future-date and cap validation.
- [Plan](WEEK_21_PLAN.md) · [Review](reviews/WEEK_21_REVIEW.md).

## Week 22 — Community Requests
- Three optional, one-time requests for Elara and Garrick, linking Moonroot, wood and crafted fittings with community rewards.
- Notice board, original sprites, bilingual live progress panel and map marker 11.
- Atomic bag/coin/friendship rewards, no deadlines or duplicate claims, independent from The First Flow.
- Optional backward-compatible save fields and restart/profile checks.
- [Plan](WEEK_22_PLAN.md) · [Review](reviews/WEEK_22_REVIEW.md).

## Week 23 — Ancient Mine
- Third explorable region, connected underground chambers, wall collision and entry/exit to Greenhaven.
- Copper and Aether gathering, hand/pickaxe yield, three renewable veins.
- Six original generated sprites and original mine tileset, cyan lights and region journal.
- Garrick's Aether lantern recipe with visible workshop upgrade; saved item ownership and mine region.
- [Plan](WEEK_23_PLAN.md) · [Review](reviews/WEEK_23_REVIEW.md).

## Week 24 — Lyra & Memory Journal
- Third NPC, two discoverable records and interpretation at research table.
- Four original generated sprites, J journal across all three regions; bilingual discovery/interpretation.
- Optional compatible memory flags, duplicate rejection, no quest gates, visible village research response.
- [Plan](WEEK_24_PLAN.md) · [Review](reviews/WEEK_24_REVIEW.md).

## Day 182 · Week 25–26
v0.26.0-dev candidate: Echo Compass, optional cartography loop and copper forge. See plans Week 25–26 and combined reviews. Preserve First Flow; standalone Windows playtest pending.

## Day 196 · Week 27–28
v0.28.0-dev candidate: optional Elyndor sentinel encounter, village relic display, Goldenwheat crop and flour/bread production. See Week 27 and Week 28 plans and reviews; Windows manual acceptance pending.

## Day 210 · Week 29–30
v0.30.0-dev candidate: Living Sanctuary and Gentle Care, optional observation/build/invite, trust, food, gift/processing loop. See Week 29 and 30 plans and reviews; preserve First Flow. Manual Windows acceptance pending.

## Day 224 · Weeks 31–32
Jadeleaf crop, tea pavilion, brewing and shared tea friendship charm; candidate v0.32.0-dev. See plans and reviews. Manual Windows acceptance pending.

## Day 238 · Weeks 33–34
v0.34.0-dev: chart-gated expeditions, Sproutling helper, automatic next-dawn work after manual scheduling, six original sprites, two new region landmarks. Manual Windows acceptance pending.

## Day 252 · Weeks 35–36
v0.36.0-dev: pump, dock, Willow Isle, six new persistent plots, shared chest and island helper task. Optional expansion beyond First Flow; manual Windows acceptance pending.

## Day 266 · Weeks 37–38
v0.38.0-dev: three Sunpear trees, persistent repeat harvest, apiary, nectar accumulation with blossoms and weather, localized goods sale and orchard map markers. Manual Windows acceptance pending.

## Day 294 · Weeks 39–42
v0.42.0-dev: two livestock shelters and residents with daily care, persistent pending products and trust; two dairy/egg recipes, fishing dock, repeatable stocked fishpond, herb fish recipe, seven-page Elara trade, eleven island map markers and 14 original sprites. Optional island gameplay only. Manual Windows acceptance pending.

## Day 364 · Weeks 43–52
v0.52.0-dev: three animal types, greenhouse 3 plots, sixth crop, artisan food, weekly deliveries and reputation, Mooncap and crystal sites, lighthouse and greenhouse emitter. 21 original sprites, 11 hearth recipes, nine shop pages, 17 island markers. 1442 PASS, no compiler errors/warnings. Manual Windows acceptance pending. [Audit](reviews/WEEK_40_52_AUDIT.md).

## Week 60 — Quality and Tide Cove
v0.60.0-dev — weeks 53–60 implement storage, dedicated greenhouse, optional timing fishing, alternating deliveries and east cove. 44 new test IDs TC-1438–1481; dedicated Windows playtest still pending.

## Week 70 · Visual and Input Polish
v0.70.0-dev, days 421–490. Native-resolution canvas, integer display scaling, shared button theme, mouse shortcuts, touch-emulated HUD, landmark selection, impact effects and Tide elixir. 1,500 automated PASS; Windows visual acceptance pending.

## Week 71 · Aether UI Polish
v0.71.0-dev, days 491–497. Original nine-slice pixel UI atlas, five action roles, five button states, eleven pixel icons, four hotbar states and quiet click audio. 1,522 automated PASS; visual Windows acceptance and managed-resource diagnostic review pending.

## Week 72 · Adventure HUD
v0.72.0-dev, days 498–504. Five-segment HP and true attack cooldown, reusable pixel frames, clearer dialogue/shop layout and journal progress. 1,546 automated PASS, including 24 new cases; Debug and ExportRelease compile cleanly. Windows visual acceptance remains pending.

## Weeks 73–80 · Adventure polish
v0.80.0-dev, days 505–560. Inventory inspector and successful-pickup badge; bounded motion, combat and camera effects; mouse shortcuts; landmark tracking; recipe readiness; 1,592 automated PASS including 46 new cases. Debug and ExportRelease compile cleanly; manual Windows visual and performance acceptance pending.

## Weeks 81–85 · Aether adventure
v0.85.0-dev, days 561–595. Static terrain details, character shadow and short action pose, Aether rune alignment and restoration burst, equipment sheet with safe hotbar transfer, Slime pursuit and readable Sentinel pulse. 1,623 PASS (31 new); 53 scene tests plus 2 cold-save probes. Week 03 initially crashed in engine shutdown after all assertions, then passed with explicit scene teardown. Debug and ExportRelease compile cleanly, Windows x64 archive integrity verified. Windows visual, device input and FPS acceptance remain pending.

## Weeks 86–90 · Aether mastery
v0.90.0-dev, days 596–630. Drifting cloud shadows, weather splashes, capped redraw, NPC idle animation, persistent three-category XP, conditional directional Aether pulse and central button tint scheduler. 1,671 assertions PASS (48 new); 54 scene tests plus 2 cold-save probes. Week 01 initially failed on Godot/.NET finalization after its 20 checks; explicit scene teardown and managed cleanup while engine is alive enabled a clean isolated rerun. Windows visual, FPS and physical touch-device acceptance pending.

## Weeks 91–95 · Aether guardian
v0.95.0-dev, days 631–665. Five outfits with live wardrobe switching, short tool action effects, persistent two-rank mastery branches, optional dodge and one-hit Aether ward, shoreline details and building foundations. 1,719 assertions PASS (48 new), 55 scene tests and 2 cold-save probes. Week 11 initially failed during engine resource finalization after all 32 assertions; clean isolated rerun after explicit world teardown and managed cleanup. Debug and Windows export succeeded; ZIP integrity verified. Windows visual, physical touch and frame pacing acceptance pending. [Review](reviews/WEEK_91_95_REVIEW.md).

## Weeks 96–100 · First Flow release candidate
v1.00.0-dev, days 666–700. Eight-direction character art for all five outfits, native inventory drag/drop, seasonal accents, optional on-screen movement pad and basic controller bindings. 1,768 assertions PASS (49 new), 56 scene tests plus 2 cold-save probes; all 58 final runs exit zero, no error diagnostics. Week 19 initially crashed after its 39 successful assertions during Godot/.NET finalization; test harness now explicitly disposes active scene and collects managed wrappers. Touch layout reviewed and tested for no save/menu overlap. Debug build zero warnings/errors, Windows release export and ZIP integrity verified. Handheld/Windows visual and frame-pacing acceptance remains pending; not a public demo or the full game. [Review](reviews/WEEK_96_100_REVIEW.md).

## Weeks 101–120 · Homestead, Mistwood and field guide

v1.20.0-dev, days 701–840. Added original cottage interior and Mistwood, five furniture recipes/four slots, optional echo survey and daily Mistleaf/tea, village presentation, entrance return positions, twelve milestone rewards and localized two-page guide. Save schema 3 stays compatible through optional validated progress. Debug build zero warnings/errors; 54 new checks; 1,822 PASS across 57 scene tests and 2 cold-save probes, all 59 exit zero. Windows x64 export and ZIP integrity verified. Actual Windows/device hands-on acceptance still pending. [Review](reviews/WEEK_101_120_REVIEW.md).

## Weeks 121–130 · Spirit Lantern Fair and Frostlands

v1.30.0-dev, days 841–910. Four seasonal offerings and permanent lantern art, optional northern region, three archive fragments and rune puzzle, visible restored archive exhibit in Greenhaven. Original pixel tiles/sprites, local wind and reduced-motion snowfall; map, bilingual HUD and schema-3 optional save progress. Debug build 0 warnings/errors; 61 new assertions, 1,883 PASS across 58 scene tests and two cold probes; all 60 exit zero. Windows export and ZIP integrity verified. Hands-on acceptance remains pending. [Review](reviews/WEEK_121_130_REVIEW.md).
