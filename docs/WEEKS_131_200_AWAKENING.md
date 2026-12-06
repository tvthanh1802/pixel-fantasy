# Weeks 131–200 — Awakening of Aetheria
Version: 2.00.0-dev · Windows x64 technical candidate

## Delivered implementation
| Phase | Playable scope | Home-world consequence |
| --- | --- | --- |
| 131–140 | Farmstead tier, twelve annex plots, shared storage, six reversible decor sites | 24 main plots, no relocation of prior plots |
| 141–150 | Sunscar caravan oasis, three one-time contracts and summer/autumn Dunemint | Local trade proceeds and seed to grow at home |
| 151–160 | Lost City guardian styles (blade, bow, staff), reach/cooldown/telegraph, dodge and ward | Calming the guardian unlocks a restoration path |
| 161–170 | Verdant Circle, Aether Artisans, Archive Keepers; collaborative material projects | Three permanent banners at Greenhaven |
| 171–180 | Lost City three fragments and Aether core, offering alternative, return archive | Core glows and village board changes after delivery |
| 181–190 | Original region terrain/props; button roles, mouse actions, tool poses; display scale 1–6 | Integer pixel scaling up to 3840×2160 when display fits |
| 191–200 | Atlas, safe-waystone travel, independent recovery autosave on sleep, schema-3 migration, tests and Windows package | Continue adventure without replacing manual slots |

## How to explore
1. Complete First Flow and upgrade to Cottage via Land Board; Farmstead costs 90 coins, eight planks, six fittings. Enter annex through the gate in southwest Greenhaven.
2. Read the guild board after restored Flow. Each project has its listed materials and a one-time reward of 18 coins.
3. Finish Mistwood research and share the Frostlands archive at the Lantern Fair. Open Sunscar at the eastern Frostlands gate using three planks and two fittings.
4. Visit the caravan tent. Two completed contracts unlock the Lost City gate after two fittings and one crystal. Buy Dunemint seed for 7 coins and grow it in summer/autumn or greenhouse; sell at the caravan for 19.
5. In Lost City, find three archive fragments. Either calm the guardian by landing six points of hits or offer two crystals and two fittings at the core. Return to Greenhaven guild board for the final reward (40 coins, visual change).
6. E / right mouse or on-screen E: interact. I: bag. T: atlas (also within M journal), safe destinations only after First Flow. LMB: attack; Shift: dodge; R: ward. Style and combat buttons also available on Lost City HUD.
7. Rest creates a separate recovery snapshot for the current profile; the title menu's Rest recovery loads it without replacing the manual slot or backup.

## Engineering notes
- Existing schema 1–3 remains readable. Awakening is an optional extension of schema 3; old snapshots default to zero progress. Reject premature unlocks and impossible bitmasks.
- Main farm indices 0–11 remain stable; island 12–17, greenhouse 18–20, annex 21–32. Only allocated indices grow. The 24 main plots serialize as a packed main+annex array.
- Coin/material transactions preflight all costs and record completion before publishing notifications. Balance numbers are playtest hypotheses, not final economy.
- Original prop/terrain/crop pixels are reproducible with tools/create_awakening_art.py (Pillow). Existing sound and UI theme are retained.
- Atlas does not transport players into unsafe frontier encounters or bypass locked regions. Rest recovery is separate per slot.

## Release boundary
This is a technical candidate, not the final public demo. The broad roadmap scope (free-form construction over every tile, deeper NPC/guild reputation/relationship arcs, a full equipment/material catalogue, new combat animations and HD-2D lighting, Ashlands/Void Realm, multiplayer) remains future work. The six fixed garden slots and three combat styles are first playable iterations, not a complete building editor or weapon inventory. Windows export and automated checks are not proof of manual play on a physical 4K Windows display. Run a hands-on playtest before public launch; review pacing, accessibility, paths, UX, VN copy, performance and economy.
