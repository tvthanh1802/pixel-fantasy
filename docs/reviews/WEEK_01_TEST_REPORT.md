# Week 01 Test Report

Phiên bản `0.1.0-dev` · Windows · Godot 4.7.2 .NET · .NET SDK 10.0.401.

| Suite | Test | PASS | FAIL | BLOCKED | NOT RUN | Exit |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| GameManager | 15 | 15 | 0 | 0 | 0 | 0 |
| SceneManager | 20 | 20 | 0 | 0 | 0 | 0 |
| PlayerController | 25 | 25 | 0 | 0 | 0 | 0 |
| PrototypeWorld | 30 | 30 | 0 | 0 | 0 | 0 |
| Week01Integration | 20 | 20 | 0 | 0 | 0 | 0 |
| Tổng | 110 | 110 | 0 | 0 | 0 | |

Runner in từng ID và thoát 0. Lệnh kiểm chứng đối chiếu đủ ID theo suite và giới hạn số frame để tránh chạy vô hạn. Smoke từ Main thoát 0. Stability run tích hợp movement, collision, pause/resume và 10 vòng World → TestWorld → World (20 lần đổi scene). Kiểm tra identity và số lượng node thực tế qua từng vòng. Kiểm thử này chưa đo memory leak, tốc độ đồ họa hoặc thời gian khung hình.

