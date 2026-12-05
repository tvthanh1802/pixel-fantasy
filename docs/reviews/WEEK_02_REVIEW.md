# Week 02 · Visual Foundation · v0.2.0-dev

Ngày 05/12/2026. Base: `2959f68` (Day 008). Trạng thái: **technical candidate**, chờ nghiệm thu art và standalone trên máy Windows.

| Ngày | Kết quả | Evidence |
|---|---|---|
| 008 | Đã có trong base | World Bible v4.1, GDD v1.2, The First Flow |
| 009 | Có concept và quy chuẩn | [Art Direction](../art/ART_DIRECTION.md), ảnh tham chiếu, Wanderer A prototype |
| 010 | PASS kỹ thuật | 16 frame idle, atlas có alpha và anchor chân |
| 011 | PASS kỹ thuật | 16 frame walk, bốn hướng, 8 fps; gait prototype |
| 012 | PASS kỹ thuật | Animation từ tốc độ thực, hướng nhìn, pause/resume |
| 013 | PASS kỹ thuật | Camera 2×, giới hạn (0,0)-(640,352), Art Playground đổi scene |
| 014 | Candidate | 131/131 test và build Debug/ExportRelease; visual quality/standalone còn chờ |

## Kiểm thử

Môi trường Linux, Godot 4.7.2 .NET, SDK 10.0.401, target net8.0 (DOTNET_ROLL_FORWARD=LatestMajor cho host). Đã tải đúng engine .NET và SDK, không sửa project target. Chạy tuần tự build, import, smoke, 6 suite và build ExportRelease Windows. Lần cuối build 0 warning, 0 error. Import exit 0, không tái hiện Safe save failed ở phiên Linux này.

| Suite | ID | PASS | Exit code |
|---|---|---:|---:|
| GameManager | TC-001–015 | 15 | 0 |
| SceneManager | TC-016–035 | 20 | 0 |
| PlayerController | TC-036–060 | 25 | 0 |
| PrototypeWorld | TC-061–090 | 30 | 0 |
| Week01Integration | TC-091–110 | 20 | 0 |
| Week02Visual | TC-111–131 | 21 | 0 |
| Tổng | TC-001–131 | **131** | **0 ở mọi suite** |

Smoke: bootstrap, GameManager Playing, World load, exit 0. Không có ERROR trong log smoke hoặc sáu suite cuối. Build ExportRelease Windows exit 0, 0 warning/error. Hai assertion kiểm tra sprite cũ được cập nhật cho AnimatedSprite2D; các assertion phiên bản được nâng lên 0.2.0-dev, các điều kiện physics còn lại giữ nguyên.

TC-111–112 asset, kích thước/alpha/loop/fps; TC-113–118 mapping hướng; TC-119–121 idle spawn, camera và bounds; TC-122–128 walk/idle, frame tiến, diagonal và pause/resume; TC-129 hai góc giới hạn camera; TC-130–131 vòng đời camera qua Playground và trở lại.

## Windows export

Lần đầu export exit 1 do thiếu template. Đã tải gói Godot 4.7.2 .NET chính thức và cài đúng hai template Windows x64. Export lại exit 0, không ERROR/WARNING. Có EXE PE32+ x86-64, PCK và thư mục runtime .NET. Kiểm tra DLL game không chứa các tên class test. ZIP 189 file, kiểm tra toàn vẹn PASS, 73.553.720 byte.

SHA-256: `a82647cdb171a914985febfebba3bf721cdb1fbf217d9a9dcbe26ba61a8b3dc6`. Bản đóng gói không commit lên repo. Standalone chạy thật trên Windows vẫn NOT RUN.

## Nghiệm thu thủ công

- [ ] F5 Windows: nhân vật không trượt chân bất thường, idle không rung, các hướng không bị nhảy.
- [ ] Camera và UI: WASD/mũi tên, di chuyển chéo, bốn biên, đổi World/TestWorld/Art Playground.
- [ ] Art: so concept với silhouette runtime và màu sắc ở đúng hiển thị, đánh giá ánh sáng trên màn hình thật. Không chấm PASS mỹ thuật chỉ vì test headless đạt. Phiên này không mở được display X11 để chụp gameplay.
- [ ] Xác nhận standalone Windows hoạt động độc lập editor.

## Phần chưa làm / vấn đề

Art Playground là bản đồ kiểm thử Week 01 được chiếu sáng lại, chưa phải Greenhaven production; sprite Wanderer cũng là prototype. Công cụ tạo ảnh mới hết lượt; ba concept sẵn có đã được lưu trong docs, không giả làm texture game. ISSUE-001 Safe save không tái hiện Linux, còn cần xác nhận Windows. ISSUE-002 GDD/canon hiện có nhưng hồ sơ Day001 thiếu. ISSUE-004 đã gỡ blocker template trong môi trường này; cài template trên máy developer nếu cần và nghiệm thu standalone.

Week 03 sẽ ưu tiên tương tác thế giới theo The First Flow: đối tượng tương tác, tài nguyên gỗ/đá và mô hình inventory tối thiểu, không mở rộng land/combat ngoài scope.
