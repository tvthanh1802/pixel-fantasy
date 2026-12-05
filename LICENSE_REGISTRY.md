# LICENSE REGISTRY · PixelFantasy

**Mục tiêu phát hành:** commercial release. Vì vậy không coi việc tải được asset hoặc nhìn thấy giấy phép là đủ; cần ghi rõ quyền sử dụng cho từng file và lưu license gốc.

## Asset hiện có

| Asset group | Nguồn ghi nhận | Third-party license | Trạng thái phát hành |
|---|---|---|---|
| Week 01 placeholder tileset/tree/bush/rock/player | Tài liệu dự án ghi là asset placeholder tự tạo cho PixelFantasy | Không dùng gói bên thứ ba | Prototype only; xác nhận chủ sở hữu/quyền phát hành trước khi ship |
| Day 009 Greenhaven sample atlas + flower prop | Pixel-grid raster authored specifically for PixelFantasy Day 009; SHA-256 recorded in `docs/art/ASSET_MANIFEST.md` | Project-created; no third-party pack | Preview-only; pending owner art approval, not production-approved |
| Greenhaven/Greenwood/Wanderer concept references | AI-generated trong các phiên làm việc PixelFantasy | Không phải asset bên thứ ba được tải từ store | Reference only; không đóng gói vào game |
| Third-party assets | Chưa có | N/A | Không có asset bên thứ ba được duyệt |

## Quy tắc ghi nhận asset mới

Mỗi asset bên thứ ba phải có: tên, tác giả, URL nguồn, tên license chính xác, bản license/notice gốc, ngày tải, file sử dụng, chỉnh sửa, mục đích, giới hạn commercial/redistribution và SHA-256.

Không dùng asset nếu:
- license không rõ hoặc không cho phép commercial use;
- chỉ cho phép personal/non-commercial use;
- yêu cầu attribution nhưng chưa có vị trí ghi nhận;
- có điều khoản redistribution không phù hợp với việc đóng gói game;
- nguồn hoặc tác giả không thể xác minh.

AI-generated reference phải ghi rõ công cụ/nguồn, mục đích và tình trạng generated content. Không mặc định ảnh concept được duyệt để ship. Trước phát hành, rà soát lại điều khoản nền tảng tạo ảnh và yêu cầu khai báo của cửa hàng phân phối.

## License files

License của Agent Skills được lưu riêng tại `licenses/third-party/`; chúng không phải license của game asset và không cấp quyền cho asset khác.
