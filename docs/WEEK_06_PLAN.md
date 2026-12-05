# Week 06 — Greenwood & Combat (Day 036–042)

Base: Week 05 `620db90`. Vertical slice: enter Greenwood, pick up resources, encounter or avoid one Slime, locate the dormant water channel, return to Elara. No restoration until Week 07. No graphic combat, no equipment system, no permanent loss; retreat to Greenhaven at zero HP.

| Day | Work | Acceptance |
|---|---|---|
| 036 | Map plan and canonical quest | Two-way connection, source location, no restoration |
| 037 | Original forest asset atlas | Six isolated pixel sprites |
| 038 | Greenwood environment and collision | Walkable route, resources and river boundary |
| 039 | Slime behavior, HP and sword | Chase, leash, cooldown, facing, feedback |
| 040 | Exploration and quest discovery | Optional combat, inspect channel, report to Elara |
| 041 | Session and regression tests | No duplicate pickups, persistent discovery and Slime |
| 042 | Technical review/export | Build and test when .NET toolchain available |

Combat tuning hypotheses: 5 player HP, 3 Slime HP, 0.45s swing cooldown, 1s contact invulnerability, 28px attack reach. Greenhaven restores HP. Slime stays defeated until a new session. Bag opens a modal that pauses the encounter.
