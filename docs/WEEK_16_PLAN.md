# Week 16 — Crafting foundation (v0.16.0-dev)

Scope: optional demo prototype in Greenhaven, no new mandatory quest or combat gates; Garrick preserves ancient-tool knowledge (World Bible). The First Flow remains unchanged. Costs and area-of-effect are hypotheses pending manual playtest.

| Day | Work |
|---|---|
| 106 | Design three recipes and stable item IDs; audit inventory/save. |
| 107 | Generate six original sprites; import nearest-neighbour artwork. |
| 108 | Atomic inventory exchange, costs and capacity preview. |
| 109 | Garrick and workbench, actual scene collider and map marker. |
| 110 | Bilingual workshop panel; craft feedback; input/modal protection. |
| 111 | Watering wand action, same growth rules; inventory save/restore. |
| 112 | Regression, separate-process save probe, review and Windows export. |

Recipe hypothesis: 2 wood → 1 wooden plank; 2 stone → 1 stone fitting; 1 plank + 1 fitting → 1 watering wand. Wand in bag waters selected growing plot plus orthogonal growing neighbours (maximum four), no additional growth. One craftable wand across bag/chest. Materials gathered in existing regions are finite in this candidate; selling every material can prevent crafting, not story progression. Gathering renewal/economy expansion deferred. No recipe unlocks, currencies, or save schema changes.

Manual acceptance: enter Greenhaven, gather 2 wood and 2 stone, visit Garrick/workbench south of the village path using Journal marker 6, craft all recipes, verify inventory icons and status feedback, water adjacent crops, store wand then test ordinary watering, save/restart and test bilingual layout. Test failure with full inventory and ingredients insufficient. Try opening map/settings/bag while crafting; close via Escape. Compare weather and day progression.
