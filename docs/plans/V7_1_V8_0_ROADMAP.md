# PixelFantasy V7.1–V8.0 — The First Flow: From Alpha to Playable Beta Candidate

Base: integration/v7.0-playable-demo-rc, freeze the verified head before work starts. All seven contributors branch from the same SHA. V8.0 remains an internal candidate until real playtest, visual and hardware gates pass. Canon: WORLD_BIBLE, GDD, VERTICAL_SLICE. Keep 14 days/season, 56 days/year, Hearthright and Greenhaven safe. No mandatory boss for basic homestead. No new large region before completing First Flow.

## Work packages
| AI | Milestones | Branch | Owns and delivers |
|---|---|---|---|
| 00 | V7.1, V7.8 | feature/v7.1-7.8-production-character-art | Original action sprites for farming, mining, fishing and combat, four directions; compatible body/hair/clothes/tool overlays; Elara/Garrick/Lyra/Alden expressive portraits. Prioritize readable silhouettes and actual live animation over generic transformed poses. Preserve 32px cell/pivot or explicitly migrate all dependent layers. |
| 01 | V7.2, V7.8 | feature/v7.2-7.8-ui-accessibility | Screen-by-screen audit; compact gameplay HUD, persistent menu UX, Meadow UI, visible crafting requirements, navigation and focus, bilingual layout, touch targets, noninteractive modal fade. Actual screenshot matrix for 720p/1080p/1440p/4K; no text baked in art. |
| 02 | V7.3, V7.7 | feature/v7.3-7.7-combat-exploration | Distinct blade/bow/staff feel, charged shots and impact/hitbox accuracy; readable foe states, stamina/cooldown balancing, guardian recovery, regional training encounter. Preserve noncombat routes and safe areas. |
| 03 | V7.4, V7.8 | feature/v7.4-7.8-cinematic-audio | Original/licensed music and Foley, smoother cinematic/audio transitions, readable weather and time lighting, accessibility, post-restoration river sound. Preserve reduced-motion; do not falsely certify generated placeholder scores as final. |
| 04 | V7.5, V7.7 | feature/v7.5-7.7-first-flow-story | Meaningful Water and Wood puzzle interactions, NPC route finding and four NPC reactions, personal tasks, journal and tutorial hints. Specify canonical birthdays or keep them explicitly provisional. Other leyline puzzles are stretch only. |
| 05 | V7.6, V7.7 | feature/v7.6-7.7-world-homestead | Upgrade Greenhaven, Greenwood, Ancient Mine and Meadow; coherent tiles/lighting and entrances; actual interior integration; bounded placement grid with collision, preview, undo and save; daily resource rewards verified. One optional parcel only. |
| 06 | V7.9 | feature/v7.9-beta-quality-gate | CI, cross-module contract tests, real saved-profile migration, hardware profiling, performance and accessibility validation, build packaging and evidence. No publish without acceptance. |

## Contract / order
- AI00 owns character presentation; AI02 publishes authoritative action state, never writes sprite atlas; agree action enum/frame/pivot early. AI03 owns audio and lighting, AI05 geometry/collision/terrain, AI04 NPC scheduling and quest state, AI01 UI data readers only. AI06 owns shared QA and save validation, coordinates optional fields with model owners.
- AI04 and AI05 agree on quest triggers and return-to-Greenhaven visual outcomes before building; AI02 coordinates encounter rewards with economy; all prices and timing are hypotheses pending playtest.
- Stage A V7.1–V7.6: independently ship functional packages, tests and asset source notes.
- Stage B V7.7: join gameplay loop and balance; V7.8: screenshot/visual UI-art pass.
- Stage C V7.9: integrated regression and measured target-machine testing. Target V8.0 integration/v8.0-playable-beta-rc, no direct main pushes.
- For each package: baseline SHA, branch HEAD, change summary, screenshots if possible, asset manifest (source/license, geometry, pivot, runtime path), reproducible tests and remaining blockers. A mockup alone is not completion.

## Playable acceptance
A player can finish six First Flow scenes, recognize the restored water and Elara response, sleep, reopen save and voluntarily start another day. Save/reload before/after water restoration and after sleeping; replay trips without duplicate rewards. Meadow is optional and must preserve currency/material consistency and free movement. Target demo 3–5 hours; do not claim verified playtime until observed.
Technical: all prior and new suites pass, build warning-as-error zero, no missing resources, no duplicate localization, no save regressions, no duplicate subscriptions. Manual: 120 minutes active play on Windows; record FPS/p95/p99, RAM, VRAM, display and input matrix and visual/audio/license signoffs. Target 60 FPS on specified hardware, not a guarantee. Use copied real V4–V7 saves only. Internal QA package may be shared privately; no public release until explicit approval.
