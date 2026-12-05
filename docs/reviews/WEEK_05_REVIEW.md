# Week 05 Review — v0.5.0-dev (2026-12-05)

Branch base: Week 04 `2a9b750`. Implemented Day 029–035 in one iteration; technical candidate only.

| Suite | PASS |
|---|---:|
| GameManager | 15 |
| SceneManager | 20 |
| PlayerController | 25 |
| PrototypeWorld | 30 |
| Week01 integration | 20 |
| Week02 visual | 21 |
| Week03 living world | 27 |
| Week04 farming | 32 |
| Week05 NPC | 32 |
| Total | 222 |

- .NET Debug build: 0 warnings, 0 errors. Godot 4.7.2 .NET headless import/smoke exit 0.
- TC-191–222 cover quest acceptance/idempotence, successful and failed transactions, coin/item conservation, assets/collider, proximity, modal lock, button signals, directions, scene roundtrip and repeat dialogue.
- ExportRelease Windows build 0 warnings/errors; Windows Desktop export exit 0. ZIP contains 190 entries and passed unzip integrity test.
- ZIP SHA-256: `b606c05eaac0c7ac1a67dd885165d8b830e05a32c27849c9cfc2191bee7479c5`.
- Actual Windows standalone, F5 visual, manual testing of collision/navigation and subjective art/experience still pending. Not a full vertical slice; no Greenwood traversal, restored water or disk save.
- Next: Week 06 Greenwood and Slime.
