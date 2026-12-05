# Week 20 — Cooking & Food (v0.20.0-dev)

Optional demo prototype: give harvested produce an additional use before forest exploration. No additions to The First Flow quest requirements. All prices/costs and recovery values are playtest hypotheses.

| Day | Implementation |
|---|---|
| 134 | Recipe catalog and food effects |
| 135 | Original cooking hearth and food sprite atlas |
| 136 | Transactional cooking model and UI |
| 137 | Place hearth in Green Meadow, journal marker 10 |
| 138 | Select food, F to eat in adventure; localized prompts |
| 139 | Save allowlist, capacity/HP and blocked input validation |
| 140 | Regression, Windows export and review |

Recipes: 2 Moonroot → Moonroot stew (+2 HP); 1 Sunberry + 1 Moonroot → Sunberry jam (+3 HP); 1 Frostbloom + 1 Moonroot → Frostbloom tea (+4 HP). One output each, no new mandatory quest, no stove purchase or fuel. Available at both house tiers; optional cooking opens modal from external hearth south of cottage. Ingredient transaction succeeds completely or doesn't mutate. Select cooked food from hotbar or bag (close bag first), F consumes one only when HP below max and player can act. Heal capped at 5, no eating when retreating, no changes to combat cooldowns. Existing retreat/rest and forest encounters unchanged. Save schema unchanged: three new item IDs in bag/chest; HP already saved.

Manual: inspect hearth placement/readability, journal marker 10, missing materials and full bag, both languages, buy and harvest crops, cook and select food, venture into Greenwood, test with HP full and after contact, backup/restart.
