# Technical Design Document

## Kiến trúc

PixelFantasy được tổ chức theo module. Các scene ghép Node có trách nhiệm riêng thành gameplay. Day 004 có GameManager, SceneManager và scene bootstrap với root `Node2D` và script `PixelFantasy.Core.Main`.

| Module | Trách nhiệm |
| --- | --- |
| Core | Điều phối vòng đời và trạng thái game. GameManager quản lý phiên chơi. SceneManager điều phối đổi scene. Save/Load dự kiến lưu trạng thái phiên. |
| Gameplay | Player ghép các thành phần xử lý thao tác và tương tác. Inventory quản lý vật phẩm trong phiên. Farming, Crafting và Survival áp dụng luật tương ứng. NPC, Quest và Combat xử lý hành vi, mục tiêu và giao tranh. World simulation quản lý trạng thái và cập nhật mô phỏng thế giới. |
| Presentation | UI và HUD trình bày trạng thái, gửi yêu cầu thao tác qua API gameplay. Animation, audio và visual effects phản hồi các thay đổi đã xảy ra. |
| Data | Godot Resources chứa định nghĩa item, crop, recipe và cấu hình. Trạng thái thay đổi trong phiên thuộc về module gameplay sở hữu nó. |

```mermaid
flowchart LR
    Core -->|điều phối vòng đời scene| Gameplay
    Core -->|đọc cấu hình| Data
    Presentation -->|thao tác và đọc trạng thái| Gameplay
    Presentation -->|đọc dữ liệu hiển thị| Data
    Gameplay -->|đọc định nghĩa| Data
```

## Quy tắc phụ thuộc

- Mũi tên biểu thị chiều phụ thuộc. Data độc lập với scene và module tiêu thụ. Gameplay phát Godot Signals hoặc C# events để UI và hiệu ứng theo dõi thay đổi.
- Ghép thành phần và gán tham chiếu trong scene. Khi cần thao tác trên trạng thái của module khác, dùng API công khai của module sở hữu.
- Ưu tiên composition và chỉ thêm lớp hoặc interface khi có trường hợp sử dụng cụ thể.

## Vòng đời và quyền sở hữu trạng thái

Godot tạo `GameManager` tại `/root/GameManager` bằng đăng ký Autoload đầu tiên. GameManager sở hữu `CurrentState` trong suốt phiên chạy. Main tìm manager theo đường dẫn Autoload và gọi `StartGame()` trong `_Ready()`. Nếu thiếu manager hoặc yêu cầu start bị từ chối, Main ghi lỗi.

```mermaid
sequenceDiagram
    participant Godot
    participant GM as GameManager
    participant Info as GameInfo
    participant Main
    Godot->>GM: Tạo Autoload
    GM->>Info: Đọc tên và phiên bản
    Note over GM: Initializing
    Godot->>Main: Nạp Main Scene, gọi _Ready()
    Main->>GM: StartGame()
    Note over GM: Playing, SceneTree.Paused = false
    GM-->>Main: true
    Note over Main: Bootstrap ready
```

```mermaid
stateDiagram-v2
    [*] --> Initializing
    Initializing --> Playing: StartGame
    Playing --> Paused: PauseGame
    Paused --> Playing: ResumeGame
```

Mỗi API trả `true` khi thực hiện được chuyển đổi và `false` khi trạng thái hiện tại không khớp hoặc manager ở ngoài SceneTree. Lời gọi bị từ chối giữ nguyên trạng thái và số lần thông báo. API chỉ cung cấp ba lệnh trong sơ đồ, với đích chuyển đổi cố định.

GameManager đặt `ProcessModeEnum.Always`. Mỗi lần chuyển trạng thái thành công sẽ cập nhật `CurrentState` và `SceneTree.Paused` trước khi gọi C# event `StateChanged(previous, current)`. Subscriber theo scene tháo đăng ký khi rời cây.

## Autoload và quản lý phiên bản

Dùng Autoload cho dịch vụ cần sống qua nhiều scene và cần khởi tạo trước scene chính. Gameplay và UI mặc định sống theo scene. Godot quản lý vòng đời GameManager qua Autoload. `GameInfo` là lớp tĩnh, cung cấp tên và phiên bản trong code. Khi đổi phiên bản, cập nhật `GameInfo.Version`, README, changelog, tiến độ và test phiên bản. Preset Windows dùng metadata số tương ứng. `project.godot` hiện chưa đặt trường version.

Save/Load sẽ được chi tiết hóa khi xác định được các dữ liệu cần lưu.

## Scene Management · Day 004

Godot khởi tạo `GameManager` trước `SceneManager`. Main kiểm tra hai Autoload, gọi `StartGame()` rồi gửi yêu cầu nạp World. Main được giải phóng khi Godot thay scene. GameManager tiếp tục sở hữu trạng thái phiên và pause. SceneManager sở hữu trạng thái chuyển scene và đọc `SceneTree.CurrentScene` để cung cấp `CurrentScenePath`.

```mermaid
flowchart LR
    Main --> GameManager
    Main --> SceneManager
    SceneManager -->|đọc trạng thái phiên| GameManager
    SceneManager -->|yêu cầu thay scene| SceneTree
    DebugUI --> SceneManager
```

```mermaid
sequenceDiagram
    participant Godot
    participant GameManager
    participant SceneManager
    participant Main
    Godot->>GameManager: Tạo Autoload thứ nhất
    Godot->>SceneManager: Tạo Autoload thứ hai
    Godot->>Main: Nạp scene bootstrap
    Main->>GameManager: StartGame()
    Main->>SceneManager: ChangeScene(World)
    SceneManager-->>Main: Error.Ok nếu đã tiếp nhận
    SceneManager->>Godot: ChangeSceneToPacked() qua deferred call
    Godot->>Godot: Giải phóng scene cũ và đưa World vào cây
    Godot-->>SceneManager: SceneTree.SceneChanged
    SceneManager->>SceneManager: Xác nhận CurrentScene, bỏ cờ chuyển
    SceneManager-->>SceneManager: Phát SceneChanged
```

