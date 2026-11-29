# Week 01 Review · Foundation Prototype

Phiên bản candidate `v0.1.0-dev` · 2026-11-29. **Milestone BLOCKED** ở Windows export. F5, standalone và review của người dùng còn chờ nghiệm thu.

## Mục tiêu và kết quả

Week 01 đặt nền tảng project, kiến trúc, bootstrap, chuyển scene, movement và prototype bản đồ. Day 007 review source, chạy lại baseline, kiểm tra ổn định và chuẩn bị Windows x64. Tính năng đã triển khai và kiểm tra tự động gồm Main → World, hai Autoload, chuyển World/TestWorld, movement tám hướng, pause/resume, spawn, tilemap và collision với môi trường.

## Audit PF-001–PF-040

| Task | Phạm vi | Trạng thái | Bằng chứng |
| --- | --- | --- | --- |
| PF-001 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-002 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-003 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-004 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-005 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-006 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-007 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-008 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-009 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-010 | Day 001 | NOT RUN | Thiếu mô tả và tiêu chí gốc cho ID này |
| PF-011 | Cấu trúc module | PASS | Assets, scenes, scripts, resources và tests trong Git |
| PF-012 | Namespace và quy chuẩn | PASS | Đối chiếu script, editorconfig và CODING_STANDARDS |
| PF-013 | Thiết kế kiến trúc | PASS | TDD và các dependency trong source |
| PF-014 | Bootstrap ban đầu | PASS | Main Scene, UID và smoke từ startup |
| PF-015 | Build và tài liệu | PASS | Checkpoint 18c9ef8, build và smoke Day 007 |
| PF-016 | GameInfo | PASS | TC-014, 035, 060, 090, 110 |
| PF-017 | Game state | PASS | TC-001–010 |
| PF-018 | GameManager | PASS | TC-001–013 |
| PF-019 | Autoload và bootstrap | PASS | TC-013, 015, 091–094 |
| PF-020 | Kiểm thử GameManager | PASS | 15/15 hồi quy |
| PF-021 | SceneManager | PASS | TC-016, 017, 029–030 |
| PF-022 | World và TestWorld | PASS | TC-018–020 |
| PF-023 | Scene transition | PASS | TC-019–028, 032–034 |
| PF-024 | Tích hợp bootstrap | PASS | TC-018, 031, 094 |
| PF-025 | Kiểm thử SceneManager | PASS | 20/20 hồi quy |
| PF-026 | Input Map | PASS | TC-036–038 |
| PF-027 | Player Scene | PASS | TC-039–041 |
| PF-028 | PlayerController | PASS | TC-042–053 |
| PF-029 | World spawn | PASS | TC-054–059 |
| PF-030 | Kiểm thử Player | PASS | 25/25 hồi quy |
| PF-031 | Atlas và art prototype | PASS | TC-061–063, 070–072 |
| PF-032 | TileMapLayer | PASS | TC-064–069 |
| PF-033 | Môi trường và collision | PASS | TC-073–083 |
| PF-034 | World integration | PASS | TC-074, 084–089 |
| PF-035 | Kiểm thử Prototype World | PASS | 30/30 hồi quy |
| PF-036 | Review kiến trúc và source | PASS | Review Core, Player, World và test lifecycle |
| PF-037 | Ổn định và cleanup | PASS | Smoke và 20 transition, không crash hoặc tích lũy node |
| PF-038 | Full regression và tích hợp | PASS | 110/110, năm suite exit 0 |
| PF-039 | Windows export | BLOCKED | Preset được đọc, export exit 1 do thiếu template x64 .NET |
| PF-040 | Tài liệu và milestone | PASS | Review, Test Report, Build Guide và kế hoạch Week 02 |

Tổng **40 task**, 29 PASS kỹ thuật, 1 BLOCKED, 10 NOT RUN và 0 FAIL. Commit Day 001 `31954c9` xác nhận project Godot C#, solution, Git và bootstrap đầu tiên. SDK, editor executable, remote tracking và build hiện tại đã được xác minh. Các bằng chứng này chưa đủ để gán từng mã PF-001–PF-010. Checkpoint Day 002–006 lần lượt là `18c9ef8`, `64ba2c3`, `0943f6a`, `8c23474`, `3823ed7`.

