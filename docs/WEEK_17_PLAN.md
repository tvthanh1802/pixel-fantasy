# Week 17 — Gathering & Resource Economy (v0.17.0-dev)

Scope: demo foundation, optional to The First Flow; keep living trees, original one-time pickups, quest and combat unchanged. Sustainable renewal is consistent with Aetheria's environmental balance theme. Numerical values below are hypotheses until hands-on playtest.

| Day | Implementation |
|---|---|
| 113 | Define four renewable sites and recovery calendar, preserving original pickups. |
| 114 | Generate six original sprites for resources and tools. |
| 115 | Atomic material grant, cooldown, save migration. |
| 116 | Place sites in Greenhaven and Greenwood; interaction prompt, map markers and effects. |
| 117 | Add gathering axe and pickaxe to Garrick's second crafting page. |
| 118 | Elara purchases processed resources; UI translations. |
| 119 | Full regression, cold restart, Windows candidate, review. |

Balance hypothesis:
- Deadwood: 2 game days to recover; slate deposit: 3 game days. Each region has one of each.
- E gathers 1 raw item without a tool; carrying the matching tool yields 3. Tools aren't consumed and aren't weapons; they're optional.
- Each tool costs 1 plank + 1 fitting (2 wood + 2 stone). Inventory and chest prevent duplicate crafting. Existing watering wand retained.
- Elara pays 2 coins per wood/stone, 5 per processed plank/fitting (1 coin margin over raw components), seed 3, Moonroot 6. Tools cannot be sold.
- A full bag causes no cooldown or loss. Cooldowns time only through the saved in-game day, not wall-clock time or reentry. No penalty for waiting.
- Old snapshots missing Gathered default to all four new sites available; old collected pickups stay consumed. New snapshots are intended for v0.17 onward, not downgrades.

Manual acceptance: use Map journal markers 7/8 in village, 3/4 in forest; gather and see depleted sprites, check prompt and sound, sleep until renewed, make tools using second recipe page, verify matching tool in bag vs chest, sell components, save and restart before recovery. Test both languages, full-bag rejection and actual routes/visual quality.
