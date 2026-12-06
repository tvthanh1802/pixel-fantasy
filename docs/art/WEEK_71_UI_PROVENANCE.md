# Week 71 UI art provenance

All runtime art is original procedural pixel artwork, created by `generate_aether_ui.py` (Pillow) rather than using another game's sprites:
- `button_atlas.png`: 160×120, 25 tiles at 32×24 (five action roles × five button states).
- `panel_frame.png`: 32×32.
- `slot_normal.png`, `slot_hover.png`, `slot_selected.png`, `slot_pressed.png`: 32×32.
- `icon_atlas.png`: 132×12, eleven 12×12 action pictograms.
- `assets/audio/ui_click.wav`: 85ms original synthesized UI click, mono at 24 kHz.

The static asset preview is a nine-slice illustration of the actual runtime textures, not a screenshot of a running game. Keep nearest filtering at integer display scaling.
