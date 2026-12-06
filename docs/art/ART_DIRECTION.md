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
