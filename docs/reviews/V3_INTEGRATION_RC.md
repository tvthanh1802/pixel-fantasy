# V3.0 integration candidate — Bright Cozy

Status: incomplete handoff, not certified V3.0. Keep release metadata at 2.60.1-dev until all owners hand off and QA clears.

| Workstream | GitHub input | Integration |
| --- | --- | --- |
| Bright Cozy preview | ad05b64 | Base, retains title/pause and explicit sky/wood/moss HUD skins |
| AI 01 | 07dac33 | Merged global botanical theme, Noto fonts and framework/showcase |
| AI 02 | not found | Bright Cozy HUD fallback; dedicated handoff required |
| AI 03 | not found | Bright Cozy title/settings/pause fallback; dedicated handoff required |
| AI 04 | 947ef78 | Merged batch purchase/crafting, search and transfer mode |
| AI 04 duplicate | d6041ba | Selectively ported store-matching and atlas presentation; do not blindly merge competing transaction logic |
| AI 05 | 1c554be | Merged living world and seasonal art |
| AI 06 | 3f73bbc | Merged QA runner, stress tests, CI, save protection, animation optimization |

V3.1 audio work is out of scope and remains untouched. Main remains unchanged.

Conflict resolution: retain Bright Cozy compact HUD and pause ownership; keep shared theme as default, retain explicit HUD variants; use atomic batch recipe/trade logic from V2.9.3 and protect first eight hotbar slots during matching-item transfers. Normalize test markers and enforce explicit regression floors.

Release gates still required: identify AI 02 and AI 03 exact remote refs, reconcile remaining duplicate gameplay UX, full automated QA, rendered 720p/1080p/1440p/4K, physical touch and Windows launch, legacy saves, frame-time/RAM profiling.
