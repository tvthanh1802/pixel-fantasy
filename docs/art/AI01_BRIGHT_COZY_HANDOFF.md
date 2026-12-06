# AI 01 — Bright Cozy UI handoff
## Plan and scope
1. Lock the 24-color UI-only palette; retain the existing 16px grid, 32px nearest variants.
2. Standardize the original nine-slice buttons, botanical panel, inventory slots and pixel atlas without changing region sizes or API.
3. Share the existing global theme, new PFInfoPanel and scoped material variants.
4. Keep hover/press click feedback, reduced-motion, 200ms tooltip delay and warm arrival fade.
5. Preserve bundled Vietnamese Noto Sans and Noto Serif.
6. Verify palette, alpha, dimensions, resource tests and regression. Visual in-game QA remains a separate acceptance gate.

## Usage
`PFComponents.PFInfoPanel("Nhiệm vụ", "Khôi phục nguồn nước")` creates a reusable information panel. Existing PFTheme and AetherButtonSkin APIs remain compatible. The UI palette applies to these UI asset families only, not world art; high contrast is an explicit accessibility exception. Legacy controls intentionally keep cream text on dark moss/sky interiors for readability.

## Reproduce
Run existing `generate_aether_ui.py` and `generate_ui_design_system.py` first if rebuilding their original assets, then `python docs/art/standardize_bright_cozy.py`. The last script also validates binary alpha and the exact palette. All sprites are scripted original project artwork. See ASSET_REGISTRY and ART_DIRECTION.

## Acceptance
Asset comparison against prior UI frame/button sheet: same silhouettes, sizes and pixel boundaries; brighter wood and sky/moss fill. No character/pivot or world-objects changed. Visual acceptance in Art Playground/F5 and full resolution/input QA must still be performed by integration QA.
