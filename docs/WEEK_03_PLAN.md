# Week 03 — Living World Foundation (Day 015–021)

Base main: `6e5d6af`, v0.2.0-dev technical candidate, 131/131 tests per Week 02 report. F5 visual and actual Windows standalone acceptance remain pending. Preserve 16px tiles, 32px player frames, 640×360 viewport, 2× camera, Nearest. No HD-2D migration. Week 03 implementation is isolated in Greenhaven; original World is retained as a regression fixture.

**Goal:** Walk through Greenhaven, interact with objects, pick up wood/stone, store them, and observe feedback. The First Flow remains the scope: restore the old water channel and return to observe Elara's garden changing. This week only builds foundations for that loop.

| Day | Work | Acceptance |
|---|---|---|
| 015 | Integrate Greenhaven 40×22 playable map in a separate scene; retain prototype for regression | Clear silhouettes, anchored feet, no blurry textures, no collision regression, F5 on Windows |
| 016 | Context-sensitive interaction with nearest eligible object; chest prototype | Interact action, no double trigger, pause respects GameManager; no interaction out of range |
| 017 | Wood and stone pickup nodes; consume pickup only after inventory accepts it | Pickup once, no duplication, full bag does not destroy item |
| 018 | Item definitions via Resource, Inventory model as authoritative owner, stacking | Add/remove/stack/full limits tested; no negative quantities |
| 019 | Inventory view and hotbar, read state via events, no gameplay rules in UI | Open/close, item counts sync, keyboard movement unaffected when closed |
| 020 | Connect resource pickup to inventory and chest; polish pickup feedback | Movement, interaction and inventory survive scene transition as designed; no duplicate IDs |
| 021 | Weekly review, all 131 regressions + new coverage, Windows standalone checklist | Debug/build/export no errors, report actual pass counts, manual visual acceptance separately, target v0.3.0-dev |

## Next milestones (tentative, not commitments)
- Week 04: Homestead and Moonroot farming (6 plots; planting, water, harvest).
- Week 05: Greenhaven and Elara (garden, dialogue and shop/store loop).
- Week 06: Greenwood exploration and one Slime encounter; an optional basic combat or avoidance path.
- Week 07: Aethercraft puzzle at the old water channel, return to the garden and see water flowing.
- Week 08: sleep, next day garden changes, save/load at three milestones, playtest all 13 slice criteria.
- Public demo target remains 29/07/2027 per roadmap; adjust later using playtests, not speculative balancing.

## Asset package
- `assets/sprites/environment/greenhaven/`: 12 original AI-assisted environmental PNGs, RGBA, with cleaned alpha and foot anchors listed in `docs/art/greenhaven_assets.json`.
- `assets/tilesets/greenhaven/greenhaven_terrain.png`: 64×64 atlas, 4×4 tiles, each 16×16. Row 0 grass, row 1 dirt, row 2 water, row 3 soil/damp soil/cobblestone/ancient stone. Terrain transitions and seamlessness still need visual review.
- `resources/tilesets/greenhaven_terrain.tres`: draft TileSet, water cells collision layer 1.
- `scenes/world/greenhaven_asset_preview.tscn`: standalone art review scene, open in Godot and run F6; art-only preview; playable version is scenes/world/greenhaven.tscn.
- `docs/art/references/greenhaven_preview.png`: contact sheet only.
- Art source: generated specifically for PixelFantasy using image generation; cropped and resized nearest-neighbor; visual candidate, not approved production art. No reuse of other game assets.

## Gate
Retain existing Wanderer, main startup, old World collision and camera behavior; add Enter Greenhaven button to reach the new map. Do not report technical or visual acceptance unless actually tested. Balance numbers are playtest hypotheses. No land expansion, boss, complex combat, automation or full open world yet.


## Triển khai

Week 03 đã hiện thực toàn bộ Day 015–020 trên nhánh feature/week-03-greenhaven-assets. Day 021 kiểm thử tự động, export và review ghi trong [WEEK_03_REVIEW.md](reviews/WEEK_03_REVIEW.md). Manual F5/Windows và mỹ thuật vẫn là gate riêng.
