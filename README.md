# PixelFantasy

Game nhập vai sinh tồn đời sống fantasy 2D, góc nhìn top-down, đồ họa pixel art. **v0.1.0-dev** là candidate Week 01 Foundation Prototype. Windows export đang BLOCKED vì thiếu templates .NET x64. Public Demo dự kiến 29/07/2027.

Prototype hiện có bản đồ cỏ, đường và hồ 40×22 ô, Player di chuyển tám hướng, collision môi trường và nút debug đổi World/TestWorld. GameManager và SceneManager là hai Autoload. World sở hữu Player, TileMapLayer và vật thể. Player đọc Input Map và di chuyển bằng physics.

| Thư mục | Nội dung |
| --- | --- |
| `scenes/` | Main, Player, World và vật thể môi trường |
| `scripts/` | Core, Player, World và UI |
| `assets/`, `resources/` | Sprite, atlas và TileSet |
| `tests/`, `docs/` | Năm bộ test và tài liệu |
| `builds/` | Đầu ra export cục bộ, được Git ignore |

## Chạy và kiểm thử

Dùng Godot 4.7.2 .NET, SDK 10.0.401 và target desktop `net8.0`. Chạy `dotnet build`, mở `project.godot` và nhấn F5. Di chuyển với WASD hoặc phím mũi tên. Nhấp nút debug để đổi qua lại giữa World và TestWorld.

- Build, import, chạy đủ 110 test và Windows export. [Build & Export Guide](docs/BUILD_AND_EXPORT.md)
- Kiến trúc, quy chuẩn và lịch sử. [TDD](docs/TDD.md) · [Coding Standards](docs/CODING_STANDARDS.md) · [Changelog](docs/CHANGELOG.md)
- Audit Week 01 và chi tiết từng test. [Weekly Review](docs/reviews/WEEK_01_REVIEW.md) · [Test Report](docs/reviews/WEEK_01_TEST_REPORT.md) · [Tiến độ](docs/PROJECT_PROGRESS.md)

## Checklist F5

1. Mở World bằng F5. Xác nhận spawn, map và sprite rõ nét.
2. Thử WASD, phím mũi tên, hướng chéo và dừng khi thả phím.
3. Đi vào gốc cây, đá, nước và map boundary. Đi vòng qua vật cản.
4. Nhấp Go to Test World và Return to World ít nhất 5 vòng. Xác nhận mỗi lần quay về có một Player ở marker và mỗi manager chỉ có một instance trong Remote.
5. Kiểm tra Debugger. Đổi scene và pause/resume cũng được kiểm tra trong các suite tự động.

## Roadmap

Week 02 dự kiến tập trung vào animation idle/walk, hướng sprite và Camera2D follow có giới hạn. Art hiện dùng placeholder. F5, standalone Windows và art direction chính thức còn chờ xác nhận.

## Thiết kế Day 008

[World Bible v4.1](docs/design/WORLD_BIBLE.md) · [GDD v1.2](docs/design/GDD.md) · [The First Flow](docs/design/VERTICAL_SLICE.md) · [Art Direction](docs/art/ART_DIRECTION.md) · [Roadmap](docs/ROADMAP.md)
