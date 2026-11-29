# PixelFantasy

Game nhập vai sinh tồn đời sống fantasy 2D, góc nhìn top-down, đồ họa pixel art. Foundation & Core · Week 01 · Day 003 · v0.0.3-dev. Public Demo dự kiến 29/07/2027.

Mở `project.godot` bằng Godot 4.7.2 .NET trên Windows. Chạy `dotnet build` tại thư mục dự án rồi nhấn F5 trong Godot. Console hiển thị năm dòng bootstrap, gồm phiên bản `0.0.3-dev` và chuyển đổi `Initializing -> Playing`. Dự án desktop target `net8.0`.

- [Thiết kế kỹ thuật](docs/TDD.md)
- [Quy chuẩn lập trình](docs/CODING_STANDARDS.md)
- [Lịch sử thay đổi](docs/CHANGELOG.md)
- [Tiến độ](docs/PROJECT_PROGRESS.md)

## Kiểm thử GameManager

Sau khi build, chạy Godot .NET console từ thư mục dự án.

```powershell
& $godot --headless --path . --quit-after 5
& $godot --headless --path . res://tests/game_manager_test.tscn
```

Đặt `$godot` thành đường dẫn executable Godot .NET console. Scene kiểm thử chạy 15 case rồi tự thoát với mã 0 nếu tất cả đạt hoặc 1 nếu có lỗi.