## Kiến trúc và chất lượng code

`GameInfo` là nguồn phiên bản trong code. Main điều phối bootstrap. GameManager giữ trạng thái phiên và pause, SceneManager đọc trạng thái đó một chiều để điều phối chuyển scene. SceneManager đăng ký và tháo event SceneTree theo vòng đời. World sở hữu Player và môi trường. Player chỉ đọc Input Map và chạy physics. Không phát hiện vòng phụ thuộc, Autoload thừa, instance mồ côi hoặc log mỗi frame trong luồng đã kiểm tra.

Tài nguyên được đối chiếu theo đường dẫn trong scene, import metadata và UID. TestWorld và DebugUI có reference runtime, nên được giữ. Không có lỗi gameplay Critical/High tái hiện được trong phạm vi kiểm thử. Day 007 thay đổi version, cấu hình export và test. Không có bản vá gameplay hoặc file bị xóa.

## Build, QA và Windows

Debug và Windows `ExportRelease` đều exit 0 với 0 warning và 0 error ở lần xác minh cuối. Lần đầu ExportRelease báo NU1900 khi sandbox không truy cập được NuGet. Build lại với mạng được cấp quyền đạt mà không thay đổi dependency. 90/90 regression và 20/20 integration đạt. Stability hoàn thành 10 vòng, 20 transition, không tích lũy World/Player và giữ đúng hai manager. Chưa đo FPS hoặc bộ nhớ.

Preset Windows x86_64 hợp lệ để CLI nhận diện. Export executable BLOCKED vì thiếu templates .NET 4.7.2. ZIP kiểm tra resource đã được tạo, chứa scene và asset production và loại trừ tests/docs. ZIP này thiếu executable và DLL, chỉ dùng đối chiếu filter. [Báo cáo test](WEEK_01_TEST_REPORT.md) · [Build & Export Guide](../BUILD_AND_EXPORT.md)

## Issues và nợ kỹ thuật

| Issue | Mức độ | Trạng thái và bằng chứng |
| --- | --- | --- |
| ISSUE-001 | Medium | OPEN. Safe save vẫn báo trong import. 0 resource tracked đổi hash, 0 file tracked read-only trong nhóm resource kiểm tra, các probe ghi/thay file ở project, AppData và Temp của workspace đều đạt. Chưa tìm ra file lỗi. |
| ISSUE-002 | Medium | OPEN. Chưa tìm thấy GDD, ROADMAP, ART_DIRECTION, ASSET_GUIDELINES hoặc hồ sơ PF-001–PF-010. |
| ISSUE-003 | Low | CLOSED. Push Day 002 đã xác nhận. |
| ISSUE-004 | High · export | OPEN. Thiếu templates Windows x64 .NET 4.7.2. Release executable, ZIP phát triển và máy Windows sạch chưa được kiểm chứng. |
| Nợ kỹ thuật | Low | Test harness lặp một số helper về frame, state cleanup và ghi kết quả. Debug UI và art placeholder vẫn dùng trong prototype. |

## Bài học và Week 02

Tách build khỏi import, so hash config sau import và đối chiếu đủ ID thay vì chỉ đọc exit code. Kiểm tra input bằng physics frame, kiểm tra vòng đời qua node thật. Export cần kiểm tra cả resource filter lẫn C# assembly.

Trước khi nghiệm thu Week 01, cài đúng templates, export Release, thử mở lại game từ thư mục đã giải nén, chạy F5 và xác nhận review. Week 02 có thể chuẩn bị sprite hướng, idle/walk, animation đơn giản, Camera2D follow có giới hạn và kiểm tra pixel-perfect. Giữ bộ test hồi quy làm baseline và xác nhận art direction trước khi thay placeholder chính thức.
