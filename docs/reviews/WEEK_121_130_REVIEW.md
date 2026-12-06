# Weeks 121–130 • Frostlands and Spirit Lantern Fair

Technical candidate v1.30.0-dev, 2026-12-06.

## Implemented
- Four seasonal offerings with atomic cost and coin reward, annual renewal, permanent visible lanterns. Fair appears after First Flow, with no effect on mandatory story progression.
- New playable Frostlands region, 48×28 tiles, deep ice collision, snowy firs, three reading points and a crystal archive core. Original pixel sprites, tile atlas and quiet synthesized wind.
- Access from Mistwood after the echo delivery. Two Mistleaf and three stone repair the pass; return near the gate.
- Three separate archive clues, safe sequence reset, UI-only solving at the core, persisted partial progress, restored core glow and one-time archive exhibit/reward in Greenhaven.
- Bilingual panels and prompts, dynamic map landmarks, tracked quest target, 8 Hz snowfall with reduced-motion guard.
- Save schema 3 optional extension, new game reset and preflight of invalid progression. Prior saves load without new fields.

## Evidence
- Debug compilation: 0 warnings, 0 errors.
- 61 focused assertions (TC-1818–1878) for seasonal offerings, scene transitions, map, puzzle, save, legacy compatibility, animation and one-time reward.
- Full regression: 1,883 PASS across 58 scene tests and two cold runs; all 60 processes exit zero, no error/warning/failure diagnostics.
- Windows release export completed; archive verification passed (EXE, PCK and .NET assembly included).
- Offerings, unlock costs and rewards are provisional balance hypotheses.

## Outstanding hands-on acceptance
The 13 inherited acceptance items are not certified by headless tests. Windows launch, rendered visual quality, performance, hardware input, accessibility and the actual player experience need hands-on playtest. This remains an internal technical candidate, not a full game/public demo.