`ChangeScene(path)` nhận đường dẫn `res://`, từ chối đường dẫn rỗng, tài nguyên thiếu hoặc sai loại, scene hiện tại, phiên đang pause và yêu cầu trùng thời điểm. `Error.Ok` nghĩa là đã tiếp nhận yêu cầu. Khi deferred call bắt đầu, manager kiểm tra lại pause và phát `SceneChanging`. Manager phát `SceneChanged` sau khi Godot xác nhận scene mới. Lỗi validation hoặc lỗi engine phát `SceneChangeFailed`. Nếu engine đã tháo scene cũ rồi trả về kết quả bất thường, lỗi được báo theo trạng thái thực tế. Trong khoảng trống giữa hai scene, `CurrentScenePath` trả chuỗi rỗng.

Callback của ba event không thể yêu cầu đổi scene lồng nhau. Lời gọi như vậy trả `Error.Busy` ngay. SceneManager không có hàng đợi. World và TestWorld dùng cùng một nút debug cấu hình đích trong scene. UI này dùng để kiểm thử và có thể gỡ khi có luồng điều hướng gameplay. World dành `Entities` và `SpawnPoints/PlayerSpawn` cho Day 005.

## Input & Player Controller · Day 005

Input Map định nghĩa bốn action `move_up`, `move_down`, `move_left`, `move_right`. WASD dùng physical keycode và phím mũi tên dùng keycode. Tên action được dùng chung qua `InputActions`.

Player Scene có root `CharacterBody2D` ở Floating mode, sprite tạm 16×24 lọc Nearest và collision hình chữ nhật ở chân. `PlayerController` dùng `Input.GetVector()` trong `_PhysicsProcess`. Vector có độ dài tối đa 1, nên input chéo và thẳng cùng tốc độ. `Velocity = MoveDirection * MoveSpeed` được truyền vào `MoveAndSlide()`. Tốc độ mặc định là 80 pixel/giây, chỉnh được trong Inspector và chỉ nhận số hữu hạn không âm. Hướng nhìn mặc định là Down và được giữ khi đứng yên.

Player kế thừa cơ chế pause của cây, xóa hướng di chuyển và vận tốc khi pause, rồi đọc input hiện tại khi physics chạy lại. World sở hữu Player và cấu hình PackedScene, marker và node Entities trong Inspector. World đổi tọa độ marker từ global về local của Entities trước khi thêm Player vào cây. Khi rời World, Player được giải phóng cùng scene. Quay lại World sẽ tạo Player mới tại marker. Vị trí và dữ liệu Player chưa được lưu xuyên scene.

```mermaid
flowchart LR
    InputMap --> PlayerController
    InputActions --> PlayerController
    World --> PlayerScene[Player PackedScene]
    PlayerScene --> PlayerController
    World --> PlayerSpawn[PlayerSpawn Marker2D]
    PlayerController --> Physics[CharacterBody2D physics]
```

```mermaid
sequenceDiagram
    participant Tree as SceneTree
    participant World
    participant Packed as Player PackedScene
    participant Entities
    Tree->>World: _Ready()
    World->>Packed: Instantiate()
    World->>World: Đổi tọa độ marker sang local của Entities
    World->>Entities: AddChild(player)
    Tree-->>Tree: SceneChanged sau khi World sẵn sàng
```

## Prototype World · Day 006

World lưu 40×22 ô 16×16 trực tiếp trong scene. Ground có 880 ô gồm cỏ, biến thể cỏ, đất và đường đất. GroundDetails thêm cụm cỏ trang trí. Water phủ vùng hồ và dùng polygon collision vuông của TileSet. Ba TileMapLayer chia sẻ `resources/tilesets/prototype_tileset.tres` và có thể sửa trong Godot Editor.

Cây, đá và bụi cây là các PackedScene không có script. Cây và đá dùng StaticBody2D với hình chữ nhật 12×8 ở gốc. Bụi cây chỉ trang trí. MapBoundary dùng bốn hình chữ nhật bên ngoài vùng 640×352. World dùng layer 1, Player dùng layer 2 và mask 1. StaticBody2D và TileSet dùng mask 0.

World, Environment, Obstacles và Entities bật Y-sort để xếp Player và vật thể theo chân hoặc gốc. TileMapLayer có z-index âm. World áp dụng Nearest. Viewport 640×360 và integer scaling được giữ, 8 pixel bên dưới bản đồ hiển thị nền. Debug UI thu gọn vào góc phải. Spawn giữ ở (320, 180), trên đường đất và ngoài các vùng collision.

World tiếp tục sở hữu Player và các vật thể. Khi chuyển scene, Godot giải phóng toàn bộ World. Khi trở về, scene dựng lại các lớp tile và vật thể đã lưu, rồi World tạo Player tại marker. Đây là bản đồ thử nghiệm cho movement và physics, chưa có camera theo Player hoặc lưu trạng thái môi trường.

Atlas 96×16 và ba sprite môi trường được vẽ trực tiếp bằng Godot Image, dùng mảng màu phẳng và điểm ảnh nguyên. Các asset do dự án tự tạo, lưu PNG và metadata import. Thay placeholder bằng asset chính thức qua TileSet hoặc PackedScene tương ứng, kiểm tra lại kích thước ô, gốc sprite và collision.

