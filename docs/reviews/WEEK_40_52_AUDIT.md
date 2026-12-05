# Audit · Weeks 40–52 — v0.52.0-dev
## Completed improvements
| Area | Finding | Resolution |
| --- | --- | --- |
| Fishing | Cast inventory event could observe an uncommitted daily stamp | Exchange with notification deferred until stamp is set; reentrant regression TC-1427 |
| Animal economy | Duck pastry raw ingredients sell for 40c total | Pastry sale 46c (provisional margin +6c) |
| Shop and kitchen | Nine and three pages make one-direction navigation cumbersome | Previous buttons, wrap around, active-page transaction guards |
| Map | 17 island markers can crowd labels | Compact numbered badges matching bilingual legend |
| Greenhouse | Rain and adjacent wand/helper could water between zones | Dedicated three-plot range, season override only indoors, no weather/wand cross-zone effects |
| Persistence | New dependencies could produce invalid saves | Pond before duck, island before greenhouse/gathering/deliveries, surveyed before restored lighthouse and both lighthouse + greenhouse before emitter; exact plot lengths and bounded progress |
| Economy integrity | Duplicate daily/weekly production or rewards | Pending batches, harvest and cast guards, week bitmask, full bag/missing material/coin limit rejection |
## Test evidence
- 47 main suites plus two separate-process cold probes, all exit 0; 1442 PASS, 76 new checks TC-1362–1437.
- No errors/warnings in final engine test logs. Debug build 0 errors/warnings.
- New integration tests cover visible art state, English/Vietnamese, input lock, Next/Previous pages, old compatible save fields, corrupt saves rejection, daily and weekly rewards.
## Remaining priorities (manual acceptance; not claimed as done)
1. P0: real Windows hands-on test of the entire island unlock-to-emitter loop, including movement, controller/mouse and language layout. A headless suite cannot prove visual quality or fun.
2. P1: storage pressure — 16 bag + 16 chest slots are increasingly limiting; plan expandable/paged chest and save migration rather than silently changing capacity.
3. P1: measure actual economy, travel time, crop/feed costs and weekly reward rates by playing several in-game weeks. Prices and time values are hypotheses, not confirmed balance.
4. P1: expand island geography or move greenhouse into a dedicated interior as scope grows; avoid dense sprite/marker collisions, add actual building collision and ambient animation.
5. P2: richer fishing (optional skill-based interaction), animal animation/audio and more varied orders. Keep the original First Flow main quest independent.

## Windows package
ExportRelease build 0 warnings/errors; ZIP integrity verified. SHA-256: `52297625e523aa47fad97d3ac4a2c622029d959df969333d3d96fac547d685ed`.
