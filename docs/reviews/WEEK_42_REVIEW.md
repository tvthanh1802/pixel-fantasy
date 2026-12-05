# Week 42 Review — v0.42.0-dev (2026-12-06)
Pond prerequisite, stocking, three-day reward, harvest once, local state, fish recipe/trade and cold save. Combined regression report: see Week 42 review. Manual Windows acceptance pending.

- 56/56 focused checks TC-1302–1357 pass, four separate-process checks TC-1358–1361 pass.
- Full regression: 44 main suites and two cold probes all exit zero, 1366 PASS. One intermittent Godot Mono GCHandle exception during existing Week 23 scene transition; three focused reruns completed without errors or warnings. Keep under observation in manual Windows playtest.
- Debug and ExportRelease builds: zero compiler warnings/errors; Windows export and ZIP integrity verified.
- Candidate SHA-256: `b9e9333ef76f5b15234bd8ae8d69db91c1b6d0f61deea2f32f55db4a53e6bdf3`.