## Kiểm thử và export · Day 007

Các scene test Debug giữ runner dưới SceneTree root trong lúc đổi scene. Runner chờ physics frame để đo movement, xác nhận scene đích đã ready, khôi phục input và pause, rồi kết thúc với exit code. Suite tích hợp kiểm tra bootstrap tới World, collision và vòng đời sau 10 lượt đi-về. Hai Autoload production chỉ gồm GameManager và SceneManager.

Windows preset giữ Main, Player, World, TestWorld, môi trường, TileSet và asset cần thiết. Test scene bị loại qua resource filter, còn test classes bị loại qua MSBuild trong ExportRelease và ExportDebug. Cách build, kiểm chứng resource và tình trạng thiếu template nằm trong [Build & Export Guide](BUILD_AND_EXPORT.md).


## Visual Foundation · Week 02

`PlayerController` vẫn sở hữu input, facing, velocity, collision và physics. Sau MoveAndSlide, controller gửi hướng nhìn giữ lại và độ dịch chuyển thực tới thành phần `PlayerAnimation` (AnimatedSprite2D). Khi đứng/chạm tường thì idle theo hướng nhìn; khi thực sự dịch chuyển thì walk. Trục lớn hơn thắng, hòa chéo ưu tiên dọc. Animation chỉ gọi Play khi tên đổi hoặc chưa chạy, để không reset frame mỗi physics tick. Pause kế thừa từ cây.

`wanderer_frames.tres` dùng atlas RGBA 128×256, cell 32×32, bốn hàng idle và bốn hàng walk; pivot chân (16,30), node hiển thị tại (0,-14). Nearest kế thừa Player. Bộ collider 10×6 giữ nguyên. Idle 4 fps có trọng số nghỉ, walk 8 fps. Sprite prototype độc lập với animation code.

Camera2D nằm dưới Player, mặc định tắt ở scene Player độc lập. World khởi tạo Player rồi đặt limit từ CameraBounds, bật camera, MakeCurrent và ForceUpdateScroll. Zoom 2× trên viewport 640×360, không smoothing để giữ hình sắc nét. Bounds World là (0,0)-(640,352), vùng nhìn 320×180. Khi đổi scene, camera mất cùng Player. Debug UI là CanvasLayer nên không cuộn theo camera. Art Playground kế thừa test map, CanvasModulate và hai điểm sáng chỉ dùng để so sánh mood, không thay đổi collision/logic. Chưa phải Greenhaven production.

Xem thêm [Art Direction](art/ART_DIRECTION.md), [Asset Registry](art/ASSET_REGISTRY.md), [Review Week 02](reviews/WEEK_02_REVIEW.md).


## Week 03 — Living World

- `SessionInventory` là Autoload sở hữu Backpack 16 slot, Storage Chest 16 slot, và tập pickup ID đã nhận. Không lưu xuống disk; khi đổi scene, state vẫn tồn tại trong phiên.
- `ItemDefinition` là Resource dữ liệu ID, tên, icon, kích thước stack (99 là giả thuyết cân bằng). `InventoryModel` lưu slot, kiểm tra sức chứa trước thay đổi, phát Changed sau khi cập nhật. Transfer thay đổi nguyên tử hai phía, thất bại không mất item.
- `GreenhavenWorld` kế thừa World để reuse lifecycle Player/camera. Chọn vật thể gần nhất trong bán kính 24 px; xử lý E khi Playing, I/Esc mở/đóng inventory. Vật phẩm đầy túi không mất. Pickup đã thu không xuất hiện lại khi đổi scene.
- `InventoryHud` subscribe Changed trong phiên scene và unsubscribe khi ExitTree; hotbar 8 slot đầu, panel backpack/rương. UI gọi API của model, không trực tiếp sửa slot. Khi mở panel, PlayerController khóa movement; đóng panel trả input.
- Prototype World giữ nguyên cấu trúc để test hồi quy; thêm lối vào Greenhaven. Mở rộng nội dung trong scene Greenhaven riêng. Save/load qua restart, tool harvesting, farming và combat ngoài Week 03.


## Week 04 — Homestead & Farming

- FarmingSession Autoload quản lý FarmingModel và ItemDefinition seed/crop, cấp hạt vào chest một lần. FarmingModel giữ sáu FarmPlotState (stage, watered), day, season and year; độc lập với scene.
- TryPlant consumes seed; TryWater sets a daily state; AdvanceDay promotes only watered Sprout/Young then resets watering; TryHarvest commits root and seed through InventoryModel.TryAddBatch; failed batch rolls back.
- FarmPlot renders dry/wet atlas region and stage sprite. GreenhavenWorld retains nearest interaction routing and subscribes/unsubscribes farm Changed. Cottage triggers a day advance (no real-time clock). HUD reads year/season/day.
- Model state lives in session only; disks, weather, land upgrades, skills and sales outside Week 04.

## Week 05 — NPC / quest / trade
NpcSession owns NpcModel across scene transitions. NpcModel owns coin count and first quest state; InventoryModel remains owner of bag quantities. Model trade checks capacity/balance/item existence before mutation, and notifies after success. Elara is a StaticBody2D with directional sprite and idle animation; GreenhavenWorld coordinates proximity and exclusive modal input, ElaraHud renders dialogue, offers, objective and feedback. No disk persistence or full economy.

## Week 06 — exploration and combat
CombatSession owns CombatModel HP, Slime HP and timers across scene changes. GreenwoodWorld owns spatial reach and direction checks, movement AI and input, while the model enforces cooldown and bounded HP. Inventory modal pauses combat. A zero-HP retreat returns to Greenhaven; entry restores HP without resetting Slime or bag. NpcModel owns idempotent ChannelDiscovered state. World source remains dormant until Week 07.

