# V7.1 visual contact sheets (not runtime assets)

Review-only images derived from the exact project PNGs inherited from 0579bfa and refreshed from 50c8947 plus the Lyra expression update; generated with `tools/preview_v71_art.py` using nearest-neighbor enlargement. The 105 runtime PNGs and their hashes, provenance, geometry and licensing remain in [V71_PRODUCTION_ASSET_MANIFEST.json](../../V71_PRODUCTION_ASSET_MANIFEST.json). No new third-party artwork, no separate license; repository terms and original provenance apply. These images are excluded from Godot imports by .gdignore.

- [Action contact sheet](01_actions.png): male/female, six actions, 4 directions and 4 phases, one contact phase enlarged.
- [Wardrobes](02_wardrobe.png): both genders, spring/summer/autumn/winter, front/back.
- [NPC portraits](03_npc.png): 4 NPCs × neutral/happy.
- [Icons](04_icons.png): 58 inventory PNGs.
- [Environment](05_environment.png): 7 reconciled sprites, native dimensions printed.

These are review boards, not screenshots, and not a visual acceptance of V7.8. The separate AI-generated concept boards shown to the project owner are inspiration, not machine-ready sprite atlases and are not runtime assets.

## Follow-up Alden refinement
The original five boards were created for the 0579bfa handoff; the NPC board is refreshed to include both latest expression updates. [Alden source](alden_source.png) is a new original generated illustration, not a runtime sheet; [Alden 64px comparison](06_alden_production.png) shows the exact final 64×64 expressions. Source is imported with `tools/import_v71_alden_portraits.py`. The other three NPC pairs were not overwritten by the Alden refinement. The follow-up replaces only the two Alden PNGs, preserving dimensions and UI pivot; see the linked production manifest for their revised provenance.


## AI00 continuation: extended exact-frame matrices
- [Male / life actions](07_male_life.png) and [male / combat and upgrades](08_male_combat.png).
- [Female / life actions](09_female_life.png) and [female / combat and upgrades](10_female_combat.png).
- [Lyra expression comparison](11_lyra_production.png): revised closed-eye smile; same hair, pose, costume and 64px canvas.
- All 17 actions for each gender, four directions and four phases, 2× integer preview of the classic wardrobe. The matrices are not new runtime atlases.
- Reproduce generated boards: `python tools/preview_v71_art.py --output docs/art/references/v71_review`. The separate Alden source and comparison are retained as-is. The manifest lists each review image and SHA-256.
