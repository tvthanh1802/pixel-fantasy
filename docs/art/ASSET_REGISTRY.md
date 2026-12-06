# Asset Registry · Week 02

| Asset | Nguồn | Quyền sử dụng / trạng thái |
|---|---|---|
| `assets/sprites/player/wanderer/wanderer.png` | Gói PixelFantasy Day 010 Character Assets do trợ lý tạo trong cuộc trao đổi dự án; bổ sung gait prototype nội bộ | Nguyên bản dự án, không trích game khác; cần duyệt production |
| `references/wanderer_idle_source.png` | Atlas gốc từ cùng gói Day 010 | Tài liệu nguồn, không import vào game |
| `references/wanderer_sprite_preview.png` | Phóng nearest từ atlas runtime | Preview, không phải asset runtime |
| Ba ảnh JPEG trong `references/` | Concept AI đã tạo riêng cho PixelFantasy trong cuộc trao đổi dự án, bản thu nhỏ | Tham chiếu nội bộ, không import vào game |
| Sprite môi trường, tile cũ | Week 01, tự tạo | Placeholder |

Không copy tài sản hoặc mã từ game/mod bên thứ ba. Công cụ tạo ảnh mới hết lượt trong phiên này; dùng asset sẵn có, không coi ảnh concept là sprite sản xuất. Bản thiết kế Wanderer A chỉ là lựa chọn thử nghiệm.

Atlas hàng 0–3: idle down/left/right/up; 4–7: walk cùng thứ tự. Mỗi hàng 4 frame 32×32, chuẩn RGBA, pivot (16,30). Frame đi thứ 2 và 4 là passing pose có chủ ý; hai frame stride khác nhau.


## Week 03 additions

- Greenhaven environment: 12 original AI-generation sprites and a 16-tile atlas approved for integration as visual candidates (not final). Source and prompts: GREENHAVEN_ASSET_PROVENANCE.md.
- `assets/sprites/ui/inventory/`: four new AI-generated pixel-art sprites (normal slot, selected slot, wood icon, stone icon). Source sheet cropped, alpha thresholded and scaled by nearest-neighbor. All four RGBA; slots 32×32, icons 24×24. For PixelFantasy only, original generation.


## Week 04 additions
Original generated cottage (80×80), Moonroot seed and watering can (24×24), crop sprites (16×16, 20×24, 24×28), mature-derived item icon (24×24). Clean alpha and nearest scaling; AI-generated solely for PixelFantasy. Preview composite illustrates possible mixed growth, not runtime screenshot. Visual approval pending.

## Week 05
Six original Elara and garden sprites. See [Elara asset provenance](ELARA_ASSET_PROVENANCE.md).

## Week 06
Six original Greenwood assets and composite scene preview: [provenance](GREENWOOD_ASSET_PROVENANCE.md).

## Week 07
Six original Aethercraft assets: [provenance](AETHERCRAFT_ASSET_PROVENANCE.md).

## Week 08
Title screen background [provenance](TITLE_ASSET_PROVENANCE.md).

## Week 09
See [onboarding provenance](ONBOARDING_ASSET_PROVENANCE.md): Travelling Season illustration, azure and ember outfit atlases, and original guide chime.

## Week 10
[Journal illustration provenance](JOURNAL_ASSET_PROVENANCE.md). The functional map derives from scene geometry and is not generated artwork.

## Week 11
[Audio and wind chime provenance](WEEK_11_AUDIO_PROVENANCE.md) — 11 original cues, 3 ambience loops, 24×32 transparent wind chime.

## Week 12
[Restored garden journal art provenance](WEEK_12_JOURNAL_PROVENANCE.md) — original illustrated completion card, 208×92.

## Week 13
[Adventure profiles illustration](WEEK_13_PROFILES_PROVENANCE.md) — original title panel header, 282×72.

## Week 14
[Garden lantern provenance](WEEK_14_LANTERN_PROVENANCE.md) — original transparent 24×40 lantern post.

