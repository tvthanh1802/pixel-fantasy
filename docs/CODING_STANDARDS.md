# Coding Standards

| Thành phần | Quy ước |
| --- | --- |
| Class, method, property, constant | PascalCase |
| Private field | _camelCase |
| Biến cục bộ | camelCase |
| File C# | PascalCase, khớp tên lớp Node |
| Scene và thư mục | snake_case |

Dùng `PixelFantasy` cho mã ở cấp dự án. Các thư mục `scripts/core`, `scripts/player`, `scripts/systems`, `scripts/world` và `scripts/ui` lần lượt dùng `PixelFantasy.Core`, `PixelFantasy.Player`, `PixelFantasy.Systems`, `PixelFantasy.World` và `PixelFantasy.UI`.

- Dùng UTF-8, 4 dấu cách và kiểu dữ liệu tường minh.
- Ưu tiên `private` và `readonly` khi phù hợp. Tuân theo cấu hình nullable của dự án và biểu diễn rõ giá trị có thể thiếu khi bật nullable.
- Dùng `partial` cho lớp Godot Node C# và giữ tên callback theo API Godot.
- Dùng comment để giải thích lý do hoặc logic phức tạp.
- Khi di chuyển script, di chuyển cả file `.cs.uid` và cập nhật đường dẫn tham chiếu.
