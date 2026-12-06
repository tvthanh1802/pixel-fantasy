# AI 01 — V3.3 Advanced UI Design

Base: integration/v3.2-bright-cozy-rc. Scope: presentation only.

- Consolidate HUD plates using registered Bright Cozy design-system nine-slice wood, moss and aether frames.
- Reuse item sprite textures; missing art resolves to a cached category icon. Atlas routes and mastery ranks use existing pixel function/state icons, with textual state retained.
- Standardize modal reveal and immediate non-interactive close; tweens process while gameplay is paused. Pixel meters honor reduced motion.
- Backpack and chest custom tooltip cards show localized name, category, rarity, stack details and actual shop sell value (unit and stack); recipes and shop show matching information. Unsellable items are labeled explicitly.
- Quest, atlas and mastery panels expose keyboard focus; existing crafting and cooking controls are focusable.
- No changes to item prices, progression, save format, recipes or scene topology. No new art assets: existing registered assets are reused.
- Tests: ui_polish_test (value, Vietnamese, cached icon/frame, paused reveal and dismiss), ui_framework_test, ui_design_system_test, week300_bright_cozy_test, week71_ui_test, week90_mastery_test.
- Manual visual follow-up: inspect all panels at desktop/mobile scale, long Vietnamese labels and controller focus.
