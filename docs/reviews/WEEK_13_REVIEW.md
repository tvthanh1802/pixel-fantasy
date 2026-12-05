# Week 13 review — v0.13.0-dev (2026-12-06)

| Group | Checks passed |
|---|---:|
| Previous 16 main suites | 468 |
| Week 13 adventure profiles | 32 |
| Separate-process writer / reader | 15 |
| Total | 515 |

All 17 main suites and both cold probes completed with no assertion failures. TC-475–506 cover default legacy slot path, isolated checkpoint/backup, invalid selection, empty/damaged/recoverable preview, title and Settings modal, localization, recovery, explicit overwrite, scene return selection, continue and fresh character creation. TC-507–510 prove separate files survive process restart. No game-save or preferences schema changes. Debug and Windows ExportRelease compile without warning/error. Manual Windows playtest and review of long names / text clipping are not yet verified.

Windows export and ZIP integrity verification succeeded. SHA-256: `62f7232b8b230ca5e757e023d324a7b822a46df0bfaa07f95a556f1855176a68`.
