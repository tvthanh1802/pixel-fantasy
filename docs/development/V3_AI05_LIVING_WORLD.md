# V3.0 · AI 05 — Living World

Base: feature/week-201-260-aether-hud (V2.6). Feature branch only.
Greenhaven retains the existing independent tiled cottage (including upgraded tier), forge,
oak, shrub, stone, flower and character sprites. No static background replacement.

New original RGBA pixel sprites (Pillow generator in tools): fence, meadow bloom, grass
tuft, gravel, chimney smoke. All use nearest filtering. Decorations are placed on
existing dry grass/path tiles using a stable coordinate hash. Fence trim stays inside
the cottage footprint. Smoke follows both chimney locations and the cottage upgrade.
Two warm local lights follow the existing clock, not a second simulation clock.

Existing NPC, animal and player animation systems are retained. Tree/shrub/flower
sway is limited to one pixel and smoke is updated at 10 Hz, with reduced-motion and
rain gates. Collision, interaction ranges, save data, UI and other branches remain
unchanged. This branch does not bump the shared release version before integration.

Validation: run the dedicated scene tests/living_world_art_test.tscn after importing
assets in Godot 4.7.2 .NET; visually verify both cottage tiers and weather/dayparts.
