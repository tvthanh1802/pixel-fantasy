# PixelFantasy

Game nhập vai sinh tồn đời sống fantasy 2D, góc nhìn top-down, đồ họa pixel art. Foundation & Core · Week 01 · Day 006 · v0.0.6-dev. Public Demo dự kiến 29/07/2027.

Mở `project.godot` bằng Godot 4.7.2 .NET trên Windows. Chạy `dotnet build` tại thư mục dự án rồi nhấn F5 trong Godot. Main khởi động phiên và chuyển sang World. Console hiển thị phiên bản `0.0.6-dev` và đường dẫn World khi scene đã sẵn sàng. Dự án desktop target `net8.0`.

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
& $godot --headless --path . res://tests/prototype_world_test.tscn
```

Đặt `$godot` thành đường dẫn executable Godot .NET console. Bốn scene kiểm thử chạy lần lượt 15, 20, 25 và 30 case rồi tự thoát với mã 0 nếu tất cả đạt hoặc 1 nếu có lỗi.

## Kiểm thử F5

1. Mở Godot .NET Editor, nhấn F5 và xác nhận World có cỏ, đường đất, hồ, cây, đá và bụi cây. Kiểm tra sprite rõ nét.
2. Xác nhận Player hiện ở điểm spawn. Thử WASD, phím mũi tên và phím chéo.
3. Đi vào gốc cây, đá, hồ và các cạnh bản đồ. Kiểm tra Player dừng ở vật cản và có thể đi vòng.
4. Nhấp Go to Test World rồi Return to World. Kiểm tra đúng một Player tại marker và bản đồ hiển thị đầy đủ.
5. Kiểm tra Debugger và cây Remote. GameManager và SceneManager mỗi loại có một instance.
