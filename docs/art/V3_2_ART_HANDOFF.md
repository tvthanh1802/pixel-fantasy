# V3.2 Bright Cozy — art handoff (approved direction; visual review pending)

Base: V3.0 Bright Cozy RC. This document does not authorize replacing existing assets.
The art lead owns title composition, logo and visual approval; AI 01 owns reusable UI components,
AI 02 HUD layout/interaction, AI 03 menu logic, AI 04 gameplay, AI 05 world art, AI 06 QA.

## Title composition brief
- Original Greenhaven sunrise, terracotta roofs, warm timber and the Aether water channel.
- Right side: village focal point and green landscape; left side: quiet negative space for title and buttons.
- No text or controls baked into background. Keep runtime labels localized.
- Preserve title menu input, save and settings behavior; do not touch AI 03 logic in parallel.
- Native viewport 640×360. Test title at 720p, 1080p, 1440p and 4K.
- Concept images are not runtime sprites.

## Palette direction (locked for world sprites)
Warm cream, honey wood, terracotta, leaf greens, clear sky blue, sparing Aether turquoise.
The canonical world palette is PALETTE_BRIGHT_COZY.json (32 colors). AI01’s existing 24-color UI palette remains a scoped exception pending visual harmonization; legacy title illustration remains unchanged.
Existing sprite library is legacy; no blanket recoloring. Tile 16×16, character sprite 32×32.
Use top-left lighting, local dark 1px outlines, flat 2–3 shade levels, nearest filtering.

## Read-only baseline
260 sprite PNGs; 186 exceed 32 visible RGB colors; 6 contain partial alpha.
These are findings, not automatic defects: existing artwork predates the proposed palette.
Title background: 320×180, 128 colors. Wanderer atlas: 128×512, 27 colors.
The dry trough contains 1090 visible RGB colors. Prioritize consistency when replacing assets.

## Audit workflow
Python 3 with Pillow. From repo root:
```sh
python tools/art_style_audit.py assets/sprites
python tools/test_art_style_audit.py
```
After palette approval, check only new assets in strict mode:
```sh
python tools/art_style_audit.py path/to/new/sprite.png --palette path/to/approved.json --grid 16 --strict
```
Palette file is a JSON array of 16–32 unique hex colors. Grid check is optional for UI
and other explicitly approved exceptions. Transparent pixels do not count toward color totals.
Visual checks (lighting, silhouette, pivot, grayscale, Art Playground) remain manual.
Record provenance per branch, then consolidate registry at integration.