## Week 07 — Aethercraft and world response
NpcModel owns AetherPuzzle (three runes), FlowRestored/RewardClaimed stages and restoration day. Only correct alignment advances state. Reward is guarded by capacity and quest stage; the same reward cannot be repeated. AetherHud is modal; GreenwoodWorld suppresses movement, combat and inventory while open. Scene visuals are derived from quest and farm day; WaterGlints draws animated pixel highlights. ElaraHud subscribes to quest, inventory and calendar changes. Next-day bed is decorative. No disk persistence until Week 08.

## Week 08 — persistence and title menu
SaveSession is the only disk persistence owner. Schema 1 uses explicit region IDs, inventory slot ID/quantity, pickup IDs, farm plots/day, starter supplies flag, coins, quest/runes/restoration day and HP. Resolve all item IDs/validate entire candidate before applying internal state restoration. Write a temporary file, flush to disk, replace on the same filesystem. Read errors do not mutate the session or delete a file. Continue only applies from title menu; reload at a safe region spawn. NewGame resets session models without deleting the save; save overwrite requires a second click. Combat cooldowns/positions are transient. Main remains legacy bootstrap fixture; title menu is the application startup.

## Week 09 — profile, onboarding and compatible save
ProfileSession owns label-only PlayerName, stable outfit ID and five independent GuideFlags with hide/show. CharacterCreation retains tentative data until Begin adventure; cancel/back are nonmutating and Continue skips it. World assigns a SpriteFrames resource from an allowlisted outfit ID (no resource paths from user input). GreenhavenWorld observes successful interactions; GuideHud listens to profile changes and hides with modal input. AmbientMotes are presentation only. Save schema 2 includes profile primitives; schema 1 keeps previous values and defaults to classic Wanderer with guide hidden. The disk path is unchanged to discover existing saves. 

## Week 10 — independent preferences and journal
PreferenceSession owns immutable PlayerPreferences and atomic JSON preferences_v1 storage. Load validates schema and value range, defaults safely on invalid data. TryCommit only applies after disk success. SettingsPanel edits draft values, no mutation on Cancel. Master bus controls all current audio; reduced motion hides motes and freezes glint animation only, preserving gameplay/water state. ElaraHud subscribes/unsubscribes for dialogue font changes. AdventureHud runs Always, acquires GameManager pause only if playing and no existing modal/transition, releases only its own pause. RegionMap is presentation using live TileMapLayer cells and actual entity transforms; QuestJournal resolves local target based on region, quest stage and garden day. Neither affects SaveSession schema or quest progression.

## Week 11 — audio presentation and independent mixer
WorldAudio is scene-owned: three rotating SFX voices, one region ambience stream, one positional restored-water stream. Real successful interaction handlers emit cues, walking uses actual physical velocity with an interval. Quest Changed toggles flow audio only on restoration edge; scene entry initializes from current state without replaying completion. Sparkles are short-lived visual-only nodes, suppressed by reduced motion. All audio uses master bus plus SFX/Ambience routing, paused with game tree; playback suppressed on headless driver while test instrumentation validates event routing and streams. Preferences schema 2 adds optional independent volumes with safe defaults when loading schema 1; save-game schema unchanged. Original synthesis source in docs/art.

## Week 12 · Localization and recovery
LocaleText resolves presentation strings with English fallback and formats translated templates independently of saved IDs. PreferenceSession schema 3 persists an allowlisted en/vi value and migrates v1/v2 defaults. TitleMenu refreshes immediately on preference change; CharacterCreation and the worlds build localized controls at entry. In-game Settings preserve language (return to title to change it). User-entered names, item/quest IDs and resource paths are not translated. SaveSession rotates only a verified primary to a validated atomic backup; corrupted primary is never copied over backup. Recovery restores an existing backup without silently replacing the primary. RegionMap caches a one-pixel-per-tile terrain texture once per scene, with live entity markers. 

## Week 13 — Adventure profiles
SaveSession owns ActiveSlot (1–3). PathForSlot maps slot 1 to the existing first_flow_v1.json and slots 2/3 to _slot2/_slot3 variants. Each primary has its own .bak/.tmp; implicit save/read paths resolve the active slot. PreviewSlot validates disk snapshots without restoring them; AdventureSlotPreview produces locale-aware labels and a milestone with stable saved IDs. TitleMenu is the production selection boundary and refuses changes during a transition or Settings. New adventure retains the selected checkpoint until manual save with explicit overwrite confirmation where required. Settings remain globally shared, with no save schema change. Cold launch starts in slot 1; scene reentry retains selection. 

## Week 14 — Day/Night
FarmingModel owns fractional game minute, calendar, growth and rollover in a single transaction. Active duration 960 seconds across 1080 in-game minutes; 24:00 wraps to 06:00 next day. Negative/nonfinite deltas ignored, a single delta capped to one day, calendar limit safe. DayNightCycle is scene-owned and ticks only during playable unlocked world, not title, transition, inventory, dialogue, puzzle or pause. CanvasModulate affects world canvas, not CanvasLayer HUD; PointLight2D energy fades in from 17:00. ElaraSchedule selects nearby garden anchors; relocates only when the player is away from both anchors and unlocked, not a full pathfinding NPC. Journal reads actual anchor. Save schema 3 validates finite timestamp in [360,1440), v1/v2 restore morning without losing other fields. Slot preview and backup preserve clock; no real-time/offline progression. 

