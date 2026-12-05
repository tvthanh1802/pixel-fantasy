# Asset Manifest · Day 009

Manifest này phân biệt placeholder runtime, concept reference và asset production. Không có asset production mới được duyệt trong Day 009.

| ID | Asset | Kích thước | Vai trò | Nguồn / provenance | License / commercial status |
|---|---|---:|---|---|---|
| PF-AST-001 | `assets/tilesets/prototype/prototype_tileset.png` | 96×16; 6 cell 16×16 | Tile atlas Week 01 | Asset placeholder gốc của dự án | Prototype only; xem LICENSE_REGISTRY |
| PF-AST-002 | `assets/sprites/environment/tree_placeholder.png` | 32×48 | Tree placeholder | Asset placeholder gốc của dự án | Prototype only |
| PF-AST-003 | `assets/sprites/environment/bush_placeholder.png` | 16×16 | Bush placeholder | Asset placeholder gốc của dự án | Prototype only |
| PF-AST-004 | `assets/sprites/environment/rock_placeholder.png` | 16×16 | Rock placeholder | Asset placeholder gốc của dự án | Prototype only |
| PF-AST-005 | `assets/sprites/player/player_placeholder.png` | 16×24 | Player placeholder Week 01 | Asset placeholder gốc của dự án | Prototype only |
| PF-REF-001 | `docs/art/references/greenhaven_day.jpg` | 800×450 | Greenhaven concept | AI-generated concept trong trao đổi PixelFantasy | Reference only; không ship |
| PF-REF-002 | `docs/art/references/greenwood.jpg` | 800×450 | Greenwood concept | AI-generated concept trong trao đổi PixelFantasy | Reference only; không ship |
| PF-REF-003 | `docs/art/references/character_concepts.jpg` | 800×450 | Wanderer A/B/C concept | AI-generated concept trong trao đổi PixelFantasy | Reference only; không ship |

## Tile atlas audit

`prototype_tileset.png` có kích thước 96×16 px, tương ứng 6 cell 16×16 px trên một hàng. Đọc trực quan ở nearest-neighbor:

| Atlas cell | Quan sát | Ghi chú |
|---:|---|---|
| 0 | Cỏ xanh | Tile nền prototype |
| 1 | Đất nâu đậm | Ground/path prototype |
| 2 | Đất nâu sáng | Ground/path variation |
| 3 | Nước xanh lam | TileSet hiện gắn physics polygon; không thay đổi collision trong Day 009 |
| 4 | Chi tiết nhỏ trên nền trong suốt | Có thể là flower/detail; cần xác nhận tên khi authoring |
| 5 | Cỏ xanh đậm | Biến thể cỏ prototype |

Atlas hiện chỉ có 6 tile, chưa đủ bộ terrain production: thiếu các cạnh/góc bờ nước, transition cỏ–đất, nhiều variation và bộ village/stone/wood. Không mở rộng hoặc thay thế TileSet runtime trong Day 009.

## Trạng thái

- `prototype`: có thể dùng trong prototype/preview.
- `reference-only`: chỉ dùng để định hướng, không import runtime.
- `production-approved`: chưa có asset nào ở trạng thái này.
- `blocked`: asset bên thứ ba hoặc asset chưa xác định quyền sử dụng.
