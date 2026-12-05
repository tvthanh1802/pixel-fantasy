# Pixel Art Standard · PixelFantasy

**Trạng thái:** tiêu chuẩn kỹ thuật đề xuất cho Day 009; chờ người dùng duyệt mẫu hình ảnh đầu tiên.

## 1. Quy tắc pixel

- Pure 2D pixel art; pixel là đơn vị tạo hình, không phải ảnh minh họa được thu nhỏ bằng nearest.
- Vẽ trực tiếp ở độ phân giải đích hoặc trên lưới nguyên; không dùng anti-aliasing, blur, bilinear filtering hoặc gradient mịn.
- Không dùng sub-pixel placement, scale lẻ, xoay sprite tùy tiện hoặc mipmap trên sprite/tile pixel art.
- Giữ cụm pixel có chủ đích; hạn chế nhiễu hạt và các pixel lẻ không tạo silhouette, chất liệu hoặc ánh sáng.
- Mỗi nhóm asset dùng palette có vai trò rõ: base, shadow, highlight và accent.

## 2. Kích thước và grid

| Loại | Chuẩn |
|---|---|
| Tile nền | 16×16 px |
| Tile atlas | Mỗi cell đúng 16×16 px, tọa độ nguyên |
| Character frame | 32×32 px là chuẩn mục tiêu; asset lớn hơn phải khai báo rõ |
| Props nhỏ | 16×16 hoặc 32×32 px |
| Props cao/lớn | Bội số 16 theo silhouette, không ép crop vào một kích thước |
| Viewport | 640×360 logical pixels |
| Scale | Integer scaling; Nearest filtering |

Pivot của character/props phải theo điểm chạm đất và được ghi trong manifest. Không thay collider để vừa một sprite chưa được duyệt.

## 3. Palette và chất liệu

- Greenhaven: xanh cỏ, xanh lá trung tính, nâu đất, gỗ ấm, kem đá và terracotta.
- Greenwood: xanh lá sâu, xanh rêu, nâu vỏ cây, xám đá; Aether turquoise là accent tiết chế.
- Nước phải có silhouette/edge rõ khi đặt cạnh cỏ và đất.
- Mỗi vật liệu có value range đủ tách biệt ở kích thước gốc; không dựa riêng vào hue để phân biệt.
- Outline, nếu dùng, phải nhất quán theo family asset; không thêm outline đen dày cho mọi vật thể.

## 4. Tile rules

- Tile nền phải lặp được theo chiều cần thiết; kiểm tra patch 3×3 để phát hiện seam và pattern lộ.
- Mép nước, bờ đất, đường đi và chuyển tiếp địa hình cần bộ cạnh/góc đầy đủ trước khi coi là production.
- Không đưa collision vào hình ảnh; TileSet physics/custom data được cấu hình riêng.
- Atlas phải có manifest gồm cell size, số hàng/cột, tên tile, alpha, palette và nguồn.

## 5. Sprite rules

- Silhouette phải đọc được khi xem ở 1×; chi tiết phụ không được lấn silhouette.
- Các frame cùng một animation giữ nguyên canvas, baseline, pivot và tỷ lệ cơ thể.
- Không để tóc, chân, phụ kiện hoặc vũ khí bị crop giữa frame.
- Không để texture bleeding giữa cell; padding/extrusion chỉ thêm khi pipeline import yêu cầu và phải kiểm tra lại ở engine.

## 6. Import và kiểm tra

- Godot: Nearest filtering, không mipmap cho pixel art.
- Asset QA: xác nhận kích thước, alpha thực, palette/color count, frame bounds và file hash.
- Tile QA: xem từng tile ở 1×, atlas đầy đủ và patch lặp 3×3.
- Runtime QA: xem trong viewport 640×360 và ở integer scale 2×; không dùng ảnh concept làm bằng chứng runtime.
- Mọi asset phải có source/provenance, license, mục đích, trạng thái và người duyệt trong [ASSET_MANIFEST](ASSET_MANIFEST.md) và [LICENSE_REGISTRY](../../LICENSE_REGISTRY.md).

## 7. Không đạt

Asset bị đánh dấu BLOCKED nếu sai grid, bị blur/anti-alias, alpha giả, seam lộ, pivot không nhất quán, nguồn không rõ hoặc license không cho phép phát hành thương mại.