## Week 15 — Weather
WeatherCalendar.ForDay maps absolute day to a fixed 14-day seasonal pattern rotated by year. Forecast is the same function with a bounded day increment; no RNG, region-dependent roll or extra serialized state. FarmingModel applies past-day growth before hydration for the new day; rain sets Watered only on Sprout/Young, and planting during rain starts watered. Restore normalizes growing plots on rainy dates for compatibility. WeatherPresentation is per scene, decorative puddles and fixed-count CanvasLayer strokes below HUD; reduced motion hides moving rain but leaves tint/puddles/audio. One loop on Ambience bus (headless audio deliberately not played). DayNightCycle multiplies weather tint with time-of-day tint, no second CanvasModulate. Forecast in Journal, clock HUD weather name, and rain-aware guide localized. 

## Week 16 — Crafting
CraftingModel owns the fixed recipe catalogue and reads bag/chest for duplicate tool prevention. InventoryModel.Exchange simulates costs and output on a private slot copy; a success commits once with one Changed event, failures and previews never mutate slots or publish. Freed ingredient slots count toward output capacity. New IDs are allowlisted in SaveSession without adding fields or changing schema 3; old snapshots remain valid. CraftingHud is scene-owned, guards actions when closed/paused, subscribes to inventory/preference events and detaches on exit. GreenhavenWorld locks player while modal is open, suppresses other interactions and keeps clock paused via existing lock. FarmingModel.TryWaterWithWand waters valid orthogonal neighbours once without consuming the wand or advancing growth; ordinary watering is unchanged.

## Week 17 — Gathering
SessionInventory owns GatheringModel, a fixed catalogue of four unique site IDs. Gather stamps are absolute in-game days and recovery is a bounded subtraction using 64-bit arithmetic near calendar limit. The model checks capacity, sets the stamp before publishing inventory events, rolls back failed mutation, and grants 1 or 3 raw items based on matching tool presence in bag. No new timers/autoloads, no offline time, no changes to legacy one-time pickup tracking. Site presentation is scene-owned, refreshes on FarmingModel.Changed and successful interaction, with unsubscribe on exit. SaveData.Gathered is an optional compatible addition to schema 3 defaulting to empty for old files; validation rejects null, unknown/duplicate IDs, invalid dates, future dates; capture sorts by ID. New tools are allowlisted and use CraftingModel's same transaction and ownership guards. CraftingHud uses two pages with hidden recipe actions guarded; Elara exposes two processed-material sales using fixed prices and existing atomic sale flow. Map markers come from the actual nodes.

## Week 18 — Land upgrade
FarmingModel owns LandTier (Homestead=1, Cottage=2), starter constant 6, max 12, active count derived from tier. Locked indices reject plant/water/harvest; backup array cleared on restore, capture only active range. Farm restore takes explicit tier and trusts validated SaveSession. Clock/growth/rain/wand loops use active count. NpcModel owns fixed price and purchase: check tier, coin and both materials; InventoryModel consumes both in a preflighted no-event operation; deduct coins, commit tier, then publish model/bag/NPC change notifications, so callbacks see complete state. Scene hides locked plot nodes and excludes them from nearest interaction; house swaps texture, unchanged collision. LandHud opens via board, locks input, requires second confirmation and resets on close, guards hidden/unaffordable actions, subscribes/unsubscribes. SaveData optional Tier defaults to 1; schema 3 validates tier/count pairing and old schema 1/2 must remain tier 1. Existing slot paths unchanged.

## Week 19 — Crop variety
CropCatalog is the single source for species IDs, prices, maturity duration and season eligibility. FarmPlotState adds defaulted Kind and Growth; Moonroot's legacy stage progression remains unchanged (Growth=0), other varieties count eligible watered days. Out-of-season crops stay in the plot without growth/death; the outgoing day's season determines overnight growth. Plant/harvest validate matching IDs and commit plot before publishing inventory changes; failures restore prior state. FarmPlot swaps cached species textures. InventoryHud exposes selected item for planting; non-seeds retain Moonroot fallback. Elara shop has an independently guarded second page, with bilingual prices and seasonal guidance. Save schema 3 allows absent Kind/Growth for legacy snapshots and rejects unknown species, invalid stage/progress, or invalid empty plots.

## Week 20 — Cooking
CookingModel defines three fixed output recipes. It delegates preview and commit to InventoryModel.Exchange, so ingredients and output slots commit together; preview has no side effects. Eat validates stable food ID, bag count, nonzero health and missing HP, applies capped recovery before inventory removal/publishing, does not modify hit/attack cooldowns. All mutations on the game thread. CookingHud owns scene-local modal, observes bag and language changes, guards closed/paused actions and unsubscribes on exit. Greenhaven's static hearth has its own interaction and collider, plus region marker from the real scene node; modal locks player and pauses active day clock. F action is available only while playing and unlocked in both regions, Greenwood additionally supports numeric hotbar selection. Three food IDs added to existing schema 3 item allowlist, no new save fields.

## Week 21 — Friendship
NpcSession owns FriendshipModel separate from quest/currency NpcModel. Fixed two-NPC records and allowlisted preferences; daily talk/gift stamps independent, no offline progress or decay, points capped 100. Gift sets relationship state before inventory removal event and rolls back on failed removal, so observers see coherent state. The scene-local FriendshipHud displays both ranks and only enables actions for the nearby target; closes with G/Esc, respects pause/input lock, observes bag/model/farm/preferences and unsubscribes on exit. Existing E action unchanged. SaveData stores two optional default-valued FriendshipState records in schema 3; validation rejects future/negative stamps, inconsistent zero states and points outside limits, with legacy snapshots defaulting to no progress.