## Week 15
[Rain puddle and ambience provenance](WEEK_15_WEATHER_PROVENANCE.md) — original transparent 28×12 decal, original six-second procedural loop.

## Week 16 — Workshop
Six original generated and processed assets: Garrick front/portrait, crafting workbench, wooden plank, stone fitting, watering wand. [Provenance and paths](WEEK_16_CRAFTING_PROVENANCE.md).

## Week 17 — Gathering
Six original generated sprites (deadwood/slate available and depleted, axe and pickaxe inventory icons); [provenance and paths](WEEK_17_GATHERING_PROVENANCE.md).

## Week 18 — Homestead
Original tier-2 cottage and land board sprites. [Provenance and paths](WEEK_18_HOMESTEAD_PROVENANCE.md).

## Week 19 crop varieties
Ten generated sprites: Sunberry/Frostbloom three growth stages plus seed and harvest icons. [Provenance](WEEK_19_CROPS_PROVENANCE.md).

## Week 20 cooking
Four original generated sprites: outdoor cooking hearth, Moonroot stew, Sunberry jam, Frostbloom tea. [Provenance](WEEK_20_COOKING_PROVENANCE.md).

## Week 21 friendship
Two original generated 32×32 UI sprites: handshake friendship emblem and wrapped gift. [Provenance](WEEK_21_FRIENDSHIP_PROVENANCE.md).

## Week 22 community requests
Two original generated sprites: 40×40 community notice board and 32×32 scroll icon. [Provenance](WEEK_22_REQUESTS_PROVENANCE.md).

## Week 23 Ancient Mine
Six original generated props/icons and one code-authored mine terrain atlas. [Provenance](WEEK_23_MINE_PROVENANCE.md).

## Week 24 Lyra and Memory Journal
Four original generated sprites: Lyra, portrait, tablet and book. [Provenance](WEEK_24_MEMORY_PROVENANCE.md).

## Weeks 25–26
Six original generated cartography/forge sprites; see [provenance](WEEK_25_26_PROVENANCE.md).

## Weeks 27–28
Eleven original generated sentinel and wheat production sprites; see [provenance](WEEK_27_28_PROVENANCE.md).

## Week 29–30
Nine original generated sanctuary sprites; see [provenance](WEEK_29_30_PROVENANCE.md).

## Week 31–32
Nine original tea garden sprites; see [provenance](WEEK_31_32_PROVENANCE.md).

## Weeks 33–34
Six original dispatch/helper sprites, see [provenance](WEEK_33_34_PROVENANCE.md). All six integrated in Greenhaven and item inventory UI.

## Week 35–36
Six original island/environment sprites, all integrated. [Provenance](WEEK_35_36_PROVENANCE.md).

## Week 37–38
Six original orchard and apiary sprites integrated. [Provenance](WEEK_37_38_PROVENANCE.md).

## Weeks 39–42
Fourteen integrated original livestock, dairy, dock, pond and food sprites. [Provenance](WEEK_39_42_PROVENANCE.md).

## Weeks 43–52
21 original integrated sprites (duck, greenhouse, crop, artisan, delivery, gathering, lighthouse and emitter). [Provenance](WEEK_43_52_PROVENANCE.md).

## AI 01 · Bright Cozy (2026-12-06)
| File | Type | Tool | Source / prompt | License | Edits |
|---|---|---|---|---|---|
| `assets/sprites/ui/aether/button_atlas.png` | 32×24 button states | Pillow | Original project frames, honey wood, gold focus, moss/sky color cues | Original PixelFantasy project art | Scripted bevel and palette |
| `assets/sprites/ui/aether/panel_frame.png` | 32×32 panel | Pillow | Botanical nine-slice, sky interior | Original project art | Scripted corner decorations |
| `assets/sprites/ui/aether/slot_*.png` | 32×32 inventory states | Pillow | Original pixel slots | Original project art | State-specific colors |
| `assets/sprites/ui/design_system/frame_*.png` (except high contrast) | 40×40 scoped frames | Pillow | Original material frames | Original project art | Palette and bevel |
| `assets/sprites/ui/aether/icon_atlas.png`, `assets/sprites/ui/design_system/icons_16.png`, `icons_32.png` | Pixel icons | Pillow | Existing original AI01 silhouettes | Original project art | Palette snap, nearest 2× |

