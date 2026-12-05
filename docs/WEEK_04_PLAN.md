# Week 04 — Homestead & Farming (Day 022–028)

Base: `09da049`, v0.3.0-dev technical candidate; 158 prior checks. Scope: The First Flow, Homestead tier with six plots. No land purchase, open world, economy, weather or full day-clock. Calendar remains 14 days/season, 56 days/year. Growth and stack numbers are playtest hypotheses.

| Day | Work | Acceptance |
|---|---|---|
| 022 | Original cottage, seed, watering can and Moonroot stage sprites | Correct PNG alpha and alignment, same 16px tile scale. |
| 023 | Six plot nodes and starter seed stock | Six unique IDs, initial 6 seeds in storage chest once per session. |
| 024 | Planting and watering | Seed is consumed only on successful planting, water once per day. |
| 025 | Rest and calendar | E at cottage advances day; watered crop grows one stage; dry crop stays. |
| 026 | Harvest and inventory transaction | Mature plant grants 1 root and 1 seed atomically; full bag never consumes crop. |
| 027 | UI, visuals, persistent session state | Wet/dry soil, stage sprites, date label, farm retained across scene transition. |
| 028 | Regression, review and Windows export | Prior 158 + new farm tests; actual evidence, manual acceptance pending. |

## Playable loop

Enter Greenhaven → E near chest, click seed stack into backpack → E next to plot to plant → E again to water → E at cottage to rest → water again → rest → harvest mature Moonroot → replant. Watering can is a built-in prototype tool with unlimited water, not an inventory equipment system. Date advances only on rest. State persists in the session, not on disk.

The return-to-village Aethercraft change and Elara response are deferred to later weeks; farming provides a reason to return after future expeditions.

Next: Week 05 — Greenhaven NPC & dialogue (Elara, garden, simple interaction and trade scope).
