# V2.7 · AI 01 — UI Design System

Cozy fantasy UI foundation, derived from the V2.6 compact exploration hub.

- **Material:** light honey wood (#C48B4D), gold highlights (#FFE0A1), botanical pixel corner inlays; dark forest-green interior for readable captions.
- **Controls:** existing 32×24 nine-slice buttons, five role columns (default, primary, secondary, danger, selected) and normal, hover, pressed, disabled, focus rows. Hover-pressed reuses pressed; focus is an overlay. Existing click feedback respects reduced motion.
- **Icons:** 15 original 12×12 pixel glyphs on one atlas, warm two-tone palette. Existing indices are stable; new heart, leaf, close and home append at indices 11–14.
- **Typography:** bundled Noto Sans Regular (SIL OFL 1.1, license in assets/fonts), with Vietnamese glyphs and existing font-size hierarchy.
- **Integration:** project.godot already registers resources/ui/aether_theme.tres globally. HubSkin reads that same panel style; regular panels, panel containers, popups and tooltips use it. Buttons keep all states instead of normal-only HUD overrides.
- Preserve gameplay, anchor positions and input bindings; task does not redesign individual screens.

Regenerate deterministic textures with `python docs/art/generate_aether_ui.py` (Pillow). Inspect `tests/ui_design_system_test.tscn` for font coverage, state resources and shared frame validation.
