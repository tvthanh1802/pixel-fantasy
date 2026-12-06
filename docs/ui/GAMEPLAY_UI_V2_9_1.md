# AI 04 — Gameplay system UI 2.9.1
Scope: interaction and inventory management; keep the existing save format, prices, recipe costs and progression rules. No changes to the shared HUD, title menu or global theme.

## Features
- Search item name in the selected language or stable item ID. Category and search are combined; nonmatching slots are dimmed rather than rearranged, preserving drag targets.
- In an open chest, click a stack to move it or Shift-click to move one item. Store matching sends items already represented in the chest from the backpack, protecting the eight hotbar slots; partial stacks fit as space permits.
- Shift-click a shop offer or recipe to perform up to five normal transactions. Each operation uses existing gameplay validation; execution stops on the first failure and reports the count actually completed.
- Shop tooltips display ownership and the reason an offer is disabled.
- Localized new controls and corrected page counts for non-multiple-of-16 capacities.

## Acceptance
Run the GameplaySystemUiTest scene and the existing NPC, crafting, cooking, UI, release and mastery test scenes with Godot .NET. Manually verify input focus, text clipping and hover at 720p and 1080p before merging; verify touch controls with the normal single-action buttons.
