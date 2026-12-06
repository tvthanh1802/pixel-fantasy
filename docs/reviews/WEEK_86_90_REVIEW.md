# Week 86–90 acceptance · v0.90.0-dev
- TC-1619–1666: 48 new passed.
- 1,671 assertion passes, 54 test scenes and 2 cold-save probes.
- Week 01 repeated engine finalization failure after all 20 checks; teardown now frees current world and collects unreachable managed wrappers before engine quits. Isolated rerun passed. Central button interpolation removes managed Tween allocations and all new tint checks pass.
- Debug and ExportRelease compile cleanly. Windows x64 ZIP tested for integrity.
- Legacy snapshots with no Mastery record read as zero XP; malformed negative XP rejected. Gameplay locks prevent spell use before quest unlock or through an obstacle.
- Manual acceptance remains: real Windows gameplay, 720/1080/1440p visual legibility, physical touch, frame pacing and spell balance. No measured FPS claim.
