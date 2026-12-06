# PixelFantasy

**Living Aetheria V7.0.0-alpha — playable demo RC:** merged AI00–AI06 V6 work. Internal candidate only; Windows playtest, visual approval and release certification remain required. See [V7 integration review](docs/reviews/V7_0_INTEGRATION.md).

Game nhập vai sinh tồn đời sống fantasy 2D, góc nhìn top-down, đồ họa pixel art. Bản V6 tích hợp tùy chỉnh nhân vật, quản lý hành trang, combat, cốt truyện Aether, thế giới sống và nhạc thích ứng. Chưa phải public demo; Windows standalone và playtest còn chờ nghiệm thu.

Prototype hiện có bản đồ cỏ, đường và hồ 40×22 ô, Player di chuyển tám hướng, idle/walk tám hướng, camera 2× có giới hạn, collision môi trường và nút debug đổi World/TestWorld/Art Playground. GameManager, SceneManager, SessionInventory, FarmingSession, NpcSession, CombatSession, ProfileSession, PreferenceSession và SaveSession là chín Autoload. World sở hữu Player, TileMapLayer và vật thể. Player đọc Input Map và di chuyển bằng physics.

| Thư mục | Nội dung |
| --- | --- |
| `scenes/` | Main, Player, World và vật thể môi trường |
| `scripts/` | Core, Player, World và UI |
| `assets/`, `resources/` | Sprite, atlas và TileSet |
| `tests/`, `docs/` | 58 suite và hai cold-save probe và tài liệu |
| `builds/` | Đầu ra export cục bộ, được Git ignore |

## Chạy và kiểm thử

Dùng Godot 4.7.2 .NET, SDK 10.0.401 và target desktop `net8.0`. Chạy `dotnet build`, mở `project.godot` và nhấn F5. Di chuyển với WASD hoặc phím mũi tên. Chọn một trong ba ô lưu ở **Adventure profiles / Hồ sơ hành trình**, rồi chọn **New adventure** để đặt tên, chọn trang phục, đọc mở đầu rồi bắt đầu Greenhaven hoặc **Continue adventure** để nạp bản lưu. WASD/mũi tên để di chuyển, E tương tác, I mở/đóng túi đồ, Esc đóng túi, 1–8 chọn hotbar. Đến rương, E mở rương rồi click vào stack để chuyển giữa túi và rương. Lấy 6 hạt Moonroot từ rương, dùng E trồng và tưới ở mỗi ô đất, E ở cottage để sang ngày, tưới và ngủ lần nữa để thu hoạch. Nhấn Save ở góc trái dưới để ghi tiến trình. Nhấn lại Overwrite nếu đã có bản lưu. Menu → Leave? để trở về menu. M mở Journal theo khu vực, F1 mở Settings, Esc đóng; cả hai tạm dừng gameplay. Settings lưu độc lập với save game; chỉnh riêng Master, Effects và Ambience. Tại menu chính, chọn **Settings → Language → Tiếng Việt → Apply** để dịch giao diện, nhiệm vụ, hội thoại và hướng dẫn. Đổi lại English cùng cách. Bản lưu hợp lệ trước đó được giữ làm dự phòng; nếu bản chính lỗi, dùng Recover backup. Thời tiết Nắng/Nhiều mây/Mưa theo mùa, xem dự báo ngày mai trong Nhật ký; mưa tự tưới cây và có hiệu ứng, âm thanh riêng. Clock chạy từ 06:00 tới 24:00 trong khoảng 16 phút chơi hoạt động, tự sang sáng hôm sau; nghỉ ở nhà bỏ qua phần ngày còn lại. Elara đổi vị trí trong vườn, đồng hồ và vị trí được hiển thị trong HUD/Journal. Bản lưu ghi giờ chính xác. Các ô lưu độc lập; ô 1 giữ đường dẫn cũ, ô 2 và 3 dùng tệp riêng. Khi mở lại trò chơi sẽ chọn ô 1, khi trở lại menu trong cùng phiên sẽ giữ ô đang chơi.

- Build, import, chạy toàn bộ regression bằng tools/qa_run.py và Windows export. [Build & Export Guide](docs/BUILD_AND_EXPORT.md)
- Kiến trúc, quy chuẩn và lịch sử. [TDD](docs/TDD.md) · [Coding Standards](docs/CODING_STANDARDS.md) · [Changelog](docs/CHANGELOG.md)
- Audit Week 01 và chi tiết từng test. [Weekly Review](docs/reviews/WEEK_01_REVIEW.md) · [Test Report](docs/reviews/WEEK_01_TEST_REPORT.md) · [Tiến độ](docs/PROJECT_PROGRESS.md)