| ID | Hành vi | Kết quả |
| --- | --- | --- |
| TC-001 | Khởi tạo GameManager | PASS |
| TC-002 | Start chuyển sang Playing | PASS |
| TC-003 | Pause đồng bộ SceneTree | PASS |
| TC-004 | Resume bỏ pause | PASS |
| TC-005 | Từ chối pause khi Initializing | PASS |
| TC-006 | Từ chối resume khi Initializing | PASS |
| TC-007 | Start lặp giữ trạng thái | PASS |
| TC-008 | Pause lặp không phát event | PASS |
| TC-009 | Resume lặp không phát event | PASS |
| TC-010 | Event đúng cặp previous/current | PASS |
| TC-011 | Subscriber thấy pause đã đồng bộ | PASS |
| TC-012 | Xử lý khi cây pause | PASS |
| TC-013 | Duy nhất một GameManager | PASS |
| TC-014 | Phiên bản GameInfo | PASS |
| TC-015 | Main bootstrap sang World | PASS |
| TC-016 | SceneManager từ Autoload | PASS |
| TC-017 | Duy nhất một SceneManager | PASS |
| TC-018 | Bootstrap dựng World và marker | PASS |
| TC-019 | World sang TestWorld | PASS |
| TC-020 | TestWorld về World | PASS |
| TC-021 | CurrentScenePath phản ánh scene thật | PASS |
| TC-022 | Đường dẫn rỗng | PASS |
| TC-023 | Scene thiếu | PASS |
| TC-024 | Resource sai kiểu | PASS |
| TC-025 | Cùng scene không reload | PASS |
| TC-026 | Đồng thời hoặc lồng bị từ chối | PASS |
| TC-027 | Pause chặn chuyển scene | PASS |
| TC-028 | Resume cho chuyển scene | PASS |
| TC-029 | Giữ GameManager instance | PASS |
| TC-030 | Giữ SceneManager instance | PASS |
| TC-031 | Giữ Playing | PASS |
| TC-032 | SceneChanged phát khi đích ready | PASS |
| TC-033 | Xóa cờ transition cả khi thất bại | PASS |
| TC-034 | Scene cũ được giải phóng | PASS |
| TC-035 | Phiên bản GameInfo | PASS |
| TC-036 | Bốn movement action | PASS |
| TC-037 | Mapping WASD vật lý trong Input Map | PASS |
| TC-038 | Mapping phím mũi tên | PASS |
| TC-039 | Instantiate Player Scene | PASS |
| TC-040 | CharacterBody2D Floating | PASS |
| TC-041 | Sprite và collision | PASS |
| TC-042 | Displacement lên | PASS |
| TC-043 | Displacement xuống | PASS |
| TC-044 | Displacement trái | PASS |
| TC-045 | Displacement phải | PASS |
| TC-046 | Displacement chéo | PASS |
| TC-047 | Tốc độ chéo bằng tốc độ thẳng | PASS |
| TC-048 | Dừng khi thả phím | PASS |
| TC-049 | Cập nhật facing | PASS |
| TC-050 | Giữ facing khi đứng yên | PASS |
| TC-051 | Tốc độ chỉnh được, bỏ qua giá trị sai | PASS |
| TC-052 | Player đứng yên khi pause | PASS |
| TC-053 | Resume theo input hiện tại | PASS |
| TC-054 | Spawn trùng marker | PASS |
| TC-055 | Một Player dưới Entities | PASS |
| TC-056 | Giải phóng Player khi đổi scene | PASS |
| TC-057 | Tạo Player mới khi quay lại | PASS |
| TC-058 | Giữ hai manager | PASS |
| TC-059 | Bootstrap World có Player | PASS |
| TC-060 | Phiên bản GameInfo | PASS |
| TC-061 | Texture atlas tải được | PASS |
| TC-062 | TileSet hợp lệ | PASS |
| TC-063 | Tile 16×16 | PASS |
| TC-064 | Ground và Nearest | PASS |
| TC-065 | GroundDetails có ô | PASS |
| TC-066 | Water có physics | PASS |
| TC-067 | 880 ô nền hợp lệ | PASS |
| TC-068 | Có đường đất | PASS |
| TC-069 | Có vùng hồ | PASS |
| TC-070 | Tree scene tải được | PASS |
| TC-071 | Rock scene tải được | PASS |
| TC-072 | Bush scene tải được | PASS |
| TC-073 | Đúng số vật thể | PASS |
| TC-074 | Spawn trên vùng đi được | PASS |
| TC-075 | Collider spawn không overlap | PASS |
| TC-076 | Cây chặn Player | PASS |
| TC-077 | Đá chặn Player | PASS |
| TC-078 | Nước chặn Player | PASS |
| TC-079 | Bốn biên chặn Player | PASS |
| TC-080 | Đi tự do trên cỏ | PASS |
| TC-081 | Đi vòng qua cây | PASS |
| TC-082 | Pause dừng Player | PASS |
| TC-083 | Resume cho di chuyển | PASS |
| TC-084 | World sang TestWorld | PASS |
| TC-085 | World cũ và môi trường bị giải phóng | PASS |
| TC-086 | Quay lại nạp đúng bản đồ | PASS |
| TC-087 | Đúng một Player mới tại spawn | PASS |
| TC-088 | Không tích lũy vật thể | PASS |
| TC-089 | Giữ hai manager và Playing | PASS |
| TC-090 | Phiên bản GameInfo | PASS |
| TC-091 | Main bootstrap chuyển GameManager đúng một lần | PASS |
| TC-092 | Một GameManager dưới root | PASS |
| TC-093 | Một SceneManager dưới root | PASS |
| TC-094 | Startup hoàn tất tới World | PASS |
| TC-095 | World có map, nước, vật thể và sprite | PASS |
| TC-096 | Player ready tại marker | PASS |
| TC-097 | Physics tiến 16 px trên World | PASS |
| TC-098 | Physics va chạm thân cây | PASS |
| TC-099 | Physics chặn ở biên trái | PASS |
| TC-100 | Pause giữ nguyên vị trí | PASS |
| TC-101 | Resume tiếp tục di chuyển | PASS |
| TC-102 | Nút World sang TestWorld, giải phóng Player | PASS |
| TC-103 | Nút TestWorld về World và spawn lại | PASS |
| TC-104 | 10 vòng, cờ transition trở về false | PASS |
| TC-105 | Không tích lũy World, TestWorld, Player | PASS |
| TC-106 | Identity và số lượng hai manager ổn định | PASS |
| TC-107 | Chỉ ba chuyển trạng thái dự kiến | PASS |
| TC-108 | Dọn toàn bộ action mô phỏng và pause | PASS |
| TC-109 | Scene production không có runner hoặc test node | PASS |
| TC-110 | Phiên bản 0.1.0-dev | PASS |

## Kiểm thử thủ công và export

- F5, bàn phím vật lý và đánh giá pixel art · NOT RUN. Thực hiện checklist trong [README](../../README.md).
- Export Windows `--export-release` · BLOCKED, exit 1. Thiếu hai template Windows x64 .NET 4.7.2. Không có EXE.
- Chạy EXE, kiểm tra trên máy sạch và kiểm thử ZIP standalone · NOT RUN.
- Kiểm tra lệnh, build và pipeline export trong [Build & Export Guide](../BUILD_AND_EXPORT.md).
