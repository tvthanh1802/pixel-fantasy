# Tiến độ dự án

| Mục | Giá trị |
| --- | --- |
| Project | PixelFantasy |
| Phiên bản | v0.0.2-dev |
| Giai đoạn | Foundation & Core |
| Tuần | Week 01 |
| Buổi | Day 002 |
| Cập nhật | 2026-11-29 |

## Đã hoàn thành

- PF-011. Tổ chức thư mục và di chuyển Main Scene, Main.cs cùng UID.
- PF-012. Chuẩn hóa namespace, cấu hình C# và tài liệu quy ước.
- PF-013. Ghi thiết kế Core, Gameplay, Presentation và Data trong TDD.
- PF-014. Kiểm tra bootstrap và log phiên bản.
- PF-015. Build, chạy headless và cập nhật tài liệu Day 002.

## Quyết định kiến trúc

Dùng composition và giữ gameplay theo vòng đời scene. Dữ liệu định nghĩa dự kiến dùng Godot Resources. Khai báo Main Scene bằng đường dẫn dự án và giữ UID ban đầu của scene và script.

## Kết quả kiểm thử

- `dotnet build` với SDK 10.0.401 thành công, 0 warning và 0 error.
- Godot 4.7.2 .NET chạy Main Scene headless, in đủ ba dòng bootstrap và thoát mã 0 khi dùng thư mục dữ liệu trong workspace.

## Vấn đề đã biết và việc còn lại

- Lần import đầu trong sandbox báo lỗi quyền truy cập AppData. Khi dùng thư mục dữ liệu trong workspace, import editor vẫn báo một lỗi `Safe save failed`. Lần chạy game headless sau import thoát sạch.
- Snapshot Day 001 thiếu README và docs. Bổ sung GDD gốc khi có.
- Review các thay đổi Day 002.

## Buổi tiếp theo

Day 003. Xác định quyền sở hữu trạng thái phiên chơi và triển khai GameManager.
