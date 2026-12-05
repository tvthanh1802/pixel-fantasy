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
