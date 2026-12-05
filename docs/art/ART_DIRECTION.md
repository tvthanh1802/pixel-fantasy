# Art Direction · Day 009

## Direction đã chốt

**Cozy Fantasy × Magical Wilderness** là ngôn ngữ hình ảnh của PixelFantasy. Greenhaven mang cảm giác ấm áp, có người sinh sống: mái ngói đất nung, vườn nhỏ, lối đi, ánh đèn và mặt nước. Greenwood sâu hơn và hoang dã hơn: cây cổ thụ, tán lá dày, dấu vết Aether và tàn tích được thiên nhiên bao phủ.

**Medium: pure 2D pixel art.** Không chuyển sang 3D hoặc HD-2D. Có thể thử ánh sáng 2D của Godot nếu cạnh pixel, palette và độ đọc ở độ phân giải gốc vẫn được giữ nguyên; hiệu ứng không được làm nhòe sprite.

## Khung kỹ thuật

- Logical viewport: 640×360; giữ integer scaling.
- Tile nền: 16×16 px.
- Nhân vật và props: canvas theo bội số 16; kích thước từng asset phải được ghi trong manifest.
- Texture filtering: Nearest; không mipmap cho pixel-art sprite/tile.
- Mọi vị trí và anchor quan trọng phải bám pixel grid; không scale lẻ hoặc đặt sub-pixel.
- Collision là dữ liệu engine riêng, không vẽ hoặc suy ra collision từ concept art.

## Ngôn ngữ từng khu vực

### Greenhaven

- Palette ấm: xanh cỏ, nâu đất, kem gỗ/đá và terracotta.
- Hình khối thấp, thân thiện, silhouette mái nhà và hàng rào rõ.
- Cây, bụi hoa, luống vườn và hồ nước tạo cảm giác có người chăm sóc.

### Greenwood

- Xanh lá sâu hơn Greenhaven, nhiều lớp tán cây và vùng tối.
- Aether turquoise/ngọc lam chỉ là điểm nhấn nhỏ, không phủ toàn cảnh.
- Đá cổ, nấm, rễ cây và dòng nước tạo dấu hiệu khám phá.

### Wanderer

- Concept A (áo xanh rêu, khăn đất nung, túi da) là hướng prototype để kiểm tra silhouette và palette.
- Chưa phải thiết kế nhân vật chính thức; không tự động thay sprite runtime hoặc canon.

## Concept references

- [Greenhaven](references/greenhaven_day.jpg): bố cục làng, mái ngói, vườn và nước.
- [Greenwood](references/greenwood.jpg): chiều sâu rừng, tàn tích và Aether.
- [Wanderer A/B/C](references/character_concepts.jpg): so sánh silhouette và màu trang phục.

Các ảnh trên là concept minh họa, chưa phải pixel-art production asset. Dùng để tham khảo bố cục, màu và hình khối; không nhập trực tiếp vào SpriteFrames hoặc TileSet.

## Gate trước khi sản xuất asset

1. Duyệt một mẫu 16×16 tile ở kích thước gốc và khi lặp 3×3.
2. Duyệt một props sprite ở tỷ lệ 1× và 2×.
3. Duyệt palette và silhouette trên nền gameplay.
4. Kiểm tra alpha, kích thước, palette, seam, anchor và provenance.
5. Chỉ chuyển asset sang trạng thái production sau khi có kiểm tra kỹ thuật và người dùng duyệt.
