# V7.1 Production Art — AI00 handoff
Baseline: `6ff0a81cb88d5ce9265db2f6e9f722109c46c41a`. Branch: `feature/v7.1-7.8-production-character-art`. No main/integration merge.

## Assets and implementation
- 16 production art atlases + 16 matching semantic appearance mask atlases: 2 genders, 8 wardrobe selections, 17 actions, 4 cardinal directions and 4 keyframes (4,352 visible art cells). Each atlas is 128 × 2176; 32 × 32 cell, foot pivot (16,30); columns phase 0–3, rows action index × 4 + down/left/right/up. Existing eight-direction idle/walk is retained.
- New limb/torso/gear drawings per action; only established head pixels are reused as the independently owned head layer. No whole-idle sprite warping. Existing appearance masks recolor skin/hair/eyes in the production cells; tool upgrades use dedicated Copper Pickaxe and Watering Wand rows. The base player collision and save schema remain unchanged.
- Distinct spring petal mantle, summer short tunic, autumn flared long coat, winter fur collar/long coat. Idle and walk use seasonal geometry in CharacterLayers; action atlases have separate authored silhouettes. Existing appearance indices 4–7 are unchanged.
- ActionPoseArt, PlayerAnimation, PlayerController, ToolAction, FrontierWorld, GreenwoodWorld, AncientMineWorld wire the actual atlas into actions. Tool particles are retained, duplicate floating tool icon removed. Dodge/hurt use phase progression.
- Eight portrait files: neutral and happy for Elara, Garrick, Lyra, Alden. Established high-detail Elara/Garrick/Lyra portraits retained and locally modified; Alden original artwork. Runtime dialogue, crafting, memory and community requests select expressions. Elara's pre-existing happy portrait source remains credited.
- 56 existing inventory icons remapped to the approved Bright Cozy UI palette without resizing plus dedicated 24px Aether Crystal and Aether Lantern inventory icons. Item resources point to dedicated icons; world props retained.
- Exact seven previously reconciled assets: Meadow basket, bench, bird, flower bed, herb bed, waystone and Alden world sprite. Baseline already passed palette reconciliation (V7.0 review); V7.1 adds localized approved-palette highlights, preserves original alpha mask, dimensions and scene transforms. No global color remapping of scenery.
- Provenance and SHA-256 for each PNG: `V71_PRODUCTION_ASSET_MANIFEST.json`. Original assets and derivations use project repository terms; no new third-party artwork or independent third-party license. Repository baseline contains no general explicit SPDX license; do not assert a public commercial license.

## Owner verification (Godot 4.7.2 .NET, SDK 10.0.401, net8.0)
1. Fetch and switch to feature branch:
   ```sh
   git fetch origin
   git switch --track origin/feature/v7.1-7.8-production-character-art
   dotnet build -warnaserror
   godot --headless --editor --path . --import
   ```
   If existing local branch, switch and pull instead. Godot executable must be the .NET edition.
2. Optional asset and regression suites (Python Pillow required):
   ```sh
   python tools/test_v71_art.py
   godot --headless --path . res://tests/action_pose_art_test.tscn
   godot --headless --path . res://tests/character_layers_test.tscn
   python tools/qa_run.py --godot godot --jobs 2
   ```
3. Open Godot project and F5. Use isolated/new save for each test; preserve existing saves.
4. At character creation, select male and female, cycle palettes and Spring/Summer/Autumn/Winter. Expected: different hair silhouettes and selected colors; spring flared mantle, summer compact tunic, autumn coat tail, winter broader collar/body. Walk in eight directions; compare hero face and clothing with creation. Foot baseline stable; no bilinear blur.
5. Greenhaven: plant, water, harvest; chop fallen wood or gather stone in eligible region; craft with Garrick. Use base tool then upgrade to copper pickaxe/ watering wand by existing crafting. Expected: dedicated tool visible at the hand, distinct wind-up/contact/follow-through, four cardinal facing directions (diagonals choose dominant cardinal), no double floating icon. Sleep via bed. Fish via existing dock on Farm Island. No gameplay progression altered.
6. Greenwood/Ancient Mine: melee and Aether Pulse, dodge and take a hit; Frontier (when unlocked by existing quest) switch Blade/Bow/Staff and attack each direction. Expected separate melee, bow and staff sprites; phase progression and nearest filtering. Reduced motion uses phase zero.
7. Elara: initial dialogue and completed First Flow, Garrick: workshop and successful craft, Lyra: research before / after interpreting a record, Alden: requests before / after successful delivery. Expected neutral/happy portrait changes without changing identity. Other dialogue controls retain layout.
8. Open backpack and equipment; compare all items at native 24px (two pre-existing 16px Dunemint icons still display through KeepAspectCentered), check dedicated crystal/lantern icons and absence of clipped edges. Inspect Greenhaven Meadow and all three Alder/waystone locations; same collision and anchors, more visible accents.
9. Capture actual game screenshots if desired (not supplied by AI00 per updated acceptance). User-led runtime/visual acceptance remains separate from code delivery.

