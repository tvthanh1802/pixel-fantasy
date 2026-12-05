# Week 18 — Homestead Upgrade (v0.18.0-dev)

Scope: optional demo prototype, not a new mandatory quest. Hearthright already grants Green Meadow; investment renovates that existing plot, not a purchase of other land. Follow GDD tiers 1–2 only. Balance costs are a hypothesis until player testing.

| Day | Implementation |
|---|---|
| 120 | Define tier rules, capacity and upgrade transaction. |
| 121 | Generate new cottage and land-board sprites. |
| 122 | Model 12 plot capacity, guard locked plots; preserve starter 6. |
| 123 | Add six scene plots and clickable land board, map marker 9. |
| 124 | Bilingual land-management panel, live requirements and explicit confirmation. |
| 125 | Extend save records and validate tier, slot count, rain and wand. |
| 126 | Regression and separate-process restart, Windows export, review. |

Upgrade: Homestead (6 plots) → Cottage (12 plots), 30 coins + 12 wood + 8 stone in bag. Two-click confirmation, instant construction, no quest gate, no loss of existing crops and no repeated purchase. House art changes with same footprint and collider. The 3-column grid extends from two to four rows; the wand waters the selected plot and immediate orthogonal neighbours (max 5 in a larger grid). Rain hydrates growing crops across the active grid. Starter seeds still six once per adventure. No auto-given upgrade seeds, no tier 3 or additional land sale yet.

Save schema 3 optional Tier defaults to Homestead; validate active count (6/12) and the crop states. Schema 1/2 remain starter only. Preserve three independent profile paths and backups. New saves are intended for current/future builds, not downgrades.

Manual: map marker 9 near home, open E, verify unavailable costs, gather/sell materials, retry with enough, cancel confirmation and reopen, purchase once, inspect house/12 tiles, plant/water/harvest added plots, sleep/rain/wand, open same save after restart and switch to a starter slot. Check both languages at 640×360 logical viewport, collision/navigation and subjective art.
