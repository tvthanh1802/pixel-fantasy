# V5.2–5.6 Management UI
Base: integration/v5.0-living-fantasy-rc. Original Bright Cozy presentation; existing game rules retained.

- InventoryHud.Grid.cs separates slot interaction, sorting and filter logic from the HUD orchestration.
- Atomic explicit split and existing merge/swap; category sort keeps eight hotbar slots and invalidates stale drag. Favorite marks and filter persist per save; automatic matching deposit skips favorites. Ctrl-click toggles favorites in chest, and a focusable star button works in backpack.
- World atlas records visited region IDs separately from unlock state. Right click on region map toggles a custom local pin; custom pins are scene-local, not persistent. Existing quest pins and tracking retained.
- Compact management menu provides read-only calendar, economy, land/buildings, spirit creatures, Aether notes, community requests, NPC schedule, recipes, crop trade prices and mastery. Existing transaction panels remain authoritative.
- Ledger records successful credits/debits and buy/sell, not failed transactions. Legacy saves have zero recorded totals without inventing history. Metadata is optional and sanitized on restore.
- Existing controller focus and bilingual labels reused. New UI has focusable controls. Physical controller and real display acceptance remain manual.
- References: Godot Open RPG public repository (design inspiration only). Provided GLoot repository returned 404; no external implementation or art incorporated.
