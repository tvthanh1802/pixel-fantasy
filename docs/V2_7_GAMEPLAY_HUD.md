# V2.7–V2.7.5 · AI 02 — Gameplay HUD

Branch: feature/v2.7-gameplay-hud. Base: 216c218 (weeks 201–260).
Scope: live HUD only; no inventory save schema, combat rules, art/theme or quest content changes.

## Implemented

- Standard HUD: region, quest, clock/weather/coins, hearts, dodge energy and 8-slot hotbar.
- Smart HUD: quest secondary line and expanded menu collapse after six seconds; mouse hover restores quest details.
- F6: switch Standard/Minimal. Minimal hides idle quest panel, full-health noncombat vitals and idle hotbar. Hover hotbar area, choose a numbered slot, or scroll to reveal the bar. Touch controls always retain the hotbar.
- F4: cinematic mode; hides exploration HUD but retains dialogs/inventory when opened and returns to previous mode on F4.
- F7: locks live hotbar against dragging, swapping by drag, or moving a selected bag item into it; does not disable item selection/use.
- Wheel up/down: cycle eight hotbar slots with wraparound; no cycling while modal, paused or cinematic. Existing 1–8 bindings are retained.
- Player overlap: hotbar becomes translucent if it covers the player, except while hovered or interacting with inventory.
- Combat: real health, attack recovery, dodge recovery and compact Q/R/Shift cooldown status; warning color for one heart; existing enemy indicators retained.
- Nearby interaction: anchored to world target in all gameplay regions; shows E/RMB where the same existing interact action applies.
- Region entry title, selected item name, three weather icons and XP notifications driven by real mastery changes.
- Existing tracked landmark compass, save guards and item transaction semantics preserved.
- HUD mode and lock persist across region changes in the running session; preferences/save schemas unchanged.

## Validation

- Existing Week72, Week80 and Week100 test suites extended/adjusted.
- Run `dotnet build PixelFantasy.sln` and Godot .NET headless:
  `godot --headless --path . res://tests/week72_hud_test.tscn`
  `godot --headless --path . res://tests/week80_polish_test.tscn`
  `godot --headless --path . res://tests/week100_release_test.tscn`
- Manual: F4/F6/F7, wheel wrap, 1–8, drag from hotbar and bag/chest, pause, modal, region transition, low health, cooldown, XP, touch, English and Vietnamese at 720p/1080p/1440p/4K.
- Current environment has standard Godot only; no .NET SDK. Runtime tests and visual approval remain pending.

## Follow-up
Dedicated persisted HUD scale, custom pixel interaction icons and world-space item pickup toasts need visual QA and coordination with AI 01/04/06; they are not included in this implementation.

## HUD & gameplay controls follow-up

- Block mouse events inside visible HUD plates; transparent gaps and cinematic mode remain usable.
- Convert world/screen coordinates into logical HUD coordinates, retaining the 640×360 integer-scaled layout.
- Move touch combat buttons above vitals, reducing overlapping controls.
- Show real bag quantity gains beside the player, without reporting reorder operations or inventory modal transfers.
- Distinguish mastery level-up from XP gain; respect reduced motion.
- Added seven regression cases to Week72HudTest; actual runtime/visual QA remains pending.
- No new art assets: the existing palette has not been formally locked in ART_DIRECTION.md.

## Follow-up: HUD controls polish

Plan and implementation:
1. Safe logical layout: clamp projected prompts/toasts to the 640×360 safe rectangle and correct player overlap detection using the HUD transform.
2. Input safety: reject quick actions during pause, scene transitions or active drag; expire abandoned drag tokens; block drag commits in cinematic or paused state.
3. Feedback: aggregate repeated pickups per item during a three-second window; reset after expiration; shift receipt away from active prompt/XP/arrival when intersecting.
4. Hotbar lock: disable the move-to-hotbar button, refresh state on toggle, and display localized lock/unlock confirmation.
5. Add six regression assertions for receipt accumulation/reset and safe rectangle boundaries.

No new asset or palette changes. Runtime validation at different resolutions and visual review are pending; the engine installed here is not the .NET build.
