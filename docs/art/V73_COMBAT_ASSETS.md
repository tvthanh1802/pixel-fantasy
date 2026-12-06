# AI02 V7.3 combat asset manifest

| Runtime path | Source | License | Geometry / pivot | Runtime |
|---|---|---|---|---|
| assets/sprites/combat/practice_dummy.svg | Original AI02 authored pixel geometry, no external reference | Project-owned original; same terms as project assets | 32×32; bottom center (16,30); opaque palette pixels and transparent background | Lost City TrainingDummy, FrontierWorld.Target |

All prior combat effects remain unchanged. No character atlas writes. Colors from PALETTE_BRIGHT_COZY.json.

## V7.3 visual finish
All files below are original AI02 authored integer-pixel SVG geometry, project-owned under project asset terms; no external images. Nearest scaling and transparent background. Palette: PALETTE_BRIGHT_COZY.json.

| File (assets/sprites/combat/) | Canvas | Pivot | Runtime |
|---|---|---|---|
| state_patrol.svg | 16×16 | center | EncounterIndicator patrol |
| state_pursue.svg | 16×16 | center | EncounterIndicator detection |
| state_return.svg | 16×16 | center | EncounterIndicator retreat |
| state_recover.svg | 16×16 | center | EncounterIndicator recovery |
| guardian_restored.svg | 32×32 | center | FrontierWorld restored Guardian |
| practice_floor.svg | 48×48 | center | Lost City training floor |


## Replacement AI02 — field style visuals
All three icons are original hand-authored integer pixel SVG, transparent, 16×16, center pivot; colors taken only from the approved 32-color palette. No licensed third-party material, no sprite atlas modification. Project-original artwork, under repository terms; no independent public redistribution license is asserted.

| File | Runtime use |
|---|---|
| assets/sprites/combat/style_blade.svg | Greenwood TrainingDummy/PracticeStyle and Frontier style button |
| assets/sprites/combat/style_bow.svg | Greenwood TrainingDummy/PracticeStyle and Frontier style button |
| assets/sprites/combat/style_staff.svg | Greenwood TrainingDummy/PracticeStyle and Frontier style button |

Existing practice_dummy.svg and practice_floor.svg are reused for Greenwood; guardian_restored.svg is reused in Ancient Mine after calming. Existing arrow, charged_arrow, aether_orb, charged_orb and impact assets remain referenced by combat effects. The generated concept images shown in chat are original AI-assisted visual references, not pixel-exact runtime sheets or collision maps; they are not bundled into the repo or claimed palette-validated production assets. AI00 owns the actual character atlas.