**Tuần 39–42:** trên Đảo Liễu, nhấn E ở bảng chuồng để xây, nhận nuôi và chăm gà/bò; tại bến câu dùng Lúa vàng để câu mỗi ngày, xây ao, thả Cá Vây Bạc, cho ăn và thu hai cá sau ba ngày. Nấu trứng, phô mai và cá ở bếp làng (trang 2); bán tại Elara (trang 6–7). Không bắt buộc cho nhiệm vụ chính.

**Tuần 43–52:** mở chuồng Vịt Lau sau khi xây ao cá; xây nhà kính để trồng 3 ô quanh năm. Lá Sao, thức uống, bánh và súp mới ở bếp (trang 2–3), thương mại ở Elara (9 trang, có nút Trang trước). Giao đơn trên đảo mỗi 7 ngày, lên uy tín; thu Nấm Trăng, tinh thể, khảo sát và phục hồi hải đăng, lắp vòi tưới nhà kính. 21 ô trồng tổng cộng, không bắt buộc cho nhiệm vụ chính.

**Tuần 53–60:** túi 32 ô/rương 48 ô, phân trang và sắp xếp, đưa đồ vào hotbar; nhà kính có nội thất riêng, hiệu ứng tưới và chuyển động vật nuôi; E câu cá thường, R câu canh nhịp; giao đơn luân phiên mỗi tuần. Bờ đông có đền Thủy Triều (sau hải đăng, 2 tinh thể + 2 mật ong), Hoa Thủy Triều hồi sau 3 ngày, bán 32 xu.

**Tuần 61–70:** Settings có độ phân giải 640×360 đến 2560×1440 (tự giới hạn theo màn hình), mặc định 1920×1080; theme Aether xanh rừng/vàng, trạng thái nút tương tác, chuột phải thay E, chuột trái đánh trong khu phiêu lưu, chuột giữa mở túi. Nút HUD hỗ trợ bấm/chạm, nhật ký chọn địa điểm, hiệu ứng đánh trúng, linh dược Thủy Triều.

**Tuần 71:** nút pixel 9-slice khung đồng, màu phân loại thao tác, icon nhỏ, trạng thái hover/nhấn/khóa/focus, tiếng click theo Effects, ô vật phẩm viền chọn xanh ngọc, cảnh báo ghi đè/thoát màu đỏ. Bản lưu không đổi.

## Checklist F5

1. Mở menu bằng F5, chọn New adventure. Xác nhận spawn, map và sprite rõ nét.
2. Thử WASD, phím mũi tên, hướng chéo và dừng khi thả phím.
3. Đi vào gốc cây, đá, nước và map boundary. Đi vòng qua vật cản.
4. Với scene fixture `scenes/world/world.tscn` riêng, nhấp Go to Test World và Return to World ít nhất 5 vòng. Xác nhận mỗi lần quay về có một Player ở marker và mỗi manager chỉ có một instance trong Remote.
5. Thử idle, walk theo bốn hướng, đi chéo, chạm vật cản và đi tới từng mép bản đồ. Trong fixture, mở Art Playground, trở lại World, kiểm tra camera và ánh sáng.
6. Kiểm tra Debugger. Đổi scene và pause/resume cũng được kiểm tra trong các suite tự động.

## Roadmap

Week 02 đã triển khai nền tảng visual. Hình nhân vật là prototype từ gói Day 010; map vẫn dùng art Week 01. Nhấn **Art Playground** để so sánh tông ánh sáng. Xem [báo cáo Week 02](docs/reviews/WEEK_02_REVIEW.md), [Art Direction](docs/art/ART_DIRECTION.md) và [nguồn asset](docs/art/ASSET_REGISTRY.md). Week 03 đã triển khai map Greenhaven và vòng chơi thu thập/túi đồ. [Kế hoạch Week 03](docs/WEEK_03_PLAN.md) · [Review Week 03](docs/reviews/WEEK_03_REVIEW.md) · [Map preview](docs/art/references/week03_map_preview.png). Week 04 dự kiến Homestead & Moonroot theo [The First Flow](docs/design/VERTICAL_SLICE.md).

## Thiết kế Day 008

[World Bible v4.1](docs/design/WORLD_BIBLE.md) · [GDD v1.2](docs/design/GDD.md) · [The First Flow](docs/design/VERTICAL_SLICE.md) · [Art Direction](docs/art/ART_DIRECTION.md) · [Roadmap](docs/ROADMAP.md)

