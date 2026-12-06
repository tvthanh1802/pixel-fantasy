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