## Week 22 — Community Requests
NpcSession owns CommunityRequests, fixed index catalogue and value-type RequestProgress. Available → Accepted → Completed transitions are monotonic, with no timestamp expiry or repeat rewards. Complete preflights day, status, bag, currency overflow; consumes inventory without notification, commits status, coins and capped relationship award, then publishes all four events. Daily friendship chat/gift stamps are independent; optional LastRequestDay records request awards. Schema 3 optionally stores RequestProgress and request stamps, rejects undefined enum values and inconsistent completed-NPC/stamp pairs, future dates and nondefault data on older schemas. Existing saves omit these fields safely. RequestHud is local to Greenhaven, with live bag counts, disabled actions, locale and large-dialogue rendering, modal input/clock lock and escaped close. Board static collider and journal landmark 11 come from the actual scene.

## Week 23 — Ancient Mine
AncientMineWorld builds two connected chambers using deterministic 40×22 TileMapLayers and actual wall physics polygons; existing World handles spawn/camera. Gate and exit use existing SceneManager, inventory/save/settings/clock follow established scene-owned guards. Underground uses fixed tint and local SFX without surface rainfall/ambience or water-flow subscriptions. RegionMap reads the real mine tile layers and markers. GatheringModel adds three stable IDs and two types with absolute-day 3/4-day recovery, optional pickaxe yield ×3, and existing transactional capacity guards. SaveSession recognizes ancientmine and three newly allowlisted items in the existing schema; previews use localized region labels. CraftingModel recipe 5 consumes copper/crystal through atomic Exchange and is unique across bag/chest. Greenhaven displays lantern and glow from ownership with inventory subscriptions; no duplicated serialized state. The First Flow quest stays unchanged.

## Week 24 — Memory Journal
NpcSession.Memory owns two stable bit flags; discovered and interpreted are independent masks, with interpreted a subset of discovered. Discover/Interpret reject unknown/composite flags and duplicates; no money or inventory changes. Optional schema-3 Memories field defaults to zero and rejects unknown bits, inconsistent subset and nondefault legacy schema data. MemoryTablet is a scene-local interaction prop without serialized state. AdventureHud owns shared pause/lock for J journal and E at Lyra; OpenLyra verifies village proximity. MemoryPanel hides interpretation until reviewed, disables review in remote journal, subscribes to model/preferences and unsubscribes on exit. Research table book visibility derives from any interpreted clue; no duplicate save state. Map markers refer to real nodes.

## Week 25–26: Cartography and metalworking
NpcSession owns CartographyModel. Save schema 3 adds optional CartographyProgress; validate interpreted records, known bitmask and chart completion; restore after MemoryJournal. SurveyBeacon sends survey requests to model; CartographyPanel uses scene-local target and player position for eight-way bearing and tile distance; only near Lyra can advance calibration/chart. CraftingModel indices 6 (repeatable ingot) and 7 (unique pickaxe) use existing atomic InventoryModel.Exchange and bag/chest uniqueness. GatheringModel prioritizes copper pickaxe for non-wood yields. No save schema bump.

## Week 27–28: Construct and grain production
CombatSession owns ConstructModel with hit count and one-time claimed core; transient awakening, pulse charge and recovery reset on leave/restore. Shared player health and action cooldown via CombatModel.TryDamage/TryAttackAction; no Slime state mutation. Save schema 3 optional ConstructProgress, checked for valid hit count and matching core count across bag/chest. CropKind.Goldenwheat appends enum value, using prior crop validation and growth rules. MillModel uses InventoryModel.Exchange with two grain input and flour output; CookingModel adds bread at index 3. Elara has three pages, guarded per active page; no change to First Flow quest logic.

## Week 29–30: Sanctuary
NpcSession owns SanctuaryModel; optional SanctuaryProgress schema 3 tracks built flag and two CreatureCare values. Observe in Greenwood via WildCreature; invite only after observed and built. Construction uses InventoryModel.TryConsumePair and commits before events. Per-day pet/feed stamps, trust cap 10, one pending gift stamp, no simulation needed while other regions loaded. Pending gift ripens after the source day; claim preflights bag and clears pending before publishing. Weave uses atomic Exchange; Elara sale uses existing trade. Save validation rejects future dates, invalid trust, care before adoption or without a habitat. Greenhaven renders residents and night pose from model and clock. HUD uses existing input-lock modal pattern.

## Week 31–32
TeaGardenModel owns optional build/charm state, atomic material costs, brew exchange and claim. FriendshipState adds optional LastTeaDay; daily shares credit capped points independently. Save validation links charm and friendship day stamps and exact inventory count. CropKind.Jadeleaf appended; existing growth/harvest unchanged.

## Week 33–34 — Expeditions and helper
NpcSession owns ExpeditionModel and FarmHelperModel. Schema 3 adds optional progress records with chart and completion prerequisites, validated day stamps and bounded quantities. Launch consumes both provisions atomically; reward collection rolls back active state if the inventory cannot accept both outputs. Game-day duration only. FarmingModel.DayAdvanced fires after daily growth and rain hydration, before normal change notifications; NpcSession invokes helper dawn once, watering up to three dry growing plots without intermediate notifications. Save restore does not trigger work. Helper construction and assignment consume fixed costs; assignment clears at dawn even if rain already hydrated the farm. Scene-local modal and two map markers are driven by the actual Greenhaven nodes, with local language and state subscriptions.

## Week 35–36
FarmingModel retains base tier/capture capacity and appends six island plots only after unlock; island plot indices 12–17 have separate serialized array. Rain hydrates all active plots; dawn irrigation waters first three village plots before NpcSession helper event. Wand cannot cross plot groups. FarmHelperModel carries optional island task flags, one scheduled day, caps island at five and village at three. Save validation requires Cottage for pump, built helper and pump for island, valid crop states and unlocked island region. FarmIslandWorld reuses the global clock, inventory and farm model, with distinct water collision and map markers.

