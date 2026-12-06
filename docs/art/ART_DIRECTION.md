# Art Direction · Day 008

**Cozy Fantasy × Magical Wilderness** là định hướng đã chốt. Greenhaven có ánh sáng ấm, mái ngói đất nung, khu vườn và đèn tinh linh. Greenwood dùng cây cổ thụ, ánh sáng qua tán lá và dấu vết Aether để gợi tò mò. Giữ silhouette Player, mép nước và vật cản dễ đọc khi di chuyển.

Với The First Flow, vẽ cùng một góc vườn ở ba thời điểm: máng cạn, nước vừa trở lại, luống cây mới sáng hôm sau. Người chơi cần nhận ra thay đổi ngay cả khi chưa mở hội thoại. Day 009 chuẩn bị concept nhân vật và hướng sprite. So độ đọc của nhân vật với tile 16×16 và viewport 640×360 hiện có. Enhanced 2D và HD-2D còn chờ thử nghiệm kỹ thuật.

## Week 02 · Enhanced 2D (hướng thử nghiệm)

Giữ top-down 2D, tile 16×16 và sprite 32×32, viewport 640×360, integer scaling, camera zoom 2×. Không đổi sang HD-2D ở tuần này. Độ rõ silhouette và anchor chân quan trọng hơn số chi tiết. Hướng A (Wanderer) là lựa chọn thử nghiệm có thể thay; áo xanh rêu, khăn đất nung, túi da, tóc nâu. Dùng màu rêu làm nền, đất nung làm điểm ấm, Aether ngọc lam dùng tiết chế. Không đưa thay đổi canon từ concept art vào game tự động.

| Reference | Mục đích |
|---|---|
| [Greenhaven](references/greenhaven_day.jpg) | Mái ngói, vườn, lối đi và ánh sáng ấm |
| [Greenwood](references/greenwood.jpg) | Rừng có chiều sâu, tán cây, ánh Aether |
| [Wanderer A/B/C](references/character_concepts.jpg) | So sánh thiết kế người chơi |
| [Runtime sprite](references/wanderer_sprite_preview.png) | So idle/walk 4 hướng, chưa là production art |

Art Playground dùng map cũ làm đối chứng, tông tối xanh và hai vùng sáng ấm. F5 → Art Playground để xem. Chất lượng art production vẫn cần duyệt và thay bộ tileset/props ở milestone art riêng; không dùng concept toàn cảnh làm bản đồ có collision.

## Bright Cozy UI · AI 01
UI-specific locked 24-color palette: [bright_cozy_palette.json](bright_cozy_palette.json). Wooden honey trim, sky-blue information panels, moss-green actions, warm gold focus and leaf accents. UI uses 16px icon cells (32px nearest variant), top-left light, one-pixel warm dark outline, flat stepped highlights, binary alpha. Nine-slice borders retain legacy dimensions and margins. Text remains light on dark interior for readability. High contrast accessibility is a separate explicit preset. This palette does not change world art or gameplay.

## V3 · Bright Cozy × Magical Wilderness
AI 05 uses the approved 32-color [palette](PALETTE_BRIGHT_COZY.json) for authored
sprite pixels (runtime lighting/tint excluded). Existing legacy generated artwork
is grandfathered until individual art replacement is reviewed; do not globally
quantize the whole game without comparing readability. Tile 16×16, sprite canvases
multiples of 16, top-down 3/4, upper-left light, lower-right shadow, 1px dark
chromatic outline, flat 2–3-level shading, binary alpha, nearest and integer scale.
Ground decals and FX may use small opaque clusters inside transparent 16px cells.

## V4.1 Character system handoff
Keep 32×32 cells, 8 directional idle/walk clips, foot pivot (16,30). Hair/eyes/skin are semantic masks, not whole-sprite tint. Do not modify their marker palette or dimensions without regenerating and testing both genders and all outfits. Gear anchor is presentation-only; inventory still owns items and combat owns hit logic. The V4.1 title artwork and logo can be assigned to TitleMenu's exported properties by AI03 without touching player state.

