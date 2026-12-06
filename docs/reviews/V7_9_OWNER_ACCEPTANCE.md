# V7.9 — Chủ dự án tự nghiệm thu (Windows)

Nhánh feature/v7.9-beta-quality-gate; baseline 6ff0a81. Không tự merge hoặc phát hành. Code bàn giao; trạng thái nghiệm thu do chủ dự án xác nhận, không tự đánh dấu PASS.

## Chuẩn bị
Cài Godot 4.7.2 .NET, SDK .NET tương thích, Python 3.11+, Pillow và export template Mono đúng phiên bản. Mở PowerShell tại repository:
```powershell
git fetch origin
git switch feature/v7.9-beta-quality-gate
git pull --ff-only
py -m pip install Pillow
$godot = "D:\Godot\Godot_v4.7.2-stable_mono_win64_console.exe"
git rev-parse HEAD
py tools/qa_owner.py --godot $godot technical
```
Thay đường dẫn exe thực tế. Dùng working tree sạch; không dùng save đang chơi. Log nằm builds/owner-qa; summary và gate trong builds/qa, builds/qa-release. ZIP nội bộ builds/packages, không upload công khai.

| Mã | Cách kiểm | Kết quả đúng / bằng chứng |
|---|---|---|
| B01 | technical; xem build.log | 0 Warning(s), 0 Error(s); import-2 không ERROR |
| B02 | technical; summary.json | Mọi suite discovered PASS, không engine error; giữ floor baseline |
| B03 | technical; qa_v4_save_soak_test.log | 100 ngày/100 save-load; QA_SAVE_BYTES peak <= 65536 |
| B04 | technical; qa_scene_stress_test.log | 100 chuyển cảnh, scene cũ giải phóng, event đúng một lần, node không tăng bất thường |
| B05 | technical; gate.json | Technical PASS, ZIP PE x64/PCK/runtime/CRC/hash đạt; launch EXE thật, New Game/Continue |
| B06 | migration từng V4–V7 | QA_REAL_SAVE result=PASS; so tiền, túi, rương, ruộng, quest, vùng, rune, Meadow; bản gốc không đổi |
| B07 | render | 4 ảnh đúng kích thước, log FPS/p95/p99/RAM/VRAM/draw calls; không lấy CI software làm GPU thật |
| B08 | play | Chơi chủ động >=120 phút, không crash, save/reopen đúng; log QA_PLAY và QA_PLAY_END |
| B09 | UI matrix | 720p/1080p/1440p/4K, VI/EN, mouse/keyboard/gamepad, reduced motion, contrast; không chồng, cắt chữ hoặc click xuyên |
| B10 | checklist | Mỗi asset có nguồn, quyền sử dụng xác nhận, palette/pivot/visual duyệt; không chấp nhận PENDING |
| B11 | playtest | Người chơi tự trải nghiệm 3–5 giờ, ghi thời điểm, nhận ra nước/Elara, tự chọn bắt đầu ngày mới |

## Save thật (copy, không dùng nguyên bản)
```powershell
py tools/qa_owner.py --godot $godot migration --version V4 --copy "D:\QA\V4-copy.json"
# Lặp lại V5, V6, V7 với bản sao thực sự của mỗi bản.
```
Giữ bản sao ngoài repository. Không gửi file save vào log công khai. Regression schema tổng hợp không thay thế save thật. Nếu migration FAIL, giữ file nguyên và báo phiên bản, mã lỗi; không tăng giới hạn 64 KiB tùy tiện.

## Ảnh đẹp, hiệu năng và accessibility
```powershell
py tools/qa_owner.py --godot $godot render
py tools/qa_owner.py --godot $godot checklist
py tools/qa_owner.py --godot $godot play
```
Render probe chụp Greenhaven theo bốn độ phân giải vào thư mục render/isolated-user-data; mở render.log để thấy path. Chạy trên màn hình hỗ trợ kích thước thật, không kéo ảnh lên 4K bằng phần mềm. Play bật telemetry opt-in (mỗi 5 giây), lưu vào play.log; GPU/driver/CPU/RAM ghi riêng. 60 FPS tương ứng 16,67ms; ghi mean, p95/p99 và các hitch, không chỉ FPS cao nhất. Chơi trên máy đích và ghi cấu hình; không coi VRAM=0 là kết quả hợp lệ nếu driver không hỗ trợ.

Asset-review.csv: từng file, SHA256, gợi ý tài liệu nguồn, quyền và giấy phép xác nhận, palette, pivot, runtime visual, quyết định. Duyệt đủ ảnh thực tế: menu/title, tạo nhân vật nam/nữ, 4 hướng, Greenhaven sáng/đêm, Greenwood, Ancient Mine, Meadow, inventory, hội thoại Elara trước/sau phục hồi, ruộng, combat và mưa. Mỗi ảnh ghi SHA, resolution, scene, input, language. Bright Cozy: pixel sắc nét nearest, hướng sáng trên trái, silhouette rõ, màu theo palette của từng nhóm, pivot chân nhất quán, không chữ dính vào art, không ảnh placeholder. Asset sai giao đúng AI sở hữu, không sửa hàng loạt palette mù quáng.

## Playtest và ký duyệt
Lưu/thoát/nạp trước khôi phục nước, sau khôi phục và sau ngủ; trở lại Greenwood không nhận trùng thưởng. Kiểm tra Greenhaven an toàn, nhà cơ bản không cần boss, Meadow tùy chọn, tiền/nguyên liệu chính xác và lối đi không bị chặn. Ghi session 120 phút chủ động, ảnh và logs; 3–5 giờ là mục tiêu trải nghiệm, chỉ xác nhận khi quan sát. Ký từng B01–B11 với người duyệt, SHA, ngày, evidence path và PASS/FAIL. Không công bố nếu thiếu bằng chứng hoặc chưa có phê duyệt rõ ràng.

## V8 integration re-verification (mandatory; not performed by AI06)
After the project owner integrates all branches, use the integration checkout, not the feature checkout:
```powershell
git fetch origin
git switch integration/v8.0-playable-beta-rc
git pull --ff-only
git rev-parse HEAD
py tools/qa_run.py --plan --integrated
py tools/qa_owner.py --godot $godot technical --integrated
```
One technical invocation runs build with warnings as errors, two imports, asset/architecture/inventory audits, evidence unit tests, every discovered regression suite serially, paired cold-save write/read, Windows package, and gate. The plan prints each suite's exact name and minimum expected PASS count; every row must have 0 FAIL, 0 engine errors and exit=0. New suites require at least one PASS; increase their floor in tools/qa_baseline.json after reviewing actual suite coverage. See builds/qa/plan.json versus summary.json and junit.xml, plus per-suite logs. No fixed V7 suite count is a substitute for actual discovery. For standalone regression: `py tools/qa_run.py --godot $godot --integrated --jobs 1`. Strict mode requires at least 33 PASS for qa_legacy_migration_test (21 legacy + 12 V8 checks) and both AI04 save fields; missing fields fail the migration suite. On feature-only checkout the absence of both fields is reported as pending, never certified.