## Week 37–38
NpcSession owns OrchardModel with three stable OrchardTree records and hive progress; age and regrowth use absolute game days. Plant preflights occupancy, island, coins and wood, commits all before publishing. Harvest preflights bag, resets harvest date before inventory event. Apiary dawn only runs once per game day and caps nectar at two; a flowering tree and non-rain weather are required. Honey collection resets charge before bag change. Schema 3 optional orchard record requires island and validates all dates, harvest age and hive charge; legacy saves default to no orchard. Island visuals derive from stage and hive readiness; Elara page 5 trades orchard goods.
SceneManager retains loaded PackedScene resources through scene transitions to avoid managed-resource handle instability; instantiated nodes remain scene-owned and freed. Cache cleared on manager shutdown.

## Week 39–42 — Livestock and fishing
NpcSession owns LivestockModel and FishingModel. Schema 3 optional fields validate island prerequisite, prerequisite buildings, bounded trust and quantities, and non-future day stamps. No dawn mutation of products: pending output derives from saved feed day; capacity failures leave pending intact. Two livestock kinds, independent pet/feed stamps, trust cap five, product cap two. Fishing daily exchange uses an atomic inventory transaction, pond feed checked against overflow, stock persists, three-day maturity and two-fish harvest. Island sites use actual scene positions and sprites; livestock modal locks input, fishing uses contextual E interactions. Cooking page two has egg, cheese, fish recipes. Elara page six/seven trades only while active. Old schema 3 saves default both records.

## Week 43–52
LivestockProgress adds optional Duck record (pond prerequisite). FarmingModel extends backing array to 21 with unchanged old village and island indices; greenhouse rows 18–20 bypass season and rain, segregate wand and helper ranges. Optional greenhouse/lighthouse/emitter save flags enforce prerequisite closure and exact plot count, validated before mutations. Starleaf appends stable CropKind; FarmPlot texture matrix uses enum length. NpcSession IslandOrdersModel stores latest game week, three-bit mask and bounded lifetime delivery count; ranks derived; atomic consumption and coins before events. GatheringModel uses existing stamps for island-only Mooncap and crystal, checks actual farm day and access. Emitter waters greenhouse seedlings when built, planted and every dawn. FishingModel now commits cast stamp before notifying inventory observers. Shop and cooking navigation wrap in both directions.

## Week 60 — Quality and Tide Cove
Storage has fixed 32/48 capacities; deserialize legacy 16-element arrays by padding null slots. Sort preserves first eight bag slots. Indoor region maps to GreenhouseWorld and validates greenhouse built. Shrine requires lighthouse; gathering stamp requires shrine. Orders persist catalog set for that week. Fishing uses a deferred atomic exchange, and cosmetic elements do not alter simulation.

## Week 71 — UI skin
A single shared Theme references an original button atlas with 5 role columns and 5 state rows, 8px nine-slice margins, a panel frame, and state-specific font colors. AetherButtonSkin chooses variations by stable node name, caches icon regions, and preserves input geometry. ButtonFeedback registers once per control; reduced motion uses immediate states, otherwise a short tint tween. Sound is routed to SFX. Gameplay and save data unchanged.

## Week 72 — Adventure HUD
AdventureVitals reads CombatSession.State without modifying it. PixelMeter clamps finite normalized values, renders pixel-snapped segmented bars and interpolates health at a bounded rate; processing stops at the target. ReducedMotion snaps health immediately. Attack recovery is computed from AttackCooldown/AttackInterval and is shown only in Greenwood and Ancient Mine; it is not a stamina mechanic. Decorative controls ignore pointer events. Journal progress is a display of FirstFlowStage (0–4), refreshed on opening; local objective and map routing are unchanged. Elara retains stable node IDs and nine pages, with separated speech, page navigation, balance, offer and feedback rows. No save schema or gameplay changes.

## Weeks 73–80 — Adventure polish
ItemPresentation maps stable item IDs to descriptive tiers and categories; never persisted or used for economic/drop logic. InventoryHud observes bag/chest and preferences; inspector resolves hovered indices against current pages and clears hover on navigation. Successful ResourcePickup adds a short scene-owned badge after the atomic inventory commit. PlayerMotionEffects uses eight slots and actual velocity; mature FarmPlot art alone sways, non-mature plots disable processing. CameraLookAhead drives a top-level camera in world space (not Offset), rounds the sum of player position and lead after MoveAndSlide on the physics tick, and retains scene limits. SceneArrivalFade observes SceneTree.SceneChanged, is always-processing, input-transparent and skips reduced motion. SwingArc and ImpactSpark are scene-local and expire, do not modify combat. QuickEat/Attack go through InputActions and existing scene guards. RegionMap only resolves actual available landmarks; tracked pin and HUD straight-line distance are scene-local, refreshed at 5 Hz. Crafting/Cooking visual states derive from model preview; no special bypass of crafting transactions.

## Weeks 81–85 — Aether adventure
TerrainDetails uses deterministic cell hashing and draws only once per invalidation; marks are attached to Ground and do not change physics. CharacterShadow and PlayerAnimation action pose are presentation-only; sprite anchor and preference-controlled short duration are maintained. AetherHud alignment is derived from real rune values; Restored fires only after successful model commit; AetherBurst expires and uses a fixed radius in reduced motion. EquipmentPanel reads existing bag/chest items and character profile, HP and effects; readiness selects the existing hotbar item or swaps to an empty hotbar slot without replacing contents. No new equipment schema or stat modifiers. SlimeBehavior has a scene-local hysteresis state and home leash; EncounterIndicator reads stable combat health and charge/radius without inflicting damage. No save schema change.

