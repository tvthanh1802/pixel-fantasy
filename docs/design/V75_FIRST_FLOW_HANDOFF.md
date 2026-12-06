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

## V7.5 independent review remediation (base AI04 6d31e86)
- P0: save schema unchanged (1/2/3 compatibility). Missing PersonalQuestMask defaults to zero. Missing GroveAwakened defaults false except a valid delivered Mistwood survey (Opened + SurveyMask 7 + Delivered), which is migrated to true on read/restore. No reward, delivery, harvest stamp, inventory or unlocked vase is reset; invalid flags remain rejected. Existing partial rituals reset as before. Save again to persist the explicit flags. Backup/recovery paths share TryRead.
- P1 localization: Mistwood prompts, trail, stone actions, herb/tea feedback, gate and survey delivery use LocaleText; EN and VI share internal IDs and save values.
- P1 portraits: all 16 AI00 canonical assets; neutral/happy from bbec622 and concerned/curious from 90ddd03; [manifest](../art/V75_SHARED_PORTRAIT_MANIFEST.json). NpcDialoguePortrait exclusively chooses the texture in dialogue/shop/crafting/requests/friendship/personal tasks/memory. Concerned and Curious map to their dedicated PNGs for all four NPCs. Missing/unloadable expression art falls back to that NPC's neutral PNG; if neutral is unavailable the loader returns null without throwing. Do not reintroduce direct GD.Load of NPC portraits during integration; retain AI00 artwork and AI04 expression selection.
- P1 routes: reviewed AI05 geometry at f81c0fa7dbfff6e2b27dacd67dfd3646221a49c4. SeedStudy (440,48), VillageArchive (270,56), CouncilLodge (104,56) have 34×14 solid footprints. Current schedule coordinates unchanged; route bounds follow CameraBounds, floor/water checks sample actor feet, swept collider checks use live scene. Exact anchor preferred; blocked anchor gets nearest reachable dry point within 20px, with a retry if obstructed. No terrain, collider or schedule timing edits in this branch. Runtime acceptance on the AI05-integrated map is explicitly pending; preserve AI05 map and AI04 routing functions during integration.
- P2: WORLD_BIBLE v4.1 does **not** establish birthdays. All dates below are provisional gameplay placeholders, not canon; approval of project owner / World Bible amendment is required before promotion.
  - Elara: spring day 6; Garrick: summer day 8; Lyra: autumn day 5; Alden: winter day 10. Display label must include provisional / tạm thời. Seasons remain 14 days.

### Owner regression checks (not executed by AI04)
Build/import as above; use a copy of real pre-V7.5 saves.
- week120_expansion_test: remove both new fields in completed save JSON, read/restore, check delivered=true, GroveAwakened=true, boosted yield, no re-delivery or extra coins, saved vase persists. Save again; both fields present. Old surveyed but undelivered save still requires Root → Canopy → Seed. Missing personal mask = 0, explicit valid mask restored, invalid mask rejected.
- week21_friendship_test: VI translation keys, shared PNG dimensions and semantic fallback, birthday provisional label, exact/blocked/unreachable/bounded route tests, sweeps from actual four NPC positions to all day/festival/rain stations. Run again on integrated AI05 geometry; fresh day, afternoon, rain, winter, fair evening; walk NPCs around paths, temporarily block with player then step aside. No teleports, water clipping or permanently stuck NPCs; exact or accessible approach <=20px. If route fails, inspect station vs final map collider; do not move AI05 geometry from AI04.
- week05_npc_test: Elara canonical path and dimensions; before/after First Flow and shop neutral; week22_requests_test: Alden neutral then happy after delivery; week24_memory_test: Lyra curious before interpretation then happy after interpretation. Garrick crafting neutral then happy after successful craft. week21_friendship_test checks Concerned and Curious paths, loaded texture dimensions, and simulated Neutral fallback for all four NPCs. G near every NPC: same design across all surfaces, gifts/personal task success changes to happy. Compare old and new designs; Alden must not switch hairstyles or scarf.
- Set Vietnamese in Options, return to Mistwood; confirm all 3 grove actions, locked/available/completed research prompts, feedback and Mistleaf/tea/pass text in VI; switch EN and repeat. On Greenhaven return, confirm water, planter, Elara response, and completed Mistwood garden.
- Owner also runs existing save/recovery suites week08_save_test and week130_frostlands_test, and full integration suite. No build, test, game capture or runtime verification performed by AI04 under owner instructions.


## V7.5 follow-up — AI00 Concerned / Curious activation

- Source: AI00 commit `90ddd03cda2341348bb657af04c7324ffa0515f4` on `feature/v7.1-7.8-production-character-art`. Eight PNGs added: concerned/curious for Elara and Garrick (96×96), Lyra and Alden (64×64). Exact Git blob SHAs and source SHA-256 values are in `docs/art/V75_SHARED_PORTRAIT_MANIFEST.json`.
- `NpcDialoguePortrait.Path` resolves the requested expression to its matching `production_*.png`. `Load` falls back to the same NPC's neutral image if the expression asset is absent or fails to load; if neutral is unavailable it returns null without throwing.
- Elara dialogue/shop, friendship/personal quests, Lyra memory, Alden requests and Garrick crafting continue to consume the shared portrait source. Narrative expression selection remains owned by AI04; canonical character appearance remains owned by AI00.
- `Week21FriendshipTest` covers Concerned and Curious mapping, resource loading, expected dimensions, and simulated missing-expression fallback for all four NPCs. Owner runs build/test and verifies the rendered UI after integration; AI04 did not build or run tests.
