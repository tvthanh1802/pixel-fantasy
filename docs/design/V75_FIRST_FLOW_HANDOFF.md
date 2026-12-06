# V7.5 First Flow — owner verification
Baseline 6ff0a81cb88d5ce9265db2f6e9f722109c46c41a. AI05 interface: existing NpcModel.IsFlowRestored / HasNewGarden(day) and Mistwood.Delivered remain authoritative; new GroveAwakened gates delivery. No terrain/collision edits. This contract is proposed for AI05 integration; no direct cross-agent approval obtained.
## NPC
G near each villager opens friendship, daily chat/gifts, personal delivery unlocked at 10 friendship after water restoration (Lyra also after grove delivery). Rewards 10 coins once. Birthdays provisional: Elara spring 6, Garrick summer 8, Lyra autumn 5, Alden winter 10. Festival evening in dry weather NPCs walk to pavilion; otherwise existing stations. Route search checks swept colliders and water cells, retries blocked routes.
## First Flow manual sequence
1. Start fresh, plant/water Moonroot, gather tools.
2. Talk to Elara; accept First Flow. Dry trough marker visible.
3. Enter Greenwood, gather materials, optionally fight slime; inspect old channel.
4. Rotate three dials until leaf/water/moon; test wrong submission then correct. Save/reopen.
5. Return to Greenhaven: blue marker, flowing trough, lush planter, new sprout ornament. Talk to Elara, claim seeds once, reopen journal.
6. Sleep; new Moonroot flowers and bed visible next morning. Check automatic irrigation, reload and ensure reward cannot repeat.
## Wood
After charting and reopening Mistwood, survey all 3 stones; interact with Root (1), Canopy (0), Seed (2). Wrong order resets resonance, proper order lights stones and allows survey delivery to Greenhaven. Save/reopen before and after solving; partial ritual deliberately resets on reload, solved flag survives. Old delivered saves remain restored. Check daily first Mistleaf patch yields two only after delivery.
## Verification commands
Godot 4.7.2 .NET + .NET SDK: dotnet build; godot --headless --editor --import --path .; godot --headless --path . res://tests/week21_friendship_test.tscn; repeat week120_expansion_test, week130_frostlands_test, week200_awakening_test, week07_aethercraft_test, week14_day_night_test, week08_save_test, week10_ux_test. F5 for visual/manual checks. Test and screenshot execution deferred to project owner per revised acceptance.

## AI04 continuation — contract reviewed
AI05's committed `docs/AI05_V76_CONTRACT.md` (branch `feature/v7.6-7.7-world-homestead`, 2a03d13 at review) matches AI04's interface: `IsFlowRestored` changes water and planter, `HasNewGarden(day)` changes the next-day bed; AI05 only reads the flags. AI04 accepts these triggers. This is repository-document agreement, not a live joint playtest or a claim that AI05 approved the later implementation. Resolve GreenhavenWorld / AdventureHud edits at integration, preserving both ownership areas. V7.7 joint timing/reward/encounter balance remains pending with AI02 and AI05.

Six original narrative illustration textures are selected from the existing First Flow stage and available when opening M in Greenhaven, Greenwood or cottage. Art is an illustration, not a map or collision source. No new progression flags; after reward and dawn the last chapter is selected. Four villagers have explicit personal task motivations; only known NPCs have birthdays. Retain the 14-day season and all current gates.

Additional owner checks:
- Open M at each of the six scenes; confirm chapter art matches the current objective and no dialogue changes quest progress.
- Press G near each NPC, verify the target portrait and provisional birthday, dialogue about the restored water, and personal-task tooltip. Before restoration/ten friendship delivery must fail; for Lyra wait until grove delivery. Complete each once, save/reload, verify stock and coins do not repeat.
- Watch NPCs in all dayparts, especially Lantern Fair evening and rain transitions. NPCs must go around collisions and water; if a route is temporarily blocked they must wait/retry, not teleport.
- At the grove, deliberately touch the wrong stone and observe the resonance reset; solve Root → Canopy → Seed and verify gates, rewards, save/reload.
- Additional regression checks are in Week21FriendshipTest; do not certify without running on owner machine.
- Open M in Mistwood before and after the Wood ritual. The dormant and awakened illustrations must switch only when the ritual is solved (or a legacy delivered save is loaded).
