# Week 19 — Crop Variety (v0.19.0-dev)

Optional demo prototype towards six crop types in the GDD; The First Flow remains centered on Moonroot. Balance hypotheses pending playtest.

| Day | Implementation |
|---|---|
| 127 | Crop catalog, seasonal suitability, growth model |
| 128 | Original seed, crop and growth-stage sprite atlas |
| 129 | Hotbar/bag selection and distinct plot rendering |
| 130 | Elara seasonal seed shop, separate page |
| 131 | English and Vietnamese, contextual prompts |
| 132 | Save migration and malformed-state validation |
| 133 | Automated regression, export and review |

Moonroot: all seasons, 2 watered days, buy 3/sell 6. Sunberry: spring/summer, 3 watered days, buy 4/sell 10. Frostbloom: autumn/winter, 4 watered days, buy 5/sell 14. Harvest gives one crop and returns one seed. Planting outside suitable seasons is rejected with no consumption; existing crops pause growth until suitable weather season, no death or loss. Last watered day of the outgoing season counts. Moonroot remains fallback when a non-seed slot is selected; select another seed from hotbar or bag. Save schema 3 accepts old plots with omitted Kind/Growth (Moonroot); new plots validate progression. No additional land tiers.
