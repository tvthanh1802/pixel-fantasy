# Technical Design Document

## Kiến trúc

PixelFantasy được tổ chức theo module. Các scene ghép Node có trách nhiệm riêng thành gameplay. Day 003 có GameManager Autoload và scene bootstrap với root `Node2D` và script `PixelFantasy.Core.Main`.

| Module | Trách nhiệm |
| --- | --- |
| Core | Điều phối vòng đời và trạng thái game. GameManager quản lý phiên chơi. SceneManager và Save/Load lần lượt phụ trách đổi scene và lưu trạng thái khi được triển khai. |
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

## Vòng đời và quyền sở hữu trạng thái

Godot tạo `GameManager` tại `/root/GameManager` bằng đăng ký Autoload duy nhất. GameManager sở hữu `CurrentState` trong suốt phiên chạy. Main tìm manager theo đường dẫn Autoload và gọi `StartGame()` trong `_Ready()`. Nếu thiếu manager hoặc yêu cầu start bị từ chối, Main ghi lỗi.

```mermaid
sequenceDiagram
    participant Godot
    participant GM as GameManager
    participant Info as GameInfo
    participant Main
    Godot->>GM: Tạo Autoload
    GM->>Info: Đọc tên và phiên bản
    Note over GM: Initializing
    Godot->>Main: Nạp Main Scene, gọi _Ready()
    Main->>GM: StartGame()
    Note over GM: Playing, SceneTree.Paused = false
    GM-->>Main: true
    Note over Main: Bootstrap ready
```

```mermaid
stateDiagram-v2
    [*] --> Initializing
    Initializing --> Playing: StartGame
    Playing --> Paused: PauseGame
    Paused --> Playing: ResumeGame
```

Mỗi API trả `true` khi thực hiện được chuyển đổi và `false` khi trạng thái hiện tại không khớp hoặc manager ở ngoài SceneTree. Lời gọi bị từ chối giữ nguyên trạng thái và số lần thông báo. API chỉ cung cấp ba lệnh trong sơ đồ, với đích chuyển đổi cố định.

GameManager đặt `ProcessModeEnum.Always`. Mỗi lần chuyển trạng thái thành công sẽ cập nhật `CurrentState` và `SceneTree.Paused` trước khi gọi C# event `StateChanged(previous, current)`. Subscriber theo scene tháo đăng ký khi rời cây.

## Autoload và quản lý phiên bản

Dùng Autoload cho dịch vụ cần sống qua nhiều scene và cần khởi tạo trước scene chính. Gameplay và UI mặc định sống theo scene. Godot quản lý vòng đời GameManager qua Autoload. `GameInfo` là lớp tĩnh, cung cấp tên và phiên bản trong code. Khi đổi phiên bản, cập nhật `GameInfo.Version`, README, changelog và tiến độ. `project.godot` hiện chưa có trường version.

Day 004 sẽ thiết kế luồng đổi scene và giữ GameManager sống qua các lần chuyển đổi. Save/Load sẽ được chi tiết hóa khi xác định được các dữ liệu cần lưu.
