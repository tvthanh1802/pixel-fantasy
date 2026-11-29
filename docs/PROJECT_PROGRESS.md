# Tiến độ dự án

| Mục | Giá trị |
| --- | --- |
| Project | PixelFantasy |
| Phiên bản | v0.0.3-dev |
| Giai đoạn | Foundation & Core |
| Tuần | Week 01 |
| Buổi | Day 003 |
| Cập nhật | 2026-11-29 |

## Đã hoàn thành

| Task | Kết quả |
| --- | --- |
| PF-016 · GameInfo | PASS. Tập trung tên và phiên bản, đồng bộ tài liệu. |
| PF-017 · GameState | PASS. Ba trạng thái và ba chuyển đổi hợp lệ. |
| PF-018 · GameManager | PASS. Đồng bộ pause, thông báo có previous và current. |
| PF-019 · Bootstrap | PASS. Một Autoload khởi tạo trước Main Scene. |
| PF-020 · Kiểm thử và tài liệu | PASS. Build, smoke test và 15 test case đạt. |

## Quyết định kiến trúc

GameManager sở hữu trạng thái phiên qua một Autoload. Main khởi động phiên thông qua `StartGame()`. C# event phát sau khi trạng thái và pause của cây đã đồng bộ. Scene kiểm thử riêng dùng Autoload thật và nạp Main Scene sau khi kiểm tra `Initializing`.

## Kiểm thử

- `dotnet build` với SDK 10.0.401, target desktop `net8.0`, 0 warning, 0 error.
- Godot 4.7.2 .NET, `--headless --path . --quit-after 5`. Exit 0, đủ năm dòng bootstrap đúng thứ tự.
- `--headless --path . res://tests/game_manager_test.tscn`. Exit 0, TC-001 đến TC-015 đều PASS.
- F5 trong Godot Editor. NOT RUN.

## Vấn đề đã biết và phần còn lại

- ISSUE-001 còn mở. Lần `--headless --path . --editor --import` chạy chồng với build báo lỗi tạo Autoload và thoát `0xC0000005`. Sau khi build xong, chạy lại với APPDATA trong workspace, import thoát 0, tạo được Autoload và vẫn báo `Safe save failed` ở bước ghi file. Nguyên nhân cụ thể của lỗi ghi chưa xác định.
- ISSUE-002 còn mở. GDD gốc và tài liệu Day 001 còn thiếu.
- ISSUE-003 đã xác nhận. Push Day 002 thành công và tại preflight `main` cùng `origin/main` trỏ đến `18c9ef8`.
- Trong lúc kiểm thử, một scene cũ trỏ tới `res://Main.cs` xuất hiện tại thư mục gốc và cấu hình bị ghi lại. Đã khôi phục cấu hình Main Scene và Autoload, giữ bản scene cũ tại `.godot/day003-legacy-root-main.tscn`.
- Còn review, kiểm thử F5 và xác nhận commit/push Day 003.

## Buổi tiếp theo

Day 004 — Scene Management. Xác định quyền sở hữu yêu cầu đổi scene và cách giữ trạng thái phiên qua các lần chuyển scene.
