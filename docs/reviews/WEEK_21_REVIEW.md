# Week 21 Review — NPC Friendship v0.21.0-dev (2026-12-06)

| Group | Passed |
|---|---:|
| 24 prior main suites | 791 |
| Week 21 main (TC-814–857) | 44 |
| Independent cold writer/reader (including TC-858–859) | 29 |
| Total | 864 |

All 25 main suites and independent cold writer/reader exited zero, with no failed cases or engine errors/warnings. Debug build: 0 warnings/errors. Coverage verifies daily conversation and gift limits, independent NPC state, exact points and item consumption, unavailable/max behavior, atomic notification, rank changes, keyboard action and modal locking, both languages, legacy omitted fields, invalid future stamps, next-day actions and backup/restart/profile isolation. Existing E action still opens workshop or Elara quest/trade; social additions do not introduce compulsory tasks.

Two original UI sprites and existing NPC portraits. Friendship is a platonic, optional community system without decay, penalties, or romance.

Manual Windows acceptance remains open: readability at 640×360 and large dialogue, visual quality, proximity and interaction feel, gifting feedback, and balance. See Week 21 plan.

ExportRelease build: zero warnings/errors. Windows x64 export and ZIP integrity passed. SHA-256: `5d037af20c89703dca96af1ef6c2b71655655150089bb7bad10edac8a51ddc0d`.
