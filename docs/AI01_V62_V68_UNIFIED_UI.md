# AI01 — Unified Interface V6.2–V6.8

Base: integration/v6.0-living-aetheria-rc. Scope: presentation only; preserve saves, recipes, quest requirements and world simulation.

- Shared Bright Cozy theme now uses the existing original carved wood/moss nine-slice PNGs from management; shared HUD plates and Greenhaven scoped theme use the same family. Other explicit high-contrast/material themes remain available.
- Inventory and storage search traverses every real slot, jumps to the first matching page, displays totals and accepts localized or English names. Slot indices remain stable and page jumps cancel outstanding drag tokens.
- Recipe preview tooltips disclose actual output quantity, materials and craftable count.
- Legacy land, request, memory and field guide opening animations respect reduced-motion preferences. Land, trade dialogue, request and memory buttons accept keyboard/gamepad focus.
- Existing atlas, quest filter, equipment comparison, management calendar, inventory split and transfer remain intact.
- QA adds inventory bounds at 2x/3x/4x/6x and global-search checks to the existing layout harness. A true rendered visual/controller pass at the four target resolutions remains required; headless bounds are not visual acceptance.
- NPC birthdays and a dedicated species/plant encyclopedia need canonical data from their owning systems; do not invent dates or discoveries. Modal close remains immediate to avoid gameplay/input conflicts.