## AI 05 — Living World (2026-12-06)
Original project-specific pixel drawings using Python/Pillow, no external source
or third-party art. Source: `tools/generate_living_world.py`; remapped to
`PALETTE_BRIGHT_COZY.json`, padded to grid with binary alpha. Visual approval pending.
All paths relative to `assets/sprites/environment/living_world/`.

| File | Loại | Công cụ | Ngày | Prompt/Nguồn | Giấy phép | Chỉnh tay |
|---|---|---|---|---|---|---|
| fence.png | Prop | Pillow | 2026-12-06 | Original wooden fence | Project original | Palette, grid |
| grass_tuft.png | Decal | Pillow | 2026-12-06 | Original grass | Project original | Palette, grid |
| meadow_bloom.png | Decal | Pillow | 2026-12-06 | Original meadow flowers | Project original | Palette, grid |
| path_gravel.png | Decal | Pillow | 2026-12-06 | Original gravel | Project original | Palette, grid |
| chimney_smoke.png | FX | Pillow | 2026-12-06 | Original smoke cluster | Project original | Palette, grid |
| butterfly_0.png | FX | Pillow | 2026-12-06 | Original open wings | Project original | Palette, grid |
| butterfly_1.png | FX | Pillow | 2026-12-06 | Original closed wings; shared pivot | Project original | Palette, grid |
| pond_ripple.png | FX | Pillow | 2026-12-06 | Original water ripple | Project original | Palette, grid |
| fallen_leaf.png | Decal | Pillow | 2026-12-06 | Original autumn leaf | Project original | Palette, grid |
| snow_patch.png | Decal | Pillow | 2026-12-06 | Original snow patch | Project original | Palette, grid |

## V3.3 — Wanderer character refresh
Five original 128×512 RGBA atlas replacements, authored pixel-by-pixel with
Python/Pillow (2026-12-06). Source: user-supplied Bright Cozy A/B/C character
concept in project chat; no concept pixels sampled. Reproduce with
`tools/draw_wanderer_v33.py`. The classic costume follows A (moss coat, red
scarf, satchel); ember uses B-inspired green cloak and floral accent; azure
uses C-inspired cream/blue coat. Violet and sunset remain additional variants.
All save IDs and 16 animation names remain unchanged. 32×32 cells, pivot
(16,30), four frames per animation, binary alpha, canonical 32-color palette.
Original project art, manual polygon/pixel layout. Runtime visual approval pending.

## V3.3 — Female Wanderer option
Five original female atlases, same palette/grid/16 animation names, drawn with
`tools/draw_wanderer_v33.py` from the approved Wanderer design. Distinct chestnut
locks and braid, same clothing options and gameplay collision. Legacy saves
without Gender default to male; new profiles persist male/female per slot.
## V3.7–V3.8 World Art Overhaul (AI05)
30 runtime PNGs: project-original sprite derivatives, two independently authored terrain atlases, moss-pine variation and Slime rise frame. The source artwork remains intact. See [manifest](WORLD_OVERHAUL_MANIFEST.json) for dimensions, provenance and pivot; visual approval remains pending. Reproduce with `python tools/build_world_overhaul.py` (Pillow).

## V4.1 — Character appearance and identity
- Ten 128×512 semantic appearance masks, authored with `tools/draw_wanderer_v33.py`, map hair, eye and skin regions independently of garments. Marker colors are metadata (never displayed), not palette violations. All runtime replacement colors use the approved Bright Cozy palette.
- `assets/sprites/ui/pixelfantasy_logo_v41.png`: original wordmark rendered with DejaVu Serif Bold and hand-drawn leaf/crystal ornament, 268×42. Font is only rendered into the raster.
- `assets/sprites/ui/title_background_v41.png`: warm color grade of the existing project-original title artwork; original retained. Reproduce both with `tools/draw_v41_identity.py`.
## V4.6–4.8 Living World (AI05)
13 original scoped seasonal assets (8 derived terrain atlases, 5 hand-authored procedural overlays). [Manifest](LIVING_SEASONS_MANIFEST.json) records dimensions, pivot, source and collision policy. Generate with `python tools/build_living_seasons.py`. Only grass row palette changes; all other atlas pixels and all physics polygons remain unchanged. Visual approval pending.

