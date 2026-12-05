# Week 23 — Ancient Mine (v0.23.0-dev)

Optional demo exploration expansion from World Bible/GDD. Restore no mandatory part of The First Flow; the first mine trip returns two copper ore and one Aether crystal, enough for a visible workshop lantern. Prototype safe chamber only, no new enemy yet. Recovery, yield and recipe values are playtest hypotheses.

| Day | Implementation |
|---|---|
| 155 | Map layout and route to/from Greenhaven |
| 156 | Six original pixel sprites and four-tile mine terrain atlas |
| 157 | Two renewable copper veins and one Aether vein |
| 158 | Scene, collision, lights, inventory, clock, region journal |
| 159 | Garrick recipe and visible lantern at workshop |
| 160 | English/Vietnamese, region checkpoint and migration |
| 161 | Regression, cold persistence, export and review |

| Resource | Sites | Recovery | Hand yield | Pickaxe yield |
|---|---:|---:|---:|---:|
| Copper ore | 2 | 3 days | 1 | 3 |
| Aether crystal | 1 | 4 days | 1 | 3 |

Greenhaven's southeast MineGate is landmark 12. E enters; E at VillageExit returns to Greenhaven. Mine layout is two large chambers connected by a passage, with impassable stone walls, cool underground tint, cyan lanterns and no outdoor rain effects. Clock follows the same farm calendar; modal locks pause time. Rest, combat and quest behavior elsewhere unchanged.

Garrick's second workshop page has Aether lantern (2 copper + 1 Aether crystal), unique across bag and chest, automatic display at workshop when owned. No recipe gate, no required tool, no new prices. Save uses existing schema 3 region ID, stable item IDs and gathering stamps.

Manual: visit the mine on foot, check wall collisions and camera, tile readability and lighting, bilingual journal, resource pickup and recovery, crafting display at different times of day, save inside mine and restart. 
