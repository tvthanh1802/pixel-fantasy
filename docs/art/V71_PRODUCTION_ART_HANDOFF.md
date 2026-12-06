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
