# AI01 · V7.2 Professional UI & Accessibility / V7.8 handoff
Baseline: `6ff0a81cb88d5ce9265db2f6e9f722109c46c41a` (integration/v7.0-playable-demo-rc). Branch: `feature/v7.2-7.8-ui-accessibility`. Target integration: `integration/v8.0-playable-beta-rc` (owner merges). Canon unchanged: GDD 1.2, World Bible 4.1, First Flow 1.0, 14 days/season, no new large region or boss gating. No save schema, price, recipe, NPC sprite, collision or audio changes. Owner performs build/test/visual acceptance. Existing remote V7.2 commits d15c73a and 791ef52 were discovered after local work; their refreshed 16 UI PNGs, screenshot harness, and granular HUD partials are retained. The new code is a fast-forward follow-up, not a history overwrite.

## Delivery
- Shared honey-wood, sky, moss and golden focus family retained; title is live text. Overlapping backup/rest-recovery buttons fixed.
- HUD hotbar width 324 → 288 logical px (11.1% narrower); eight 32×32 slots retained; Minimal/Cinematic, touch controls, vitals and gameplay actions retained.
- Inventory split into original orchestration, Grid, Actions, Presentation, and pure InventorySearch. Search accent/case-insensitive, including đ; matches name/English/ID, all words, keeps stable real slot identity; clear-search affordance. Bag and chest remember distinct filters/query/page and half transfer per active slot for the application session.
- Shop page/quantity, workshop page/quantity, cooking page/quantity, journal filter, management tab, Meadow selections remembered across modal closure and scene creation during current application session. No gameplay data persisted.
- Workshop/cooking/home/land show exact inventory counts and missing units; Meadow shows real wallet/material quantities and Farmstead gate, four visual pad selectors, per-action availability and current occupant. Placement/rotation/move/store/gather/buy still use owning model. New status icons use locked UI palette (binary alpha).
- Modal and close logic stays synchronous; existing noninteractive fade is protected against duplicate FadeOut and reopened inventory restores input. Added focus to legacy modal actions, initial focus to main panels, explicit vertical pause neighbors.
- Duplicate locale keys removed preserving effective last values; added missing translations and source scanner for literal T/F calls. Dynamic/conditional keys and actual long text layout require manual language review.
- Seven generated concept compositions, intentionally clear of baked labels, are reference-only; do not use as rendered screenshot or full-screen interactive texture. Illustrative crop/weapon/land icons are NOT new gameplay content. Existing runtime art is reused; two original 16×16 badges are actually loaded by Meadow. See [manifest](art/V72_UI_ASSET_MANIFEST.json).

## Screen-by-screen source audit (manual acceptance outstanding)
| Screen | Review / action | Owner verification |
|---|---|---|
| Title/profile selection | Live title, compact button overlap fix; existing profile picker | VI/EN backup and rest recovery do not overlap; correctly disabled without saves |
| Settings | Existing settings controls, language available title, reduced-motion preference | Toggle VI/EN, motion and touch; cancel does not commit draft |
| Character creation | Existing 2D character creation, no art ownership change | Navigate all appearance choices, long Vietnamese labels |
| Pause | Existing wood panel dim overlay, direction neighbors | D-pad up/down wraps, ESC/B resumes; Save confirmation remains intact |
| Inventory and chest | Split view/actions, persisted filters; tooltip, slot identity, 32px target | Accent-free queries, selected rarity, pages, favorite, drag/split/transfer, no stale drag or invisible input |
| Gameplay HUD, AdventureHud, AdventureVitals | Narrower eight-slot bar, existing time/health/quest overlays | Desktop/touch; central scene unobscured, hotbar not overlapping joystick, combat vitals readable |
| Elara dialogue/shop | Page and quantity retained, first focus, existing NPC assets | Nine trade pages; buy/sell actual balance, page persists, dialogue still starts as dialogue |
| Garrick crafting / forge | Missing counts, wrap, focus, persistence | Disabled when material insufficient; batch ×1/5/10, explicit forge entry page |
| Cooking | Missing counts and page state | Ingredient counts correct and cook output unchanged |
| Land upgrade | Coin/wood/stone or plank/fitting rows, status text and focus | Compare actual tier costs; no transaction until confirmation |
| Home design | Localized real ingredient names and counts, focus | All decorations, rotate/store/place, tooltips; no invented placement |
| Meadow board | Four pad preview buttons, costs and state, purchase gate | Locked and affordable cases, existing fixture variants, path remains clear |
| Management | Retain tab or overview, localized nav | Category after scene change, scrolling and long labels |
| Journal/map/atlas | Retain quest filter, existing region map | Track and clear pin, filter restored, actual landmark UI |
| Field guide/catalog | Existing shared frame and icon style | Milestone/catalog navigation, scroll, undiscovered creatures stay hidden |
| Equipment/mastery | Existing design system, native focus | Compare equipment, select outfit, skill lists |
| Memory/cartography/Aether | Focus-enabled actions; unchanged data | Read story and runes; no progress altered by reopening |
| Friendship/request | Modal focus improvements; unchanged NPC state | Gift/claim action only where allowed; localized status |
| Farm expansion/expedition/island orders | Native focus actions | Confirm correct destination/action; no new route unlocked |
| Sanctuary/livestock/fishing/tea | Native focus actions; existing shared theme | Check resource counts on all tabs, no accidental purchases |
| Lantern Fair/Frost Archive/Awakening | Existing UI logic, modal focus where supported | Verify puzzle and festival commands, unchanged story conditions |
| Save HUD / guide HUD / movement pad / scene debug button | Existing world-only UI retained, avoid stealing movement focus | Input bindings, visibility and joystick unchanged |
| UI design lab | Existing PFTheme and shared component factories | Material presets, gold focus, text samples, disabled state |