## V7.6+ · Bright Cozy 16-bit world standard (owner update)

Effective for new artwork and revisions from V7.6 onward. Use the readability and
warmth of classic top-down farming/life RPGs as a genre reference (Stardew Valley /
Sunflower Land), not as an asset or map to reproduce. PixelFantasy remains an
original Pure 2D world with its established architecture, lore and visual identity.

- **Scale and view:** 16×16 native terrain tile, slightly angled top-down view;
  use one consistent ground plane and perspective. Character silhouette is about
  16×32, with an oversized readable head and stylized proportions, not realistic
  anatomy. Keep the existing 32×32 transparent animation cell and foot pivot
  (16,30) for compatibility; the visible body width and the cell width are not
  the same thing. Buildings, trees, and larger props may occupy multiple tiles,
  but anchor to the same ground grid with an explicitly documented footprint.
- **Palette:** use the approved 32-color world palette above. Full saturation
  with warm foliage, earth browns and golden sunlight; prioritize a readable
  silhouette over texture noise. Seasonal variants preserve art dimensions,
  tile indices, ground contact, collision, and walkable routes. Seasonal lighting
  or accents may change hue; do not replace the world palette with arbitrary RGB
  or recolor globally without review.
- **Portraits:** conversation portraits are a separate, more detailed, expressive
  anime-style illustration asset. Do not scale up a gameplay sprite as a portrait
  or force detailed portrait proportions into the tiny world sprite. AI00/AI04
  own character and story art; AI05 checks only shared scale/readability.
- **Static and moving art:** a PNG is static. A new walking sheet must contain at
  least 4 directions × 4 ordered frames (16 minimum); tool swing sequences use
  3–4 frames per required direction. Keep existing extra diagonal clips and
  synchronized body/gear layers; do not delete them to meet the minimum. Record
  row/column mapping, frame dimensions, pivot and duration. Trees swaying and
  water glints/flow are code-driven where possible; no redundant image frames for
  static architecture or foliage. Motion must respect Reduced Motion and never
  move the collision footprint.
- **Runtime presentation:** nearest filtering, 640×360 base viewport, 2× camera
  zoom, integer stretch, keep aspect and world-space camera pixel snap. Do not
  deliver a concept illustration as a collision-bearing map. Assemble terrain
  with TileMapLayers, separate y-sorted entity sprites, and collision geometry.
- **Review handoff:** show each newly generated concept image directly in the
  project conversation; label concepts separately from native runtime art and
  from actual gameplay screenshots. Each runtime asset records source, license,
  native dimensions, pivot, placement/collision, seasonal or animation metadata
  as applicable. The owner performs actual build/playtest/visual acceptance.

The approved palette can be grouped by seasonal mood without introducing new
colors: spring highlights #B5C66B / #D4DF9A / #F6D889; summer greens #506933 /
#768A43 / #95A034; autumn earth and leaf highlights #AE794C / #D96E41 /
#E8B85D; winter pale stone and ice #DED6BB / #DDF5EA / #A5D7CF with warm wood
and window light. Water and Aether retain the existing teal family for clarity.

## V7.5 — Bright Cozy 16-bit (owner art directive)
- Original pure 2D, top-down with slight tilt; 16×16 tiles. Typical visible character body approximately 16×32, chibi large head and readable silhouette, not realistically proportioned. Keep existing 32×32 atlas cell and (16,30) foot pivot contract until coordinated migration.
- Warm saturated seasonal palette: green foliage, earthy browns, golden light; honor the locked Bright Cozy world palette. Use restrained Aether accents. No wholesale shader blur or photographic treatment. Seasonal colors and weather may be applied by the owning presentation system.
- Dialogue portraits are distinct from gameplay sprites: more detailed anime-inspired faces, distinctive clothing and character identity, consistent head scale across expressions. Portrait-only skin/hair ramps are permitted; do not use them to modify the locked world sprite palette.
- Art is static. For actual motion, provide real sprite-sheet poses (four directions × four walk frames, three or four tool action frames) and play through code. Trees sway and water flows through presentation code; static images alone are not animation. No change to existing AI00 frame/pivot contract.
- Every newly presented artwork should appear visually in the project conversation. Keep reference mockups clearly separate from playable scene/collision assets.

