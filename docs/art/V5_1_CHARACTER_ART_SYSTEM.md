# V5.1 — Character & Art System
Base: V5.0 RC. Original project art; no external sprite files imported. RPG Pixel Pack and Custom Character 2D are conceptual references only; their licenses have not been relied upon.
 
## Sprite contract
32×32 cells; 128×512 atlas; 16 directional idle/walk clips, 4 frames each; original regions and foot anchor unchanged. The generator emits visible-pixel ownership maps for body, hair, eyes, clothing and accessories. These are not full hidden silhouettes; swapping silhouettes requires new source art. Held equipment is an independent runtime sprite; existing selected-item and action-specific gear displays remain.
 
Wardrobe indices 0–7: travel, farmer, miner, fisher, spring, summer, autumn, winter. These are cosmetic garment palettes, not automatic seasonal switches or new equipment stats. Save data defaults missing wardrobe to 0. Menu and gameplay use the same cached frame generator. No new character gameplay mechanics.
 
Action presentation uses existing directional frames, timed movement offsets and existing tool icons. It is not a fully hand-drawn action atlas. The sleep, craft and fish events are presentation-only. Sit/interact are available as pose types, not new world interactions.
 
## Asset rules
Use original project palette, crisp pixels, transparent backgrounds, same 32px cell and anchor. Generate ownership maps via tools/build_character_layers.py. Verify exact recomposition, palette, lossless import and no mipmaps. Preserve portrait source art (Elara/Garrick 96px, Lyra 64px); use existing portrait UI bounds. Logo refinements are original geometric ornament on V4.1 logo, which uses DejaVu Serif. Existing provenance remains applicable. Do not import third-party art without recording license, author, source and modifications.

## V5.1 visual polish
Original generated illustration: `assets/sprites/ui/character_preview_glade.png` (428×360, UI illustration scope). Image-generation prompt: square character-free sunlit woodland glade, sandstone dais at bottom, flowers on edges, turquoise distant sky, clear center for actual sprite; Bright Cozy pixel-art aesthetic, no text or third-party art. Imported as lossless UI background; controls and character are separate live Godot nodes. Outfit buttons use the actual directional sprite; appearance controls display matching color swatches. No borrowed game interface or assets.
