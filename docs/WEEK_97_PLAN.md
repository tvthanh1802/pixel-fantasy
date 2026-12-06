# Week 97 — Drag-and-drop inventory (Days 673–679)
Support direct bag/hotbar slot moves and chest transfers while the relevant panel is open. Equal items merge to capacity with remainder left in source; unlike items swap atomically. Preserve existing click transfer and quick sort (bag hotbar stays protected by sorting). Invalid, canceled, stale or full destinations must not mutate inventories.
