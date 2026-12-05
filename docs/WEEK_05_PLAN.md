# Week 05 — Greenhaven & NPC (Day 029–035)

Base: Week 04 candidate `2a9b750` (190 checks). Scope: The First Flow, Elara the seed keeper, dry research garden, dialogue, small trading loop. Greenwood and channel restoration are deferred to Week 06–07; no disk save or full economy. Coin prices are playtest hypotheses.

| Day | Work | Acceptance |
|---|---|---|
| 029 | Canon, Elara design, quest states | Dry channel and source in Greenwood; no premature restoration |
| 030 | Original sprite atlas, portrait, garden props | Nearest filtering, 32px NPC, portrait, transparent props |
| 031 | Elara scene, collider, direction and idle | Talk within 24px; face player; no obstruction to farm |
| 032 | Dialogue and modal input | Portrait, quest acceptance, repeat dialogue, Escape / E |
| 033 | Seed shop and selling | Coins, seed purchase, Moonroot/wood/stone sale, failure atomicity |
| 034 | Quest persistence and regression | Scene round-trip retains coins, bag and quest stage |
| 035 | Review and build | Regression suite, export v0.5.0-dev Windows candidate |

## Play loop
Enter Greenhaven → approach Elara near the dry trough → E → accept The First Flow → see objective to investigate Greenwood → trade seeds or sell harvested crops/resources → return to farming. E advances dialogue, Escape returns from shop/closes dialogue. Quest and coins persist while the game is open. Next: Greenwood exploration, Slime encounter and source location in Week 06.