## Build and verification (Windows, owner)
From repo root, after fetching branch:
```powershell
git fetch origin
git switch -c feature/v7.2-7.8-ui-accessibility --track origin/feature/v7.2-7.8-ui-accessibility
dotnet build PixelFantasy.sln -warnaserror
python tools/audit_v72_ui_locale.py
python tools/qa_run.py --godot "C:\\path\\to\\Godot_v4.7.2-stable_mono_win64_console.exe" --match v72_ui_accessibility
python tools/qa_run.py --godot "C:\\path\\to\\Godot_v4.7.2-stable_mono_win64_console.exe" --match "*"
```
If branch exists use `git switch feature/v7.2-7.8-ui-accessibility` and inspect HEAD rather than overwriting work. Expected build 0 warning/error, no TC-V72 FAIL, all baseline and new test suites pass. Open project in Godot .NET and F5 for playtest. The test runner isolates user data; do not test against the only copy of a real profile.

New suite `tests/v72_ui_accessibility_test.tscn` covers Unicode search, missing quantities, Meadow preconditions, new asset dimensions, hotbar layout, initial focus, bag + chest isolation, noninteractive fade/reopen, shop and craft memory, pause focus/release. Existing suites also exercise drag, economy, all legacy scenes and UI.

### V7.8 acceptance matrix — no results claimed
Repeat each main screen above in VI and EN at 1280×720, 1920×1080, 2560×1440, 3840×2160 with mouse/keyboard, controller and touch (when hardware available). Validate 640×360 logical viewport/integer scale; target 26×26 logical minimum (52 physical pixels at 720p), 32×32 inventory slots. Do not increase unreviewed legacy controls globally because they may overlap fixed layouts. Check contrast, text overflow, focus visibility, touch targets and actual screenshot if owner wishes.
- Greenhaven: stand under HUD, open inventory/chest, search 'go'/'đá', filter favorite, leave/reopen; test with gamepad only and touch only.
- Transition between Greenhaven and Greenwood with menu closed, return, verify session-only state persists.
- Open/close/reopen rapidly during animation, in reduced-motion on/off. Closing releases gameplay input immediately; fading visuals receive no pointer/focus; no duplicate craft or transfer.
- Elara: finish one purchase/sale, compare coins/item counts, browse to page 8 and return; verify no auto trade on dialogue.
- Meadow: before Farmstead, insufficient wallet/material, exact costs, after purchase; place, rotate only bench, move only into empty pad, store, gather no more than daily condition allows. Inspect actual remaining counts and collision after model sync.
- Verify localization: no duplicate literal keys; direct strings and composed/dynamic values must be reviewed by native speaker on rendered screen.

## Not yet accepted / risks
No build, tests or screenshots executed, as requested by owner; no hardware/gameplay certification. The seven reference images do not prove runtime fidelity; runtime UI retains existing themes and actual item/NPC art. Legacy fixed-coordinate screens are not all structurally redesigned: some small touch controls, long conditional/dynamic strings, controller-specific physical routing and the full 720p–4K matrix remain to be checked and repaired if required. Full V7.8 UI/art signoff with AI00/AI03 pending integrated build. This package is a code/asset delivery, not a claim all V7.2 acceptance gates passed.

## Owner art-direction follow-up
The new V7.2+ art rules are recorded in [ART_DIRECTION](art/ART_DIRECTION.md#v72--original-16-bit-bright-cozy-production-rules-owner-update).
AI01 adds a palette-locked 16×16 four-season HUD seal with four distinct frames
each, a brief 600 ms presentation-only animation on season change, and a static
frame under reduced motion. The region label remains live and localized.
The original 32×32 character cell/foot pivot remain untouched; 16×32 describes
the approximate visible silhouette. No character animation or world assets
changed by AI01. Existing gameplay HUD frame size and input geometry unchanged.
Owner checks: load each season, verify proper badge and accent, enable Reduced
Motion to freeze the seal, verify no click capture by the seal/trim and no
change to simulation time. Added season frame, atlas and palette checks in
the V7.2 accessibility suite; not executed per owner instructions.

## Independent review correction
See [V7.2 correction handoff](AI01_V72_REVIEW_REPAIR.md) for revised placement
contract (eight cells), focus routing, owner branch portrait provenance, and
mandatory 4-resolution screen-by-screen matrix. It supersedes the previous
four-pad and fixed-layout notes. No runtime verification performed.
