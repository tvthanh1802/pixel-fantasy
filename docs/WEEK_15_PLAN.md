# Week 15 — Weather & environmental atmosphere
Scope: The First Flow / demo weather foundation. No new region, resource gates, damage, or quest restrictions.

| Day | Deliverable |
|---|---|
| 099 | Stable per-season calendar weather and tomorrow forecast |
| 100 | Rain auto-watering and rain-at-planting; no double crop growth |
| 101 | Cloud/rain tint respecting day/night and lamp lighting |
| 102 | Scene-owned rain overlay, original puddle sprites and loop |
| 103 | English/Vietnamese HUD, journal forecast, reduced motion |
| 104 | Save compatibility and integrated weather tests |
| 105 | Regression, Windows package and report |

Sunny/cloudy/rainy are deterministic per absolute day, shared across both maps and save slots. Initial five days are dry (tutorial), day 6 rain. Seasonal patterns are playtest hypotheses, not final balance. Rain is day-long, hydrates growing plants on rollover and planting; past day's hydration alone drives growth. Existing save schema 3 remains; restore normalizes only dry growing plants if the saved day is rainy. No offline weather progression. Journal shows today and tomorrow, except at calendar limit.
