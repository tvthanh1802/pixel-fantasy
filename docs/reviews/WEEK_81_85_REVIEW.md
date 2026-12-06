# Week 81–85 acceptance · v0.85.0-dev
- TC-1588–1618: 31 new passed.
- Full suite: 1,623 assertion passes, 53 test scenes and 2 cold-save probes.
- Week 03 had an engine managed-resource finalization crash after all 27 assertions. Explicitly free the current world and await two process frames before quitting test runner; isolated rerun passes cleanly. No production teardown changes.
- Debug and ExportRelease: zero warnings/errors. Windows x64 export and ZIP CRC verification passed.
- Save schema unchanged. Visual motion settings respected; no equipment stat changes or forced slot overwrite.
- Pending manual Windows playtest: inspect terrain at 720/1080/1440p, verify Gear touch targets and Vietnamese text, assess frame pacing on low-end hardware and verify warning circle readability.
