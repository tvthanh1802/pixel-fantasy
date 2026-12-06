# V7.3 AI02 handoff

Baseline 6ff0a81cb88d5ce9265db2f6e9f722109c46c41a. Optional Lost City training at (112,240): choose style, E or strike. Session hit counter; no material, coin or mastery reward. No additional area or quest gate. Existing material offering remains available.

AI00 contract proposal: authoritative FrontierWorld.ActionFrame while melee pending (0/1; impact at 80ms, frame 2 of a 160ms four-frame action), CharacterAction.Attack, direction vector, existing foot pivot (16,30) / 32×32; no atlas edits. Needs AI00 agreement and true action clips to verify frame-level sync.

Balance hypotheses: blade counter during guardian recovery adds charged damage bonus, staff interrupts windup and creates 0.6s/1.2s recovery. Existing bow projectile flight, dodge cooldown and reward caps retained. V7.7 economy/stamina review with AI04/05 still open.

Evidence: static asset validation and git diff --check only in environment without Godot .NET / dotnet. Runtime test added to Week200AwakeningTest; no real screenshot or runtime acceptance yet.

## Second delivery — player-side verification
Current baseline V7.0 action presentation uses four synthesized phases (ActionPoseArt). Frontier publishes CombatActionActive and ActionFrame: frames 0–3 at 40 ms intervals, strike once on crossing frame 2, cancel on damage/dodge/modal. PlayerAnimation reads that frame; reduced motion keeps a static impact pose. AI00 can replace the art without changing collision timing. No character atlas changed. Early Greenwood/Mine legacy combat remains immediate.

Frontier stamina is session-only: 100 max, blade 10, bow 12, staff 22, charge adds 12, dodge 20, ward 18, regenerate 18/s while not charging, recovering or dodging. Reset at region transitions; no save format changes. Existing early combat and safe region remain unchanged. Bow 320px/s, staff 220px/s. Existing one-time cache and material offering retained; mastery granted when the encounter finishes, never at practice. These are balance hypotheses, not measured playtest results.

### Verify on owner machine
1. Checkout feature/v7.3-7.7-combat-exploration; dotnet build -warnaserror; open project.godot in Godot 4.7.2 .NET and F5. Run python tools/qa_run.py --godot <Godot .NET executable>.
2. Enter Lost City via existing storyline. Walk to TrainingDummy (112,240), select Blade, press E or attack. Confirm training floor and impact; no hit before frame 2, one hit thereafter. Step away or dodge before contact: no damage. Select Bow and charge; arrow arrives before practice counter increments. Select Staff; cyan projectile slower than arrow. No coin/material/mastery change.
3. Approach Guardian; confirm warning rune, recovery icon, counter during recovery, staff interrupt. Empty stamina by repeated attacks; wait for regeneration, verify HUD. Restore core using existing material route and confirm restored seal. Save/reload and ensure no duplicate loot; inspect Greenhaven safety and basic housing.
4. Greenwood: patrol/pursue/return/recover icons follow Slime state. Reduced Motion: no moving camera reaction; static state indicators remain readable.
5. Owner conducts runtime, screenshot and regression evidence per revised acceptance instructions. No runtime result asserted here.


## Replacement AI02 — full early-region combat pass
This revision extends the original two commits without rewriting their history. Baseline remains 6ff0a81cb88d5ce9265db2f6e9f722109c46c41a; prior feature HEAD c76757ff80ef8c222eda2d684622d8eb35c87291.

### Authority / AI00 contract (read V7.1 HEAD 0579bfa9858dff06201e758b6c9becfaa8df0bfd)
- `CombatSession.State.Action` is the single shared physics-owned `CombatActionClock`: Active, Style (Blade/Bow/Staff), Direction (normalized), Charged, Frame 0–3. 40ms per frame, 80ms contact/release at frame index 2, 160ms total. Advance once per physics tick, never from animation. Damage/dodge/modal/scene exit/focus loss cancel pending contacts. Projectiles already launched have independent flight; modal cancels them.
- AI00's published enum appends Bow/Magic/MineCopper/WaterWand, action rows use 4 directions down/left/right/up, four phases, cell 32×32 and pivot (16,30). AI02 matches the enum and maps Blade→Attack, Bow→Bow, Staff→Magic. Reduced motion displays static frame 0 but gameplay timing stays unchanged.
- Integration resolution: retain AI00's production atlas, masks, layered appearance-aware ShowPose and direction lookup, and AI02's authoritative branch in PlayerAnimation._Process. Preserve both AI00's dodge/hit presentation changes and AI02 clock; remove obsolete direct PlayAction combat calls from all four encounter worlds. No direct cross-chat acknowledgement yet; contract is matched to published code, not a claimed mutual approval. No atlas touched by AI02.

