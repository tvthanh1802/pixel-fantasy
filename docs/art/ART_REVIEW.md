# Art Review · Day 009

## Mục tiêu

Chốt ngôn ngữ hình ảnh và kiểm tra asset nền trước khi bắt đầu sản xuất sprite/tile. Đây là review định hướng, không phải nghiệm thu art production.

## Quan sát concept

### Greenhaven

- Cảm giác khu dân cư ấm, thân thiện và có hoạt động sống.
- Mái ngói terracotta, lối đất, vườn nhỏ, cây lớn và mặt nước là các motif phù hợp.
- Khi chuyển thành pixel art cần giản lược chi tiết, ưu tiên silhouette mái nhà, cây, bờ nước và đường đi.

### Greenwood

- Không gian tự nhiên sâu hơn Greenhaven.
- Cây cổ thụ, rễ, đá cổ, nấm và dấu Aether tạo điểm khám phá.
- Aether turquoise nên là accent nhỏ; không làm toàn bộ rừng phát sáng.

### Wanderer

- Concept A là lựa chọn thử nghiệm dễ đọc: áo xanh rêu, khăn đất nung, túi da.
- Chưa có phê duyệt cuối; không thay sprite runtime hoặc thiết kế canon.

## Phân loại ảnh tham chiếu

Ba ảnh trong `references/` là tranh concept minh họa do AI tạo, không phải pixel art đúng grid. Dùng để tham khảo composition, palette và silhouette. Không cắt trực tiếp các nhân vật/props từ ảnh concept để đưa vào game.

## Audit hiện trạng

- Tile atlas: 96×16, 6 cell 16×16; phù hợp placeholder nhưng thiếu terrain transitions và bộ village.
- Environment: tree 32×48, bush 16×16, rock 16×16; đều là placeholder đơn giản.
- Player placeholder: 16×24; không đủ làm chuẩn nhân vật production.
- Không có asset production nào được phê duyệt.

## Mẫu pixel art Day 009

- `greenhaven_sample_atlas.png`: sáu mẫu 16×16 cho cỏ, cỏ hoa, đất, đá, nước và rêu Aether; 96×16, 22 màu.
- `flower_clump_sample.png`: props hoa 16×16, alpha trong suốt thật, 11 màu.
- Đây là mẫu raster pixel-grid tự tạo để duyệt palette, độ đọc và mức chi tiết. Chưa được coi là production art hoặc đưa vào gameplay.
- Xem ở 1×/2× và trên nền preview; cần người dùng duyệt trước khi mở rộng thành bộ asset.

## Preview cô lập

Mở `scenes/art/nature_village_preview.tscn` và nhấn F6 trong Godot Editor. Scene là static blockout để xem tương quan cỏ, đường, nhà, cây, bụi, đá và tile atlas. Scene không dùng Player, World, physics hoặc collision; không thay main scene.

## Tiêu chí người dùng duyệt

- Pixel edges sắc ở 1× và 2×, không có blur/anti-alias.
- Greenhaven ấm và có cảm giác làng cư trú; Greenwood hoang dã hơn.
- Tile 16×16 vẫn đọc được khi lặp; path/water/grass không dính thành một mảng.
- Props không che đường đi hoặc silhouette nhân vật.
- Palette đủ phân biệt vật liệu, Aether không lấn át cảnh.

**Trạng thái:** chờ xem preview và duyệt hướng art. Không đánh dấu production art PASS chỉ từ concept.