## Week 04

[Kế hoạch](docs/WEEK_04_PLAN.md) · [Review](docs/reviews/WEEK_04_REVIEW.md) · [Homestead preview](docs/art/references/week04_homestead_preview.png). Week 05 dự kiến NPC Elara và hội thoại.


Week 05: gặp Elara gần máng nước cạn, E trò chuyện, Accept The First Flow; Trade để mua hạt hoặc bán Moonroot/gỗ/đá, Esc quay lại/đóng cửa sổ. Coin và quest giữ qua đổi scene. [Kế hoạch Week 05](docs/WEEK_05_PLAN.md) · [Review Week 05](docs/reviews/WEEK_05_REVIEW.md) · [Asset Elara](docs/art/ELARA_ASSET_PROVENANCE.md).

Week 06: nhận The First Flow từ Elara, đến cổng Greenwood phía đông làng, E để vào rừng. WASD di chuyển, Space vung kiếm, E nhặt tài nguyên/kiểm tra công trình/thoát rừng, I mở túi. Có thể tránh Slime. Hết HP tự trở về làng, giữ đồ. [Kế hoạch](docs/WEEK_06_PLAN.md) · [Review](docs/reviews/WEEK_06_REVIEW.md) · [Map preview](docs/art/references/week06_greenwood_map.png).

Week 07: từ Elara, vào Greenwood, E kiểm tra công trình cổ rồi E mở puzzle, click ba rune theo gợi ý, Activate channel. Trở lại Greenhaven để nhận 3 hạt, ngủ ở cottage rồi thăm luống mới. Esc để đóng puzzle. [Kế hoạch Week 07](docs/WEEK_07_PLAN.md) · [Review](docs/reviews/WEEK_07_REVIEW.md).

Week 08: menu mới, lưu dữ liệu đầy đủ qua lần mở game khác. Save tại vùng Greenhaven/Greenwood, Continue đưa về điểm spawn vùng đó. [Kế hoạch](docs/WEEK_08_PLAN.md) · [Review](docs/reviews/WEEK_08_REVIEW.md).


## Week 16 — Crafting

Gặp Garrick hoặc bàn chế tạo ở phía nam Greenhaven (điểm 6 trên Nhật ký). Dùng E để mở xưởng, chế tạo Ván gỗ, Linh kiện đá và Trượng tưới cây. Giữ trượng trong túi để tưới các luống đang lớn liền kề; cất rương để trở về tưới thường. [Kế hoạch](docs/WEEK_16_PLAN.md) · [Review](docs/reviews/WEEK_16_REVIEW.md).


## Week 17 — Gathering & Economy

Nhật ký chỉ vị trí gỗ/đá tái tạo (7/8 ở làng, 3/4 ở Greenwood). E khai thác, gỗ hồi sau 2 ngày và đá 3 ngày. Chế tạo rìu/cuốc chim ở trang công cụ của Garrick, mang trong túi để nhận 3 nguyên liệu thay vì 1. Elara mua ván gỗ/linh kiện đá với giá 5 xu. [Kế hoạch](docs/WEEK_17_PLAN.md) · [Review](docs/reviews/WEEK_17_REVIEW.md).


## Week 18 — Homestead Upgrade

Tới biển quản lý đất cạnh nhà (điểm 9 trên Nhật ký), E mở bảng nâng cấp. Dùng 30 xu, 12 gỗ, 8 đá trong túi và xác nhận hai lần. Nhà đổi hình và 12 luống hoạt động, cây cũ giữ nguyên. [Kế hoạch](docs/WEEK_18_PLAN.md) · [Review](docs/reviews/WEEK_18_REVIEW.md).


## Week 19 — Crop Variety

Elara → Trade → New crops (2/2). Mua hạt Nhật Dương (xuân/hạ, 3 ngày tưới) hoặc Băng Hoa (thu/đông, 4 ngày tưới), chọn hạt ở hotbar hoặc túi rồi nhấn E trên luống. Cây trái mùa dừng phát triển, không chết. [Kế hoạch](docs/WEEK_19_PLAN.md) · [Review](docs/reviews/WEEK_19_REVIEW.md).


## Week 20 — Cooking & Food

Đến bếp cạnh nhà (điểm 10 trên Nhật ký), nhấn E mở bảng nấu ăn. Dùng nông sản chế biến Canh Nguyệt Căn, Mứt Nhật Dương hoặc Trà Băng Hoa. Chọn món ở túi hoặc hotbar, đóng túi và nhấn F khi thiếu HP. [Kế hoạch](docs/WEEK_20_PLAN.md) · [Review](docs/reviews/WEEK_20_REVIEW.md).


