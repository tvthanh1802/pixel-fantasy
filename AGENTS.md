# PixelFantasy

Tra canon tại [World Bible](docs/design/WORLD_BIBLE.md), quy tắc gameplay và scope tại [GDD](docs/design/GDD.md), trải nghiệm cần kiểm chứng tại [The First Flow](docs/design/VERTICAL_SLICE.md). Khi cập nhật nội dung hoặc lập kế hoạch cho slice, dùng skill `pixelfantasy-design` của repo.

## Agent skill routing

- Khi bắt đầu bất kỳ tác vụ game nào, đọc `.agents/skills/router/SKILL.md` và chỉ nạp các skill tối thiểu liên quan.
- Với code Godot, dùng `godot-csharp`; với scene/resource/tilemap/physics/animation, đọc skill engine tương ứng trước khi sửa.
- Với art, tileset, sprite hoặc asset audit, dùng `create-game-assets` cùng skill Godot liên quan; ghi provenance và quyền sử dụng trong registry.
- Trước khi nhận một repo hoặc thay đổi cấu trúc, dùng `godot-project-audit`. Trước khi tuyên bố kiểm thử đạt, dùng `godot-gameplay-testing`. Dữ liệu nội dung dùng `godot-content-pipeline`; bản phát hành dùng `godot-release-pipeline`.
- Skill chỉ là hướng dẫn. Chỉ báo PASS khi lệnh thật đã chạy, exit code và log đã được kiểm tra. Ảnh concept không phải screenshot runtime.

## Project invariants

- Engine: Godot 4.7.2 .NET; C#; .NET SDK 10.0.401; desktop target `net8.0`.
- Art direction: Cozy Fantasy × Magical Wilderness, pure 2D pixel art. Không tự chuyển sang 3D/HD-2D.
- Logical viewport: 640×360; integer scaling; nearest texture filtering; tile grid 16×16.
- Không tự ý thay main scene, renderer, viewport, Input Map, collision, Player movement speed hoặc ownership giữa Core/Player/World.
- Day 009 art work phải ở scene/preview cô lập. Không sửa `scripts/player/PlayerController.cs`, `scripts/world/World.cs`, collision hoặc runtime World trong ngày này.
- Không đưa asset bên thứ ba vào dự án khi chưa có license phù hợp cho phát hành thương mại. Asset chưa rõ nguồn/quyền phải ghi BLOCKED, không suy đoán.
- Không ghi đè thay đổi người dùng. Không commit, push hoặc merge khi chưa được người dùng cho phép; không sửa `main` trực tiếp.

Các thay đổi engine và code tuân theo TDD và [Coding Standards](docs/CODING_STANDARDS.md).