## V5.8 — AI04 story journal visual refresh
Four project-original palette-constrained pixel artworks (no third-party assets):
- `assets/sprites/ui/journal_art.png` and `restored_garden_journal.png`: 208×92, paired dry/flowing Greenhaven channel, shrine and Moonroot beds. Journal switches on the existing water-restoration state.
- `assets/sprites/ui/memory/journal.png` and `requests/scroll.png`: 32×32, binary-alpha rune folio and sealed delivery scroll.
- Source: `tools/draw_ai04_story_art.py`; deterministic Pillow drawing, four palette-matched banner variants via `--preview`. All original resource paths, dimensions and save IDs retained. Nearest filtering; no collision or gameplay-stat changes.
## V5.7 art polish — generated runtime replacements
Original six-object OpenAI image generation atlas: cottage, forge, well, oak, pine and stone arch. Cropped, alpha-thresholded, nearest-resized and mapped to locked 32-color palette; moss pine is a derived variant. Existing canvas sizes and bottom anchors retained. [Source hash, crop and bounds](V57_GENERATED_WORLD_ART.json); importer `tools/import_v57_world_art.py`. Concept mockup is not a playable scene texture. No third-party asset.

V5.7 detail pass: original generated environment and furniture sheets, 12 runtime sprites. Existing footprint/canvas retained; dormant planter remains distinct from restored lush planter. See [detail provenance](V57_DETAIL_ART.json) and `tools/import_v57_detail_art.py`.

### V5.6 Management production UI
- assets/sprites/ui/management/{frame_wood,frame_moss,card_moss}.png — 48×48 nine-slice, 10px margins.
- assets/sprites/ui/management/slot_{normal,hover,pressed,selected}.png — 32×32 pixel slot states.
- Original deterministic artwork, generated by docs/art/generate_management_ui.py; locked Bright Cozy palette, binary alpha, no third-party imagery. Concept image is design reference only. Integrated via ManagementSkin and InventoryHud.
- V5.6 visual reference refinement: header_plaque.png (64×24), honey-gold grain borders and moss interior. Original concept-inspired artwork; no baked UI text or scenery.

- V5.8 UI integration: `assets/sprites/ui/leyline_badges.png`, 160×32 original five-cell atlas (32px Water, Wood, Earth, Wind, Light), binary alpha, approved palette, generated by `tools/draw_ai04_leyline_art.py`. Dedicated journal page uses existing restoration flags; dimmed dormant badges and localized status/benefit. NPC dialogue, friendship, requests, memory and puzzle panels reuse existing Bright Cozy nine-slice textures without changing portraits or mechanics.

V5.7 plaza polish: original procedural stone paving replaces path row in five village atlases, matching all seasons. WellPlaza is a separate non-colliding tile layer restricted to existing dry walkable tiles. Generator: `tools/polish_v57_terrain.py`.

## V5.9 QA feedback
Three original 16×16 status glyphs in `assets/sprites/ui/qa_feedback/` (saved, warning, error), authored with `tools/draw_qa_feedback.py` using the locked UI palette; binary alpha, nearest sampling. Used by SaveHud for successful saves, failed writes and confirmation warnings. No external source.

## V6 creator backplate
- `assets/sprites/ui/character_creator_backplate.png`, 640×360, decorative illustration supplied by AI00; actual buttons, swatches, and animated character remain live controls. Manual rendered visual approval pending.

## V6.5 living story
- `assets/sprites/world_overhaul/alden_v65.png`: original 32×32 palette-constrained elder sprite, transparent background and local lantern, placed at plaza stations and connected to community request interaction. No changes to existing NPC artwork.