## Weeks 86–90 — Aether mastery
SkyShadows renders five deterministic cloud silhouettes and redraws at most 10 Hz; rain redraw is capped at 30 Hz and disabled while invisible. NPC idle presentation stores authored anchor and suspends processing under ReducedMotion. DayNightCycle updates tint and lanterns on minute/weather changes; clock remains authoritative in FarmingModel.
SaveSession owns MasteryModel, subscribes to successful harvest/gather/hit/discovery/flow events and unsubscribes at shutdown. Optional schema 3 Mastery record defaults to zero for earlier saves; bounded 0–90 XP per category validated before mutation. One XP per crop harvest, renewable gathering success, and hit; three per first memory discovery; ten for first flow restoration. Levels 1–10, ten XP per level, no stat bonuses. Older saves retain quest-based spell unlock without retroactive XP.
Pulse uses original combat transaction and one damage, requires restored First Flow, no pause/modal, facing and <=62px range, static collision ray with layer 1; only Greenwood and mine. Sentinel must be awake. Shares attack recovery and adds 3s scene session cooldown; failed casts consume no cooldown or XP. The cast effect is transient, reduced-motion-aware and has no hit logic. Spell cooldown resets on rest or load like existing attack cooldown. Balance values are hypotheses pending playtest.
ButtonFeedback now uses a single active-tint list with 85ms interpolation instead of per-button managed Tween wrappers; cancels on tree exit and disables processing when empty. Immediate reduced-motion colors and click audio remain unchanged.

## Weeks 91–95 — Aether guardian
Two palette variants reuse the existing 32px eight-animation layout; stable outfit IDs are whitelisted and old IDs unchanged. ProfileSession emits Changed after an actual wardrobe change; PlayerController updates its SpriteFrames only when outfit ID differs and unsubscribes on scene exit. ToolAction is scene-local with 0.3s lifetime, displayed only after successful interactions; its icon and particles never alter physics or inventory, and reduced motion keeps anchor and particles stationary.
MasteryProgress extends its optional schema-3 record with rank integers (default zero). Each branch can spend at most two earned level points, validated against XP prior to save restore. Farming seed bonus uses the existing batch-add transaction, preserving rollback if backpack cannot fit all outputs. Gathering adds rank to raw resource yields, excluding Mooncap and Tideflower. Adventure adds half a second per rank to ward duration; no increased max HP or damage. XP and ranks persist, cooldowns do not.
Dodge has fixed .20s session timer and 2s cooldown, actual movement through MoveAndSlide (190px/s, no teleport) and blocks damage/attacks during dodge. Ward requires restored flow and adventure region, absorbs one damage event during a bounded 2–3s period, 6s cooldown. Active protection clears on encounter exit; cooldowns reset on rest/load. Aura is read-only. Defense controls respect modal/pause and scene guards, cooldown labels update only at second/language changes. Terrain detail derives from real water adjacency, building foundation follows original art anchor with no collision changes. Numerical values remain playtest hypotheses.

## Weeks 96–100 — First Flow release candidate
All five original character sheets retain their first eight 32px animation rows; eight additional diagonal idle/walk rows add three-quarter poses, each composed from original owned pixels. ResolveAnimation selects an octant using the tangent of 22.5 degrees; movement speed and collision are unchanged.
InventoryModel.CanMoveToSlot and TryMoveToSlot preflight both indices, destination capacity and matching item stack limits. Commit source/destination together, then publish one event per changed inventory; merge partial stacks and leave remaining quantity in source. InventorySlotButton delegates Godot's native drag preview and drop callbacks to InventoryHud; token, source snapshot and panel state are checked on drop. Open/close/page navigation cancels pending tokens. Existing click transfer and sort remain.
AmbientMotes reads existing season/daypart/weather state, renders at most 24 deterministic flecks and updates at most 8 Hz; no extra particle nodes or RNG. Reduced motion and rain hide the effect.
Preference schema 5 adds opt-in TouchControls, default false for all older schemas. MovementPad stores one pointer, normalizes its own direction and clears it on release, blocked input, pause, focus loss or teardown; it never releases a keyboard/joypad action. PlayerController combines normalized touch and standard input vectors and honors locks, with no speed increase. SaveHud uses an alternate compact layout only when the pad is enabled. Controller bindings use standard InputMap and existing gameplay action guards; B follows the cancel path. Existing mouse and keyboard shortcuts remain. Physical controller and touch acceptance pending.

## Weeks 101–120: optional homestead extension
HomeModel owns unique decoration bitset and four placement IDs; MistwoodModel owns trail, echo bitset, daily harvest stamps, delivery. FieldGuideModel derives twelve immutable milestone requirements from SaveData, credits only once and stores the claim bitset. Schema 3 optional defaults retain v1.00 compatibility; validation occurs before restore. QuietRegionWorld reuses existing input route, shared bag, journal, save, clock and audio; no duplicate autoloads. Map terrain is cached, optional pins are derived from live scene anchors. Return transitions use the scene manager departure context only during pending transition.

## Weeks 121–130: fair and Frostlands
LanternFairModel stores four last-contribution years; a contribution is authorized by current season, restored flow, available materials and coin capacity. FrostArchiveModel stores opened, pages bitmask, sequence progress and delivery. The puzzle can only be operated from the archive core in the scene UI. Save validation rejects future stamps, impossible page/sequence combinations, unopened region saves and delivered-before-restored. Optional schema-3 fields default for older saves. Frostlands uses QuietRegionWorld and scene-owned FrostSnow (8 Hz maximum, reduced motion). No new autoloads.
