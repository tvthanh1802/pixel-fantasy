# V7.1 visual contact sheets (not runtime assets)

Five review-only images derived from the exact project PNGs in commit 0579bfa9858dff06201e758b6c9becfaa8df0bfd; generated with `tools/preview_v71_art.py` using nearest-neighbor enlargement. The original 105 runtime PNGs and their hashes, provenance, geometry and licensing remain in [V71_PRODUCTION_ASSET_MANIFEST.json](../../V71_PRODUCTION_ASSET_MANIFEST.json). No new third-party artwork, no separate license; repository terms and original provenance apply. These images are excluded from Godot imports by .gdignore.

- [Action contact sheet](01_actions.png): male/female, six actions, 4 directions and 4 phases, one contact phase enlarged.
- [Wardrobes](02_wardrobe.png): both genders, spring/summer/autumn/winter, front/back.
- [NPC portraits](03_npc.png): 4 NPCs × neutral/happy.
- [Icons](04_icons.png): 58 inventory PNGs.
- [Environment](05_environment.png): 7 reconciled sprites, native dimensions printed.

These are review boards, not screenshots, and not a visual acceptance of V7.8. The separate AI-generated concept boards shown to the project owner are inspiration, not machine-ready sprite atlases and are not runtime assets.

## Follow-up Alden refinement
The original five boards above record the 0579bfa handoff. [Alden source](alden_source.png) is a new original generated illustration, not a runtime sheet; [Alden 64px comparison](06_alden_production.png) shows the exact final 64×64 expressions. Source is imported with `tools/import_v71_alden_portraits.py`. The other three NPC pairs are not overwritten. The follow-up replaces only the two Alden PNGs, preserving dimensions and UI pivot; see the linked production manifest for their revised provenance.