### Balance / player routes
- Greenwood's non-solid TrainingDummy (112,200) is an optional practice station: E cycles field style, indicator displays it; face the dummy and use normal/charged attack. Practice hits have zero coins, items, XP, or quest progression. No new map, boundary or collision; the existing channel and village return remain available.
- Field style is session-only, defaults Blade on new/load; carries between Greenwood and Mine. Bow 84px, staff 62px, blade 28/30px. Staff works freely on training dummy; actual staff spell still requires First Flow restored. Frontier uses existing saved Awakening style selection and rank system. No new save fields.
- Blade hits at frame 2; combo and counter in recovery, charged damage bonus. Bow projectile 320px/s; staff 220px/s and interruption (0.6s or 1.2s), existing ward. Projectile is not homing: release direction fixed, sweep tests each travelled segment against current target and stone layer, and emits exactly one callback at intersection. Target dodging trajectory avoids a hit. Projectile speed and stamina are playtest hypotheses.
- All combat regions use 100 stamina, cost blade 10, bow 12, staff 22, charged +12; dodge 20, ward 18; 18/s regen only outside charge/cooldown/dodge, fractional remainder respected. Blade 0.45s (middle combo 0.40s); uncharged bow 0.60s; staff pulse gate 3s; charged 0.75s/1.0s. Rest resets stamina; Greenhaven does not spend. Early guardian shows restored seal, warning/recovery and retains one-time core reward, no new loot table. Frontier optional material route and one-time cache unchanged. No additional progression reward for dummy practice. Final economic signoff remains V7.7 with AI04/05.
- New assets and provenance are in docs/art/V73_COMBAT_ASSETS.md. Concept images are visual references; no claim they are actual exported game sprites.

### Owner verification (not executed by AI02)
1. Fetch branch and checkout, dotnet build -warnaserror; Godot 4.7.2 .NET import and F5. Full suite: python tools/qa_run.py --godot <Godot .NET executable>.
2. Run headless scenes week06_greenwood_test, week11_audio_test, week27_construct_test, week72_hud_test, week80_polish_test, week85_adventure_test, week90_mastery_test, week200_awakening_test under res://tests/. Existing tests that assumed instant damage now explicitly progress the contact clock and projectile. New V73 checks cover contact boundary, single-hit, cancellation, swept collision, stamina, interruption and no reward.
3. Greenwood: try missing and hitting slime; only contact frame causes damage/XP. Move away or dodge before contact: no damage; charge with assigned input and release early: no attack. Stand at training dummy, E to cycle style, face it and attack: read count and weapon icon, no reward. Use Bow at distance, then restore water and try Staff; moving enemy may evade; terrain blocks flight.
4. Ancient Mine: awaken sentinel voluntarily. Dodge its visible pulse, strike recovery or interrupt with staff, verify restored seal and exactly one core; leave/reenter/load and repeat claim (must fail). Test before/after puzzle, sleep and save; verify First Flow/housing remains possible with no boss. Inspect Greenhaven safe area.
5. Frontier: confirm style buttons and 3 distinct silhouettes after merge with AI00, optional practice, no duplicate cache/coins/XP; alternative material route unchanged. Reduced Motion: static animation poses and readable warning markers, no timing change.
6. Check 14 days/season, 56 days/year and unchanged world unlock logic (files not edited).
No build/test/screenshot was run per owner direction. Final verified runtime feedback, exact visual acceptance and V7.7 cross-AI balance are open.

## Art direction addendum (2026-12-06, owner instruction)

Applies to future AI02 images and assets; original PixelFantasy designs, using broad classic 16-bit cozy farming RPG conventions rather than reproducing any existing game's artwork.