## Week 21 — NPC Friendship

Nhấn G ở Greenhaven xem tình bạn. Đứng gần Elara hoặc Garrick để trò chuyện (+2) và tặng một quà mỗi người mỗi ngày. Mỗi NPC có sở thích riêng; điểm tối đa 100, không giảm khi nghỉ chơi. E vẫn mở nhiệm vụ/cửa hàng/xưởng như trước. [Kế hoạch](docs/WEEK_21_PLAN.md) · [Review](docs/reviews/WEEK_21_REVIEW.md).

## Week 22 — Community Requests

Tìm bảng thông báo ở Greenhaven (mốc 11 trên bản đồ M), nhấn E để nhận yêu cầu, theo dõi số đồ trong túi và giao khi đủ. Ba yêu cầu tự chọn, không hạn chót, nhận xu và điểm tình bạn một lần. [Kế hoạch](docs/WEEK_22_PLAN.md) · [Review](docs/reviews/WEEK_22_REVIEW.md).

## Week 23 — Ancient Mine

Đến cổng mỏ ở Đông Nam Greenhaven (mốc 12 trên bản đồ M), nhấn E đi vào/mở lối về. Khai thác hai mạch đồng và một mạch tinh thể Aether, dùng cuốc chim trong túi để tăng sản lượng. Mang 2 đồng và 1 tinh thể về xưởng Garrick, trang Tools, chế tạo đèn Aether để thắp sáng xưởng. Có thể lưu ngay trong mỏ. [Kế hoạch](docs/WEEK_23_PLAN.md) · [Review](docs/reviews/WEEK_23_REVIEW.md).

## Week 24 — Lyra & Memory Journal

Nhấn J ở mọi vùng để mở Nhật ký ký ức. Tìm văn tự ở Greenwood và Ancient Mine, nhấn E để ghi phát hiện. Về gặp Lyra ở Greenhaven (mốc 13 trên M), E và chọn Giải nghĩa để bổ sung tri thức; nhật ký xuất hiện tại bàn nghiên cứu. [Kế hoạch](docs/WEEK_24_PLAN.md) · [Review](docs/reviews/WEEK_24_REVIEW.md) · [Ý tưởng mở rộng](docs/design/EXPANSION_CONCEPTS.md).

## Week 25 — Echo Compass & Cartography

Giải nghĩa cả hai ghi chép với Lyra, đứng cạnh cô và mở la bàn C để hiệu chỉnh. Theo hướng và khoảng cách đến mốc ở Greenwood và Ancient Mine, nhấn E khảo sát rồi trở về Lyra lập bản đồ. [Kế hoạch](docs/WEEK_25_PLAN.md).

## Week 26 — Forge of Quiet Stone

Tìm lò rèn (mốc 14 trên bản đồ M), nhấn E mở trang 3 xưởng. Luyện 2 quặng đồng + 1 gỗ thành 1 thỏi đồng; rèn 2 thỏi + 1 ván thành cuốc đồng. Mang cuốc trong túi để lấy 4 khoáng sản mỗi lần khai thác. [Kế hoạch](docs/WEEK_26_PLAN.md).

## Week 27 — Ancient Sentinel

Trong mỏ, tìm vệ binh ở mốc 7 bản đồ M. Nhấn E để đánh thức (tự chọn), Space đánh, lùi khỏi vùng xung khi vệ binh phát sáng; nhấn E nhận lõi khi vệ binh nghỉ. Lõi trưng bày tại bàn Lyra. [Kế hoạch](docs/WEEK_27_PLAN.md).

## Week 28 — Meadow Works

Elara → Trade → trang 3 mua hạt Lúa Vàng (xuân/hạ/thu, 3 ngày tưới). Thu hoạch, E tại cối xay (mốc 15) để đổi 2 lúa thành 1 bột mì. Bếp tạo bánh mì từ 1 bột + 1 gỗ, hồi tối đa 3 HP. [Kế hoạch](docs/WEEK_28_PLAN.md).

## Week 29–30 — Living Sanctuary & Gentle Care

