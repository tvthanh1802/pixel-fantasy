# AI05 V4.6–4.8 — Living World
Base: V4.0 Bright Cozy RC. Scope: The First Flow visual polish, no new gameplay or save fields.

- V4.6: seasonal village terrain, meadow petals, fixed decorative cottage floor rug (separate from customizable decor).
- V4.7: seasonal woodland terrain, moss decals, low-density Aether motes gated by restored flow.
- V4.8: four grass palettes per region; rain-specific shoreline ripples; morning/cloudy local fog (stronger in forest/winter), existing rain, day/night and foliage effects retained.
- Terrain sources preserve all tile coordinates and collision polygons. Water stays on original atlas. Non-interactive overlays are attached below entities, not HUD, and do not create physics bodies.
- Effect budget: 48 anchors per region, at most 16 fog wisps and six Aether motes; redraw at 5 Hz, static when reduced motion is enabled.
- No static map background, new weather enum, RNG, save migration or third-party art.
- Visual acceptance requires in-game comparison across seasons; headless tests validate behavior rather than aesthetic quality.
