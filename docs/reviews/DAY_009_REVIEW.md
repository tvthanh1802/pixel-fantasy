# Day 009 · Art Foundation & Asset Audit

**Status: PARTIAL · PENDING OWNER ACCEPTANCE**

## Scope

Thực hiện phần Art Foundation trên nhánh riêng `feature/week-02-art-foundation`, tách khỏi PR Week 02 đang mở. Giữ nguyên main scene, renderer, viewport, Input Map, PlayerController, World và collision.

Lưu ý: không tìm thấy bản prompt Day 009 gốc/PF-046–050 trong nguồn tài liệu đã truy xuất. Báo cáo này bám theo scope Day 009 đã được thống nhất trước đó: asset organization, audit tile 16×16 và preview Nature + Village độc lập. Không tự gán PASS cho các task ID chưa có checklist gốc.

## Deliverables

- Thêm cấu trúc thư mục cho Nature, Village, Day 009 tileset và third-party assets.
- Thêm [Asset Manifest](../art/ASSET_MANIFEST.md) và [License Registry](../../LICENSE_REGISTRY.md).
- Audit tile atlas hiện có: 96×16 px, 6 cell 16×16; ghi nhận rõ các giới hạn của placeholder.
- Ghi [Pixel Art Standard](../art/PIXEL_ART_STANDARD.md): pure 2D pixel art, nearest filtering, integer scale và grid 16×16.
- Lưu concept Greenhaven, Greenwood và Wanderer ở dạng reference-only.
- Tạo `assets/tilesets/day009/greenhaven_sample_atlas.png` (6 tile 16×16) và `assets/sprites/nature/flower_clump_sample.png` (16×16) bằng raster pixel-grid tự tạo; đưa vào scene preview cô lập, không thay runtime asset.
- Tạo scene tĩnh cô lập `scenes/art/nature_village_preview.tscn`; không thay đổi gameplay runtime.

## Không làm trong Day 009

- Không thay thế prototype TileSet runtime.
- Không sửa `scripts/player/PlayerController.cs`, `scripts/world/World.cs`, Player collider, World collision, Input Map, main scene hoặc renderer.
- Không nhập asset bên thứ ba chưa xác minh license commercial.
- Không tuyên bố concept art là production pixel art.
- Không triển khai animation, camera hoặc gameplay feature của các ngày sau.

## Verification

| Check | Result |
|---|---|
| Repository/branch isolation | PASS: làm trên `feature/week-02-art-foundation`; `main` không đổi |
| Tile atlas dimensions/cell count | PASS by file header + TileSet resource: 96×16, 6 cells, tile size 16×16 |
| Existing placeholder dimensions | PASS by PNG headers: tree 32×48, bush 16×16, rock 16×16, player 16×24 |
| Asset provenance registry | Added; user/right-holder confirmation still required for shipping |
| Day 009 sample PNG dimensions/palette/alpha | PASS by local Pillow inspection: atlas 96×16/22 colors/opaque; prop 16×16/11 colors/168 transparent pixels |
| Sample preview references | Added to isolated scene; engine import still NOT RUN |
| Godot scene import / F6 preview | NOT RUN in this session |
| `dotnet build` | NOT RUN in this session |
| Automated regression suite | NOT RUN in this session |
| Manual art review | PENDING USER |

## Acceptance

Day 009 remains pending until the user opens the isolated preview, confirms the pure 2D pixel-art direction and accepts the next production asset target. The preview is a blockout, not production art.

## Next

After the art direction is accepted, proceed to Day 010 character sprite work. Do not treat the existing Day 010–014 candidate PR as proof that Day 009 has been accepted.
