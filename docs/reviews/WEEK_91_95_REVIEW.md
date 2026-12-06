# Weeks 91–95 acceptance · v0.95.0-dev
- 48 new assertions passed, 1,719 total across 55 scene tests and 2 cold-save probes.
- Week 11 initially exited 139 after all 32 successful assertions, with managed texture references at engine shutdown. Added explicit world disposal and managed cleanup in the test harness; isolated rerun exited 0 with no errors. All other initial test runs exited 0.
- Debug compiled with no warnings or errors; Windows x64 export succeeded and ZIP integrity verified.
- Existing outfit IDs and old save records remain supported. Rank spend cannot exceed earned points; each rank capped at two. Action effects follow successful transactions, and reduced motion stays supported.
- Dodge and ward are optional and preserve encounter collision, recovery and quest gating. No changes to map collision from decorative terrain.
- Manual Windows gameplay, visual acceptance across resolutions, physical touch and FPS measurements remain pending.