## V6.7 Meadow parcel
Original deterministic pixel sprites, generated by `tools/draw_v67_meadow.py` under the project license: 32×24 bench, flower bed, herb bed; 12×10 bird. Transparent backgrounds, nearest sampling, independent sprites. Bench pivot and collider rotate together; beds remain upright. Runtime owner: MeadowParcel. No external imagery.
Two additional 16×16 original sprites from the same generator: basket (Greenhaven well and cottage), waystone (Greenwood channel and Ancient Mine sentinel area). Decorative, no collision changes.

## V7 integration palette reconciliation
Meadow sprites and Alden are mapped to the existing locked world palette, without changing canvas, transparency, anchors or collision. Meadow generator applies the same mapping reproducibly. Elara portrait remains illustration art rather than world tiles. All require visual approval in rendered gameplay.

## V7.5 Story assets
Original project pixel art, generated by tools/draw_v75_story.py from PALETTE_BRIGHT_COZY.json. All assets 32×32, binary alpha, centered sprite coordinate, no collision changes, project license (no third-party source). Runtime path assets/sprites/story_v75/:
- root_dormant.png / root_lit.png — root glyph
- canopy_dormant.png / canopy_lit.png — canopy glyph
- seed_dormant.png / seed_lit.png — seed glyph
- trail_marker.png / flow_marker.png — dry / restored trail arrow
- garden_sprout.png / garden_bloom.png — immediate / next-day garden response

## V7.5 First Flow illustration continuation
Six original generated journal images with locked-palette runtime copies and individual provenance: [V75 First Flow illustrations](V75_FIRST_FLOW_ILLUSTRATIONS.md). Original chat images are concept illustrations; review pending. No third-party art was copied.
Two additional Wood leyline illustration textures (dormant and awakened) use the same provenance and runtime processing; see the manifest's Loạt 3 section.

## V7.5 — 16-bit visual direction follow-up
Four original NPC expression atlases and two visual comparison boards: [V75 NPC expression and storyboard manifest](V75_NPC_EXPRESSIONS.md). Both boards are design reference only, not a runtime map.

## V7.5 — Seasonal personal quest visual studies
Four static concept images for the existing NPC personal quests; [reference manifest](V75_PERSONAL_QUEST_REFERENCES.md). Not imported as runtime terrain, animation or collision.

## V7.5 independent review — shared AI00 NPC portrait assets
Eight neutral/happy production PNGs and their Godot import sidecars copied byte-for-byte from AI00 branch feature/v7.1-7.8-production-character-art at bbec6227081cb1d7be7fdcae33d9d026ab70dd7b. [Per-file manifest, provenance, dimensions, rights and hashes](V75_SHARED_PORTRAIT_MANIFEST.json). Original AI04 expression atlases are reference only, no runtime consumers; all NPC UI resolves through NpcDialoguePortrait. No new third-party license or new art.


## V7.5 follow-up — AI00 Concerned / Curious portraits
Eight additional canonical production PNGs are integrated byte-for-byte from AI00 commit `90ddd03cda2341348bb657af04c7324ffa0515f4` on `feature/v7.1-7.8-production-character-art`: `production_concerned.png` and `production_curious.png` for Elara/Garrick (96×96) and Lyra/Alden (64×64). AI00 authored native-pixel facial expression strokes from each NPC's canonical neutral portrait, retaining the original silhouette, colors, hair and clothing. Provenance, per-file SHA-256 and Git blob SHA are recorded in [V75_SHARED_PORTRAIT_MANIFEST.json](V75_SHARED_PORTRAIT_MANIFEST.json). The source commit has no matching `.import` sidecars for these eight PNGs; Godot editor import generates those locally. All 16 expressions (neutral/happy/concerned/curious) are routed through `NpcDialoguePortrait`; unavailable expression art falls back to neutral, and unavailable neutral art returns null without throwing. No third-party artwork or independent new license is introduced.