- Pure 2D pixel art, top-down three-quarter view, 16×16 tile grid, nearest-neighbor filtering. Player/NPC visible silhouette approximately 16×32, large readable head, compact body; retain existing 32×32 animation cell and foot pivot (16,30) to preserve the AI00 integration contract. Enemy dimensions may vary by role, but use tile-relative scale and legible attack silhouettes.
- Use warm saturated greens, earth browns and sunlit ochre/gold, keeping Bright Cozy's approved palette. Seasonal accents: fresh spring greens, fuller summer foliage, warm autumn amber, cool winter whites balanced by warm wood/light. Combat readability and enemy warning colors remain consistent in every season; do not recolor collision masks or change attack timing.
- Runtime sprite and detailed anime-style dialogue portrait are different asset classes. Do not use portrait or illustration art as a playable sprite.
- Static PNG/SVG assets are not animations. Each movement direction uses four actual frames (down/left/right/up); weapon actions use four frames (0 wind-up, 1 preparation, 2 contact/release, 3 recovery) in the existing AI00 atlas, driven by CombatActionClock rather than a visual-only timer. Any stand-alone enemy or combat effect sheet must contain its intended distinct frames and define cell size, pivot, rate, and loop/one-shot behavior. World foliage/water motion belongs to code where practical.
- AI02 will not modify AI00's character sprite atlases. Asset manifest must distinguish generated reference sheets from runtime files, and each supplied preview must be viewable directly in the project conversation. Full silhouettes, seasonal palette variants and combat animation readability remain visual integration checkpoints, not claims of acceptance.


## Final AI02 art/physics continuation — owner verification
- 3 runtime VFX/prop PNGs and 3 seasonal Slime variants; original art and source generator in V73_COMBAT_ASSETS.md. Greenwood seasonal model reads existing FarmingSession.Farm.SeasonIndex, not a new calendar. Guardian states now cover Mine, City and Vault. Frame authority unchanged; AI00 remains sole player-atlas owner.
- Charge is a four-step readiness meter, final step only at RequiredCharge (Blade 0.65s, Bow 0.8s, Staff 1s). It is a read-only presentation of CombatModel. Counter displays a separate impact animation only when counter damage has actually landed. Projectiles perform the first segment-circle contact calculation clipped to the nearest obstacle, and the hit effect appears at that contact. Native 32×32 projectile cells, tip/centre pivot. All visuals are read-only.
- AI00 latest reviewed HEAD 50c89472b152b713f604bcead31c757c70d722ff: CharacterAction Attack/Bow/Magic labels still match AI02. AI00's layered ShowPose must be retained in integration and fed Action.Frame; ensure the 80ms hit/release matches player clip frame index 2. No atlas changes in this branch.

### V7.7 static balance handoff to integration owner
Reviewed AI04 6d31e8641386057ce0ddeeb8e1309279a6f3e4e4 (V75_FIRST_FLOW_HANDOFF.md) and AI05 56ece129ba20ee70b8f51577a398c72567c78e7e (AI05_V76_CONTRACT.md). AI02 accepts the documented read-only IsFlowRestored / HasNewGarden(day) contract and optional Meadow/secret nook without boss gates. AI02 does not add a quest flag or modify AI04/AI05 reward data. No direct cross-chat approval or merged playtest is asserted.

| Route | Proposed integration baseline / economy control |
|---|---|
| Practice in Greenwood / Lost City | 0 coins, items, mastery, quest credit; unlimited session counter only |
| Real encounter | Existing mastery/reward caps retained, no new drops; Ancient Mine core and Vault cache remain one-time |
| Lost City noncombat | 2 crystals + 2 fittings instead of Guardian combat; existing 40-coin archive delivery independent of route |
| AI04 personal task | 10 coins once, existing First Flow progression remains independent of combat |
| AI05 Meadow | 45 coins + 3 planks + 2 fittings; at most one item/day from matching beds |
| Basic housing | No boss required; no AI02 edit to house cost, First Flow gate, calendar, or safe zone |

Retain stamina 100 and 18/s recovery outside attack/dodge/charge; cost 10/12/22 (+12 charged), dodge 20, ward 18. These are a provisional balance baseline, not measured playtest data. Compare three styles on Slime and Guardian: sequence of contacts, time to clear, stamina remaining, damage taken, interrupt/ward use, and repeat practice rewards. Compare a noncombat First Flow + house route against a combat route; both must progress without mandatory boss, repeated rewards cannot inflate economy, and Greenhaven must stay safe. Owner to build, run tests, and perform joint V7.7 gameplay acceptance after feature integration. AI02 has not run build/test by request.
