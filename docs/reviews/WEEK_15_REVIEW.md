# Week 15 Review — v0.15.0-dev (2026-12-06)

| Group | Checks passed |
|---|---:|
| Previous 18 main suites | 537 |
| Week 15 weather | 36 |
| Separate-process writer/reader | 17 |
| Total | 590 |

19 main suites and both independent-process probes completed without assertion failures. TC-549–584 cover seasonal distribution, first five dry days, forecast, calendar limits, rain hydration on rollover and planting, mature/empty exclusion, no double growth, composite tint, save/read, original resource loading, loop/mixer configuration, reduced motion, localized clock/journal/guide, both region transitions and backup. TC-585 verifies sunny and rainy slots across restart. Debug build 0 errors/warnings. Headless verification does not establish subjective graphics or sound quality; standalone Windows acceptance remains open.

Release build and Windows x64 export completed; ZIP integrity check passed.
Package: PixelFantasy-v0.15.0-dev-windows-x64.zip.
SHA-256: `a8eb0b7846062474f7f5e1de0ca49213b656fb4eab363cba9c8a905a76fc62eb`.
