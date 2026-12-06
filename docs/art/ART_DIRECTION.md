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

## V7.5 — Bright Cozy 16-bit (owner art directive)
- Original pure 2D, top-down with slight tilt; 16×16 tiles. Typical visible character body approximately 16×32, chibi large head and readable silhouette, not realistically proportioned. Keep existing 32×32 atlas cell and (16,30) foot pivot contract until coordinated migration.
- Warm saturated seasonal palette: green foliage, earthy browns, golden light; honor the locked Bright Cozy world palette. Use restrained Aether accents. No wholesale shader blur or photographic treatment. Seasonal colors and weather may be applied by the owning presentation system.
- Dialogue portraits are distinct from gameplay sprites: more detailed anime-inspired faces, distinctive clothing and character identity, consistent head scale across expressions. Portrait-only skin/hair ramps are permitted; do not use them to modify the locked world sprite palette.
- Art is static. For actual motion, provide real sprite-sheet poses (four directions × four walk frames, three or four tool action frames) and play through code. Trees sway and water flows through presentation code; static images alone are not animation. No change to existing AI00 frame/pivot contract.
- Every newly presented artwork should appear visually in the project conversation. Keep reference mockups clearly separate from playable scene/collision assets.