## Verification status
Under the previous acceptance policy, an intermediate revision compiled (0 warnings/errors) on SDK 10.0.401 with Godot 4.7.2 Mono; intermediate action suite 155 checks passed, and initial 3,840-frame static check passed. Additional 17-action atlas, masks, expression refinement, icon resources and final geometry were authored afterward; final branch is delivered for owner build/test and not represented as a verified release. No screenshot or full final regression is claimed. V7.8 cross-AI visual approval is independent.

## V7.1 follow-up — pixel clarity and stable camera (AI00)
Continuation from `0579bfa9858dff06201e758b6c9becfaa8df0bfd`. Original runtime atlases, masks, icons and world sprites preserved; two Alden portraits refined in the subsequent commit. V7.1 manifest remains 105 runtime entries; revised provenance for new portraits. New [contact sheets](references/v71_review/README.md) are excluded from runtime import.
- `project.godot`: explicit keep aspect, integer stretch at 640×360, nearest default retained; snap transforms on, snap vertices off. Godot 4 configures filtering on CanvasItem / project default, not PNG import. The 87 tracked imports for these assets already specify lossless, no mipmaps and no resize; the other 18 are generated during editor import.
- `CameraLookAhead.cs`: snap the final global position after player physics; not just the local lead. Force scroll after snapping, keep physics camera callback, disable smoothing, preserve camera limits and preference-controlled effects. Movement physics remains fractional. All runtime maps using shared World/Player receive the fix.
- Character animations retain the 32px frame foot baseline (16,30). Removed the extra whole-sprite offset on action frames. Added FilterClip to all ten original idle/walk frame resources and rebuilt appearance atlas regions. Explicit player sprite nearest; invalid action/missing appearance mask has fallback.
- `ActionPoseArtTest` now actually covers all 16 gender/wardrobe combinations and all 17 actions, region/phase/direction mapping, clipping and customized texture. `PixelCameraTest` checks project settings, fractional parent/world position, stable camera and player physics/pivot contract; updated Week85's authored-frame animation expectation. Expanded Python art manifest checks for hashes, dimensions, provenance, palette and masks.
- Build/tests not executed in this follow-up, per owner's instructions. For verification:
  ```sh
  git fetch origin
  git switch feature/v7.1-7.8-production-character-art
  git pull --ff-only
  godot --headless --editor --path . --import
  dotnet build -warnaserror
  godot --headless --path . res://tests/pixel_camera_test.tscn
  godot --headless --path . res://tests/action_pose_art_test.tscn
  godot --headless --path . res://tests/week85_adventure_test.tscn
  python tools/test_v71_art.py
  python tools/preview_v71_art.py
  ```
  If branch does not yet exist locally: `git switch --track origin/feature/v7.1-7.8-production-character-art`. Use Godot .NET executable. Confirm 1280×720 (2×), 1920×1080 (3×); full screen and windowed; walk straight and diagonally across Greenhaven/Greenwood/Ancient Mine/Meadow, reverse directions and walk near bounds; no stationary tile edge oscillation or fractional pixel scaling. Reduced motion on/off, dodge, damage and transitions; intentional hit kick is retained when reduced motion is off. Player collision must not change. Check 4 action phases with all outfits and compare foot placement. Actual frame pacing and visual approval remain owner-led.

### Alden final portrait refinement
The former placeholder-like Alden faces were replaced by an original generated two-expression anime-pixel portrait sheet, then deterministically packaged as the same two 64×64 RGBA PNGs with center pivot (32,32), binary alpha, no changed dialogue logic and no changes to his 32×32 world sprite. Source SHA-256: `f23e8595e575ca185a0ec81ec60883b6b431910febb1d38cebbf976c7c5079ba`. Reproduce from the source art: `python tools/import_v71_alden_portraits.py docs/art/references/v71_review/alden_source.png`. The production and review manifests record provenance. Manual check: Alden request dialogue before and after successful request; both faces maintain his gray hair, green cloak and lantern pin while the eyes/mouth change. No new trust or story conditions. Do not run legacy prototype portrait generator on production assets.
