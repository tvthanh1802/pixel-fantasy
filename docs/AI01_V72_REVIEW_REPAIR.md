# AI01 — V7.2 independent review repair / bàn giao
Previous feature HEAD: 647d6343e315da46e50f23ffd621f748cc4fcbb3.
V7.0 baseline: 6ff0a81cb88d5ce9265db2f6e9f722109c46c41a.
Destination for review: feature/v7.2-7.8-ui-accessibility; integration by AI00 only.
Owner requested source/assets only: no build, tests, or in-game screenshots run here.

## P1 patch
* LegacyMenuFlow reflows visible text/action/icon controls within their original
  panel (paths and callbacks unchanged). Text wraps; long captions expand or
  wrap; rows grow; scrollbar and focus follow; panel clips the viewport, not
  the individual text. Old fixed decoration plates are hidden to avoid stale
  frames covering rows. Legacy game-specific spatial elements (fishing timing
  bar, rune board, inventory grid, maps) are not rearranged by this helper.
* MenuAccess links every eligible visible enabled button and editable input
  (right/left ring plus nearest vertical neighbor); refreshes on visibility and
  disabled changes. D-pad routing is modal-only; shoulders adjust focused sliders.
  A new scrollable Tools page in the existing pause panel provides all secondary menu entry points using B (pause), D-pad and A, without relying on gameplay hotkeys or the mouse. Native keyboard/touch retained. Pop-up menus and hardware behavior still
  require owner review. LineEdit editing with controller may require an OS
  virtual keyboard; not a custom on-screen keyboard implementation.
* MeadowParcel uses the one AI05 placement model (exact AwakeningModel.cs from
  f81c0fa7) with 8 cells, limit 4 objects, physics collision, tint preview, move,
  bench rotate, store, single undo, and recovery/save handling. PlacementGrid
  is nested in the same MeadowPanel scroll area; no second floating UI. Purchase
  counts and missing units remain visible, selections remembered. AI05's
  seasonal Meadow artwork brought verbatim. On integration reconcile only
  MeadowParcel presentation; keep AI05's save/world/model changes, not an older
  four-pad model. No new map or purchase/boss gate.
* Garrick crafting uses AI00 production neutral/happy (bbec6227). Elara and
  friendship use AI04 expression atlas chooser (6d31e864), one active portrait
  matching target; overview shows two NPCs once each. Base AI01 enum supports
  Elara/Garrick; AI04's Lyra/Alden personal quests are not backported. At
  integration preserve AI04's expanded friendship model/quest controls and
  pass its personal-task state into the chooser. No asset generated to
  impersonate the owner branch art.
* LocaleText adds five unique Meadow keys; actual VI/EN rendered verification
  remains owner-side. Asset manifest includes exact imported files.

## P2 — required owner resolution matrix
Logical viewport 640x360, integer canvas scaling: 720p=2x, 1080p=3x,
1440p=4x, 4K=6x. Every cell below is mandatory in BOTH VI and EN; run Large
Dialogue on/off and reduced motion on/off on text-containing screens. Check
mouse, keyboard, touch and controller-only; no automatic PASS is claimed.

| Screen / state | 1280x720 | 1920x1080 | 2560x1440 | 3840x2160 | Pass condition |
|---|---|---|---|---|---|
| Title/new/load/settings/credits | Check | Check | Check | Check | no clipping, all actions reachable, no text baked in art |
| HUD/guide/save confirmation | Check | Check | Check | Check | world unobstructed, no movement focus capture, usable targets |
| Inventory/chest/search/filter/tooltip | Check | Check | Check | Check | 32 logical slots, all pages and filters reachable, tooltip fits |
| Pause/settings/tools | Check | Check | Check | Check | focus ring and selection clear, sliders adjustable with LB/RB, Tools reaches all secondary menus, closing unpauses |
| Elara dialogue and 9 shop pages, qty 1/5/10 | Check | Check | Check | Check | title, speech, balance, item price, feedback fully readable; scroll to last action; one Elara |
| Garrick crafting/forge 3 pages, qty 1/5/10 | Check | Check | Check | Check | one correctly expressed Garrick, all material shortages and costs readable |
| Cooking all pages | Check | Check | Check | Check | no overlap, full ingredient/feedback lines and navigation |
| Friendship overview / each target | Check | Check | Check | Check | two distinct NPCs overview, exactly one matching target in active conversation |
| Requests/land upgrade/home design | Check | Check | Check | Check | long names and requirements readable; confirmation not accidental |
| Meadow locked/owned/blocked/undo/save | Check | Check | Check | Check | one panel, 8 cells, max 4 objects, valid/invalid state not color-only; all controls reachable; reload layout |
| Expedition/helper/farm expansion | Check | Check | Check | Check | long status/actions scroll, no overlap |
| Sanctuary/tea/livestock/island orders | Check | Check | Check | Check | all resource/status strings and actions visible by scroll |
| Journal/map/atlas/field guide/catalog | Check | Check | Check | Check | scroll/filter/tab focus, no map obstruction |
| Equipment/mastery/management/memory/cartography | Check | Check | Check | Check | all tabs/actions reachable, captions readable |
| Fishing/Aether/awakening/fair/frost archive | Check | Check | Check | Check | timing/glyph controls unchanged, route/feedback readable |
| Touch-only and gameplay return | Check | Check | Check | Check | target >=26 logical where feasible, 32 in reflow; fade cannot receive input |

For each screen record actual resolution, locale, input mode, state, PASS/FAIL
and defect. Test the longest Vietnamese translation, disabled states, and rapid
close/reopen; try d-pad in all directions and A/B without mouse/keyboard.
At 720p 32 logical pixels maps to 64 physical pixels. For touch use scrollbar
drag or scroll gesture; ensure no hidden action accepts touch.

## Build/run and tests (owner only)
```powershell
git fetch origin
git switch feature/v7.2-7.8-ui-accessibility
git pull --ff-only origin feature/v7.2-7.8-ui-accessibility
git rev-parse HEAD
dotnet build PixelFantasy.sln -warnaserror
python tools/qa_run.py --godot "C:\path\Godot_v4.7.2-stable_mono_win64_console.exe" --match v72_ui_accessibility
python tools/qa_run.py --godot "C:\path\Godot_v4.7.2-stable_mono_win64_console.exe" --match "*"
```
Test suite V72UiAccessibilityTest extends scene-level simulated joypad right
ring and left/up/down checks for title/settings, Greenhaven HUDs, all Elara
pages, all crafting pages, inventory/chest (filter popup), pause Tools
(secondary menu opening via D-pad+A), all eight tool destinations, guide
catalogs, Greenwood rune puzzle, Cottage home design, FarmIsland livestock
variants/orders/fishing, Frostlands archive, Farmstead Meadow locked/owned,
and Sunscar caravan. Also verifies slider shoulder adjustment, VI large
dialogue geometry, portrait identity/atlas and eight-cell model/undo.
Week200AwakeningTest invalid cell assertion now uses MeadowCells.
Fixtures directly open gated gameplay screens and use isolated test state;
the D-pad/A events exercise actual focus, not mouse/key events. These tests
are written, not executed. Controller hardware, OS keyboard, all popup types,
actual touch, and every conditional content/quest state still require the matrix.
Build/test results unknown.
Check Meadow on Farmstead with an isolated test profile: buy at exact costs,
try blocked cell/player/capacity, rotate bench, store, undo, save/close,
reload and verify exact layout and rotation. No auto-save claim beyond AI05
existing recovery and save APIs. See previous handoff for baseline tests.
