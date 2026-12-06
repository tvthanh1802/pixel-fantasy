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
