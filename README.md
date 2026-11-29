# PixelFantasy

Game nhập vai sinh tồn đời sống fantasy 2D, góc nhìn top-down, đồ họa pixel art. Foundation & Core · Week 01 · Day 004 · v0.0.4-dev. Public Demo dự kiến 29/07/2027.

Mở `project.godot` bằng Godot 4.7.2 .NET trên Windows. Chạy `dotnet build` tại thư mục dự án rồi nhấn F5 trong Godot. Main khởi động phiên và chuyển sang World. Console hiển thị phiên bản `0.0.4-dev` và đường dẫn World khi scene đã sẵn sàng. Dự án desktop target `net8.0`.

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
```

Đặt `$godot` thành đường dẫn executable Godot .NET console. Hai scene kiểm thử chạy lần lượt 15 và 20 case rồi tự thoát với mã 0 nếu tất cả đạt hoặc 1 nếu có lỗi.

## Kiểm thử F5

1. Mở Godot Editor, nhấn F5 và xác nhận nhãn WORLD SCENE.
2. Nhấn Go to Test World và xác nhận nhãn TEST WORLD SCENE cùng nền khác màu.
3. Nhấn Return to World và lặp lại ít nhất 5 vòng.
4. Kiểm tra Debugger và cây Remote. Cần có một GameManager, một SceneManager và không có lỗi runtime.
5. Đối chiếu log Changing scene và Scene loaded cho từng lần chuyển.
