# Weeks 96–100 acceptance · v1.00.0-dev
- 49 new assertions (TC-1714–1762); 1,768 total. 56 scene tests and two separate cold-save probes, all 58 final invocations exited 0 without FAIL/error diagnostics.
- Initial Week 19 completed all 39 checks, then aborted in managed finalization. Explicit scene teardown and GC before engine shutdown resolved that test-harness issue; subsequent whole-suite run succeeded.
- Debug build zero warnings/errors, Windows x64 release export succeeded, and ZIP integrity checks passed.
- All five original palettes now have 16 animation clips and four frames per sequence. Original cardinal art, physics speed and sprite anchor unchanged.
- Inventory drag/drop tested for merge bounds, swap, source stale validation, page/close cancellation, and chest gate. Existing clicking, sorting and save schema remain intact.
- InputMap checks cover analog direction, button actions, controller cancel and inventory routing; movement pad tests cover movement, dead zone, lock/pause release and geometry versus save/menu. Native physical touch/controller and pointer drag evaluation still required.
- Seasonal particle count bounded to 24, redraws capped at 8 Hz, weather/reduced-motion suppress visual effects. No measured FPS claim.
- Existing six-scene First Flow technical flow maintained. Manual Windows standalone verify launch, 720/1080/1440p UI readability, multitouch, controller compatibility, actual frame pacing, save slots and player willingness to continue. This is an internal technical candidate, not an accepted public demo or full game.
