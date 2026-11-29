# PixelFantasy

Game nhập vai sinh tồn đời sống fantasy 2D, góc nhìn top-down, đồ họa pixel art. Foundation & Core · Week 01 · Day 005 · v0.0.5-dev. Public Demo dự kiến 29/07/2027.

Mở `project.godot` bằng Godot 4.7.2 .NET trên Windows. Chạy `dotnet build` tại thư mục dự án rồi nhấn F5 trong Godot. Main khởi động phiên và chuyển sang World. Console hiển thị phiên bản `0.0.5-dev` và đường dẫn World khi scene đã sẵn sàng. Dự án desktop target `net8.0`.

- [Thiết kế kỹ thuật](docs/TDD.md)
- [Quy chuẩn lập trình](docs/CODING_STANDARDS.md)
- [Lịch sử thay đổi](docs/CHANGELOG.md)
- [Tiến độ](docs/PROJECT_PROGRESS.md)

## Kiểm thử headless

Sau khi build, chạy Godot .NET console từ thư mục dự án.

```powershell
& $godot --headless --path . --quit-after 5
& $godot --headless --path . res://tests/game_manager_test.tscn
& $godot --headless --path . res://tests/scene_manager_test.tscn
& $godot --headless --path . res://tests/player_controller_test.tscn
```

Đặt `$godot` thành đường dẫn executable Godot .NET console. Ba scene kiểm thử chạy lần lượt 15, 20 và 25 case rồi tự thoát với mã 0 nếu tất cả đạt hoặc 1 nếu có lỗi.

## Kiểm thử F5

1. Nhấn F5. Xác nhận World mở và Player hiển thị tại PlayerSpawn.
2. Thử W, A, S, D rồi thử bốn phím mũi tên. Giữ W + D, so tốc độ với hướng thẳng và thả phím để kiểm tra Player dừng.
3. Nhấp Go to Test World, xác nhận Player cũ biến mất. Nhấp Return to World và kiểm tra đúng một Player mới ở điểm spawn.
4. Kiểm tra Debugger và cây Remote. GameManager và SceneManager mỗi loại có một instance. Pause/resume được chạy trong bộ test headless.
