# Week 05 — Elara assets

Original atlas generated with built-in image generation, no third-party game assets. See [source atlas preview](references/week05_elara_atlas.png). Alpha threshold 180 removes semitransparent noise; crop each cell by opaque bounds, nearest-neighbor downscale and bottom-align onto fixed transparent canvas. Side sprite is mirrored for right-facing. One-pixel idle bob is procedural.

Prompt: "Create ONE original game asset atlas for PixelFantasy: Echoes of Aetheria, cozy top-down 2D RPG. Use crisp genuine low-resolution pixel art, restrained warm woodland palette, dark brown outlines, no smooth gradients, no text. Exact layout: 3 columns x 2 rows equally spaced, isolated art centered in each cell with generous transparent margins. TOP row: Elara front-facing full-body sprite, left-facing full-body sprite, back-facing full-body sprite (same adult herbalist character, chestnut braided hair, sage green tunic, cream apron, brown boots, small leaf pin, chibi 32px proportions from slight overhead view). BOTTOM row: expressive friendly head-and-shoulders portrait of the same Elara, rectangular wooden raised planter of purple and green medicinal herbs, small herbalist workbench with seed packets and terracotta pots. Transparent background, no ground shadow outside silhouettes, no letters, no grid lines. All six assets nonoverlapping. Distinct original character and props suitable for game implementation. Atlas, not a scene."

| File relative to assets/sprites | Size | Use |
|---|---|---|
| npc/elara/front.png | 32×32 | Facing down |
| npc/elara/side.png | 32×32 | Facing left/right |
| npc/elara/back.png | 32×32 | Facing up |
| npc/elara/portrait.png | 96×96 | Conversation panel |
| environment/garden/planter.png | 40×32 | Research garden |
| environment/garden/workbench.png | 40×40 | Seed keeper workspace |
