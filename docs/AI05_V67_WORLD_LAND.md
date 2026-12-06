# AI05 · V6.6–6.7 World & Land
Base: integration/v6.0-living-aetheria-rc (d6675f9). Demo extension, not a new tier.

## Gameplay
After purchasing Farmstead, travel from Greenhaven's Farmstead gate to the Meadow Board in the southeast. Interact to preview the four pads. Buy once for 45 coins, 3 wooden planks and 2 stone fittings. The price and harvest rate are provisional playtest hypotheses.
Select a pad and object (bench, flowers, herbs). Place on an empty pad, rotate a bench 90°, move to an empty pad, or store. Pads are separated by permanent walkable ground; the player's safety radius blocks placement. No freeform build grid or additional crop slots. Two matching nature beds give one honey or mistleaf per day outside rainy/winter weather, subject to bag capacity. The alternative is decorative space. Birds and butterfly sprites follow calendar/weather and reduced motion. Use normal save or lodge recovery.

## Integration
New optional fields on AwakeningProgress default to the legacy state; validate ownership, rotation, bounds, reward day and Farmstead tier. No change to shared save schema version or existing economy prices. Actual separate PNG sprites with a reproducible generator and registry; minor region details, upgraded interior props, and Farmstead seasonal layers. Existing Greenhaven/Greenwood terrain, collision, paths and Aether features are retained.

## Remaining demo work
Freeform grid, larger structures, new paths/secret regions, expanded natural resource simulation, manual rendered visual review and performance targets are not delivered by this patch. AI06 owns release-wide QA and real-machine FPS/soak.
