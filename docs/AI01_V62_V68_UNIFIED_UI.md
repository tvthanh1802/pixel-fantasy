# AI01 — Unified Interface V6.2–V6.8

Base: integration/v6.0-living-aetheria-rc. Scope: presentation only; preserve saves, recipes, quest requirements and world simulation.

- Shared Bright Cozy theme now uses the existing original carved wood/moss nine-slice PNGs from management; shared HUD plates and Greenhaven scoped theme use the same family. Other explicit high-contrast/material themes remain available.
- Inventory and storage search traverses every real slot, jumps to the first matching page, displays totals and accepts localized or English names. Slot indices remain stable and page jumps cancel outstanding drag tokens.
- Recipe preview tooltips disclose actual output quantity, materials and craftable count.
- Legacy land, request, memory and field guide opening animations respect reduced-motion preferences. Land, trade dialogue, request and memory buttons accept keyboard/gamepad focus.
- Existing atlas, quest filter, equipment comparison, management calendar, inventory split and transfer remain intact.
- QA adds inventory bounds at 2x/3x/4x/6x and global-search checks to the existing layout harness. A true rendered visual/controller pass at the four target resolutions remains required; headless bounds are not visual acceptance.
- NPC birthdays and a dedicated species/plant encyclopedia need canonical data from their owning systems; do not invent dates or discoveries. Modal close remains immediate to avoid gameplay/input conflicts.

## Follow-up completion

- Nature catalog is a separate tab inside the field guide, not a replacement for the 12 existing milestones. Seven plant records load the real crop specifications and resource icons; two sanctuary entries reveal names, food, gifts and trust only after existing observation state is set. No new save flags or reward changes.
- Birthday reminders use the existing 14-day seasons and wrap correctly across the annual boundary. Proposed UI-only dates: Elara Spring 6, Garrick Summer 9, Lyra Autumn 4, Alden Winter 11. AI04 can approve/change these dates before integration; no birthday gift bonuses or NPC scheduling changes are implied.
- Inventory, journal, guide, equipment, mastery and management fade out for 150ms with recursive input disabled immediately and reduced-motion override. Immediate reopening cancels the previous fade. Other modal owners retain synchronous closure.
- Headless regression and mathematical layout tests do not certify rendered screenshots or physical controller operation; Xorg graphical startup was blocked by the execution environment.
