# Week 16 Review — Crafting v0.16.0-dev (2026-12-06)

| Suite group | Passed |
|---|---:|
| 19 preceding main suites | 573 |
| Week 16 crafting TC-586–622 | 37 |
| Separate writer/reader processes (including TC-623–624) | 19 |
| Total | 629 |

All 20 main suites and both independent probes exited 0 with no failures or error/warning lines. Debug build 0 warnings/errors. Tests cover valid and invalid recipe index, missing ingredients, full bag rollback, freed-slot insertion, preview nonmutation, one notification per craft, unique wand across chest and bag, no diagonal/empty/mature watering, ordinary growth and rain, sprite sizes, actual village modal guards, bilingual labels, recipe availability, persistence and cross-region continuity, clock pause and dry ground placement. Cold writer crafts a wand in slot 2, cold reader verifies isolated inventory. Existing schema remains 3. Manual Windows playtest, visual layout, walking route and balance acceptance remain pending. Finite raw materials can be exhausted; renewable gathering is a later prototype.

Windows x64 Release build: 0 errors/warnings; export completed; ZIP integrity passed.
Package SHA-256: `764625447bc91b4b3afafdcb1f65a642c063ed0bf15696ba6e143327fed9b56e`.
