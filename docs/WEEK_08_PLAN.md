# Week 08 — Vertical Slice & Save/Load (Day 050–056)

Base Week 07 `300e178`. Finish The First Flow technical candidate; validate three milestones and protect player progress. No larger demo content, cloud save, multiple slots or new factions.

| Day | Work | Acceptance |
|---|---|---|
| 050 | Snapshot schema | Inventory slots, pickup IDs, plots, calendar, coins, quest, runes, reward, HP, region |
| 051 | Save / load service | Validate entire data before applying, atomic local save, report malformed/incompatible data |
| 052 | Title menu | Original generated background, New adventure, Continue, Quit |
| 053 | In-game Save / Menu | Explicit overwrite and leave confirmation, no save while in modal |
| 054 | Milestone tests | Before restoration, restored source, next-day garden; actual separate-process file roundtrip |
| 055 | Regression / acceptance | End-to-end automated flow, manual playtest checklist |
| 056 | Export candidate | Windows x64 v0.8.0-dev with ZIP integrity, review |

Save slot: `user://first_flow_v1.json`. Resume at safe spawn of saved region instead of exact position. Cooldowns and Slime position reset, health and defeat status persist; Greenhaven heals as before. New adventure resets RAM, leaves previous disk save until explicit overwrite. Save is manual.