## V7.4 — Bright Cozy, 16-bit gameplay scale (owner steering)
- Original top-down 3/4 pixel art, warm saturated moss, earthy brown, honey sunlight; 16×16 tiles. Distinct spring/summer/autumn/winter palettes. Keep source world assets within PALETTE_BRIGHT_COZY.json; seasonal/time/weather modulation is runtime presentation.
- Compact chibi proportions: readable large heads, approximately 16×32 visible character footprint within existing 32×32 atlas cell; keep pivot (16,30). Do not change AI00's atlas contract. Detailed anime-style dialogue portraits are a different presentation scale and are owned by AI00/AI04.
- Illustrations are static. Walk uses four directions × four frames; tool actions use 3–4 frames when AI00 delivers them. No simulated animation in PNG. Trees, water, fog, rain, wind and lights are bounded code-driven presentation; no new collision or save state.
- Cinematic uses three separate native-size static illustrations, runtime caravan/traveller overlay and cancellable transitions. No baked text or UI, no existing game artwork copied. V7.8 review must compare actual game scale, palette, silhouette, visibility, reduced-motion and EN/VI dialogue readability. Concept references are not screenshots or playable maps.

## V7.2+ · Original 16-bit Bright Cozy production rules (owner update)

These rules govern **new** illustrations and production assets across branches.
Genre references: cozy top-down farming RPGs; create PixelFantasy's own motifs,
silhouettes, composition and UI. Do not trace or reproduce another game's sprites,
maps, music, characters or exact interface.

- Pure 2D, 16-bit-inspired pixel art: top-down three-quarter camera, 16×16 world
  tiles, nearest filtering and integer display scaling. Character visible silhouette
  approximately 16×32 with readable head/face, short limbs and clear tools. Preserve
  the current 32×32 cell and foot pivot (16,30) until AI00/AI02 explicitly coordinate
  a migration; silhouette dimensions are not atlas dimensions.
- Warm, saturated greens, earth browns and sunny gold. Keep the existing approved
  world and UI palettes. Seasonal accent ramps: spring fresh leaf and blossom;
  summer emerald and honey sunlight; autumn copper and terra cotta; winter frost
  and warm indoor wood. Avoid globally tinting text or semantic status colors.
- Detailed anime-inspired NPC dialogue portraits are separate from the small
  gameplay sprite. Keep original character canon and silhouette; no baked text.
- Static artwork has no animation. For new walk art deliver four cardinal
  directions with at least four distinct frames each; for each supported tool
  swing deliver 3–4 distinct frames, preserving pivots and overlays. Existing
  diagonal runtime support stays intact. Document frame order/timing; only code
  plays frames. Water flow, small tree sway, light and weather may use shaders
  or code, rather than painting repeated full-screen imagery.
- UI: native 16×16 icons or exact nearest 32×32 variants; keep touch targets
  larger than art cells (typically 26–32 logical px). Fixed nine-slice margins,
  wood/moss/sky panels, gold focus, live bilingual text. UI animation only changes
  presentation; focus, click targets and gameplay lock are not owned by animation.
  Respect reduced motion with immediate/still states.
- Reference illustrations must be shown directly to the owner during generation.
  Keep references separate from runtime sprites. Record pixel geometry, frames,
  palette, source/license and runtime binding in the asset manifest.

AI01 implementation: the seasonal HUD seal is a 64×64 atlas of 16 frames,
spring/summer/autumn/winter rows, frame 0–3 columns, 150 ms per frame once when
season changes; reduced motion selects frame 0. A one-pixel seasonal trim accent
uses the same palette, with no changes to game calendar or camera. Character,
NPC portrait, world and weather implementation remain owned by their respective AI.
