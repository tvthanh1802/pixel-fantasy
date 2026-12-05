# The First Flow — Dòng chảy đầu tiên · v1.0

**Trạng thái:** lát cắt đề xuất, chưa nghiệm thu. Một chuyến vào Greenwood phải đem lại thay đổi mà người chơi tự nhận ra khi trở về Greenhaven.

| Cảnh | Người chơi làm gì | Phản hồi quan sát được |
|---|---|---|
| Sáng ở nhà | Tưới Moonroot, thu cây đã chín, chuẩn bị đi | Sáu ô đất cho thấy kết quả chăm sóc |
| Vườn Elara | Thăm vườn và nói chuyện | Máng cạn, Elara chỉ nguồn nước phía Greenwood |
| Rìa Greenwood | Nhặt tài nguyên, gặp Slime, tìm đường | Nhìn thấy cơ chế dẫn nước bị cây che |
| Di tích | Giải câu đố Aethercraft cục bộ | Cơ chế dẫn nước hoạt động |
| Trở về | Ghé lại vườn | Nước chảy trong máng, Elara chuẩn bị giống |
| Sáng hôm sau | Cất đồ, ngủ, quay lại | Có luống cây mới và lời thoại mới |

## Nghiệm thu · 0/13 được xác nhận cho toàn lát cắt

- [ ] Movement và animation mượt.
- [ ] Camera và hình ảnh đạt phong cách Cozy Fantasy.
- [ ] Trồng, tưới và thu hoạch Moonroot.
- [ ] Thu thập, lưu trữ và bán vật phẩm.
- [ ] Trò chuyện với Elara.
- [ ] Khám phá một góc Greenwood.
- [ ] Chạm trán Slime bằng combat cơ bản.
- [ ] Khôi phục công trình dẫn nước cổ.
- [ ] Nhìn thấy Greenhaven thay đổi.
- [ ] Elara phản ứng với thay đổi.
- [ ] Ngủ và chuyển sang ngày mới.
- [ ] Save/load giữ đúng trạng thái thế giới.
- [ ] Người chơi thực sự muốn tiếp tục ngày hôm sau.

## Kiểm chứng

Kiểm tra trạng thái trước khi sửa, sau khi nước chảy và sau lần ngủ tiếp theo. Lưu, thoát, nạp lại ở cả ba mốc. Kiểm tra luống cây, nước, hội thoại và vật phẩm khớp thời điểm lưu. Quay lại Greenwood rồi về làng lần nữa để phát hiện sự kiện hoặc phần thưởng bị lặp.

Trong playtest, để người chơi tự chọn việc làm sau khi sửa máng. Ghi xem họ có quay lại vườn, nhận ra thay đổi và chủ động bắt đầu ngày mới hay cần gợi ý. Hỏi “Bạn muốn làm gì tiếp theo, vì sao?” và ghi cả lý do dừng. Chỉ nghiệm thu tiêu chí cuối bằng phản hồi người chơi. Baseline 110 test Week 01 phục vụ hồi quy kỹ thuật.

## Week 08 status — technical candidate
All mechanics in the six-scene flow are implemented, including local disk persistence. Automated evidence exists for movement, camera configuration, farming, resources, trade, NPC, exploration, combat, rune restoration, world response, rest and save/load. This is not equivalent to formal acceptance of visual/cozy style, movement feel or willingness to keep playing. The original 13-item checklist stays unmarked pending hands-on playtest and Windows standalone review. See [review](../reviews/WEEK_08_REVIEW.md).