Tìm Thỏ Nguyệt và Chim Dương Xỉ ở Greenwood (mốc 7–8), E quan sát. Về Greenhaven, mốc 16: xây chỗ trú bằng 4 ván gỗ + 2 khớp đá, mời từng sinh vật về. Vuốt ve và cho ăn mỗi ngày (Nguyệt Căn/Lúa Vàng). Từ 2 điểm tin cậy, chăm đủ thì hôm sau có quà; quà tồn tại đến khi nhận, không cộng dồn. Dệt 1 lông thỏ + 1 lông chim thành Sợi Aether, bán Elara 28 xu. Không có phạt bỏ lỡ ngày. [Week 29](docs/WEEK_29_PLAN.md) · [Week 30](docs/WEEK_30_PLAN.md).

## Week 31–32 — Jadeleaf Tea Garden
Elara → Trade → trang 4 mua Lá Ngọc, trồng xuân/thu 3 ngày tưới. Xây đình trà mốc 17 (3 ván + 1 khớp đá), pha 1 lá + 1 gỗ thành trà. Mời Elara/Garrick một cốc mỗi ngày (+6 tình bạn), mời cả hai để nhận Bùa Vườn. [Week 31](docs/WEEK_31_PLAN.md) · [Week 32](docs/WEEK_32_PLAN.md).

**Tuần 81–85:** chi tiết địa hình pixel tĩnh, bóng chân và tư thế ra đòn; thanh căn chỉnh phù văn, hiệu ứng Aether khi khôi phục; bảng Nhân vật / Trang bị (K hoặc nút Gear), đưa công cụ đang mang vào ô nhanh còn trống; Slime có trạng thái đuổi/quay về, thanh máu và vòng báo đòn Sentinel. Không đổi định dạng save.

**Tuần 86–90:** bóng mây, mưa và NPC sinh động hơn; L hoặc nút Kỹ năng mở bảng XP (Nông nghiệp, Khai thác, Hành trình), cấp 1–10. Sau khi khôi phục dòng chảy cổ, nhấn Q hoặc nút Xung Aether trong Greenwood/Ancient Mine để đánh xa theo hướng nhìn, không xuyên địa hình, hồi 3 giây. Save phiên bản trước vẫn đọc được; XP chưa có mặc định 0.

**Tuần 91–95:** 5 trang phục, đổi ngay tại bảng Gear (K); hiệu ứng trồng, tưới, thu hoạch và khai thác; bảng Skills (L) có hai bậc cho mỗi nhánh, điểm từ cấp XP. Shift né tránh, R tạo khiên Aether sau khôi phục dòng chảy cổ; nút nhấn chuột trong vùng phiêu lưu. Chi tiết bờ nước và nền công trình. Save cũ tương thích (bậc kỹ năng mặc định 0).

**Tuần 96–100:** 5 trang phục × 8 hướng (đứng/đi), kéo thả đồ giữa các ô túi, thanh nhanh và rương; ô cùng vật phẩm tự gộp đến giới hạn chồng, vật phẩm khác loại đổi ô. Hiệu ứng theo mùa và ánh sáng nhẹ lúc chiều tối. Mở Settings → On-screen movement pad để bật bàn di chuyển bằng chuột/cảm ứng. Tay cầm kiểu Xbox: cần trái/D-pad di chuyển, A tương tác, X đánh, Y túi, B đóng, LB ăn, RB xung Aether, L3 né, R3 khiên, Start nhật ký, Back bạn bè. Điều khiển bàn phím/chuột cũ không đổi. Đây là bản kỹ thuật v1.00.0-dev, chưa nghiệm thu trên thiết bị thật.

**Tuần 101–120:** E tại biển Home cạnh cottage để vào nhà; bàn thiết kế cho chế tạo và đặt nội thất. Sau khi khôi phục dòng chảy và lập bản đồ hai beacon, sửa đường ở phía đông nam Greenwood bằng 2 gỗ + 1 đá. Khảo sát ba đá vọng âm, hái hai lá sương mỗi ngày, pha trà tại chòi; nộp khảo sát ở điểm nghiên cứu Greenhaven. H hoặc Guide mở 12 thành tựu và nhận thưởng một lần. Các vùng mới là tùy chọn và không thay đổi First Flow.

**Tuần 121–130:** sau First Flow, tới Lễ hội Đèn Tinh Linh ở Greenhaven để góp nguyên liệu một lần mỗi mùa; các đèn đã thắp sáng sẽ được giữ lại. Sau khi nộp khảo sát Mistwood, sửa đèo phía đông bằng 2 lá sương + 3 đá. Tại Frostlands đọc ba trang tư liệu (Mặt trời, Sông, Trăng), tìm lõi thư viện, giải phù văn rồi mang bản sao về lễ hội. Nhiệm vụ chính không thay đổi.
