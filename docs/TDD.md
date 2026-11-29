# Technical Design Document

## Kiến trúc

PixelFantasy được tổ chức theo module. Các scene ghép Node có trách nhiệm riêng thành gameplay. Day 002 có scene bootstrap với root `Node2D` và script `PixelFantasy.Core.Main`.

| Module | Trách nhiệm |
| --- | --- |
| Core | Điều phối vòng đời và trạng thái game. GameManager dự kiến quản lý phiên chơi, SceneManager điều phối đổi scene, Save/Load lưu và khôi phục trạng thái phiên chơi. |
| Gameplay | Player ghép các thành phần xử lý thao tác và tương tác. Inventory quản lý vật phẩm trong phiên. Farming, Crafting và Survival áp dụng luật tương ứng. NPC, Quest và Combat xử lý hành vi, mục tiêu và giao tranh. World simulation quản lý trạng thái và cập nhật mô phỏng thế giới. |
| Presentation | UI và HUD trình bày trạng thái, gửi yêu cầu thao tác qua API gameplay. Animation, audio và visual effects phản hồi các thay đổi đã xảy ra. |
| Data | Godot Resources chứa định nghĩa item, crop, recipe và cấu hình. Trạng thái thay đổi trong phiên thuộc về module gameplay sở hữu nó. |

```mermaid
flowchart LR
    Core -->|điều phối vòng đời scene| Gameplay
    Core -->|đọc cấu hình| Data
    Presentation -->|thao tác và đọc trạng thái| Gameplay
    Presentation -->|đọc dữ liệu hiển thị| Data
    Gameplay -->|đọc định nghĩa| Data
```

## Quy tắc phụ thuộc

- Mũi tên biểu thị chiều phụ thuộc. Data độc lập với scene và module tiêu thụ. Gameplay phát Godot Signals hoặc C# events để UI và hiệu ứng theo dõi thay đổi.
- Ghép thành phần và gán tham chiếu trong scene. Khi cần thao tác trên trạng thái của module khác, dùng API công khai của module sở hữu.
- Ưu tiên composition và chỉ thêm lớp hoặc interface khi có trường hợp sử dụng cụ thể.

## Vòng đời scene

1. Godot đọc `run/main_scene` và nạp `scenes/main/main.tscn`.
2. Godot gọi `Main._Ready()` sau khi scene vào cây và các node con đã sẵn sàng. Bootstrap in trạng thái khởi động và phiên bản.
3. Khi bổ sung đổi scene, Core điều phối chuyển đổi. Node theo scene sở hữu trạng thái cục bộ và tháo đăng ký khỏi publisher sống lâu hơn khi rời cây.

## Autoload và mở rộng

Cân nhắc Autoload khi dịch vụ cần sống qua nhiều lần đổi scene và cần khởi tạo trước scene chính. GameManager là ứng viên khi có trạng thái phiên chơi xuyên scene. Gameplay và UI mặc định sống theo scene. Day 002 có 0 Autoload.

Day 003 dự kiến xác định vòng đời và quyền sở hữu trạng thái của GameManager. Thiết kế SceneManager khi có luồng đổi scene. Chi tiết hóa Save/Load khi xác định được trạng thái cần lưu.
