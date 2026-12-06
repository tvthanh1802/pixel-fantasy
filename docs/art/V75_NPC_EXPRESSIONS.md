# AI04 — 16-bit NPC expressions and gameplay references

Generated 2026-12-06 using OpenAI image generation from existing original project NPC portraits/sprites. Rights: project-generated AI output, subject to applicable OpenAI terms and owner review; no third-party game artwork copied. Not a claim of independent copyright clearance.

| Path | Purpose/source prompt |
|---|---|
| assets/illustrations/npc_v75/elara_expressions.png | Elara, chestnut braid and leaf clip, cream/green gardener apron, four anime-pixel expressions |
| assets/illustrations/npc_v75/garrick_expressions.png | Garrick, curly gray-brown beard and leather apron, four expressions |
| assets/illustrations/npc_v75/lyra_expressions.png | Lyra, plum braid and teal-violet scholarly clothes, four expressions |
| assets/illustrations/npc_v75/alden_expressions.png | Alden, white hair/beard and green-gold coat, four expressions |
| docs/art/references/v75/first_flow_gameplay_storyboard.png | Six First Flow gameplay composition views, small stylized characters |
| docs/art/references/v75/greenhaven_restoration_comparison.png | Matched garden view, dry vs. restored, visual reference only |

Atlas geometry: 256×256 RGBA, four 128×128 cells in reading order neutral, happy, concerned, curious. Source quadrants nearest resampled to 120×120 with 4px padding; binary alpha threshold; 48-color per-atlas portrait palette, no dither. Portraits are static expression choices, not animation. World palette and gameplay sprites remain untouched. Reference boards resized to 768px width for documentation; not exact scale, final tiles, runtime screenshots, or collision maps. The playable character appearance is customizable; reference boards are not canonical outfits.

The expression chooser is `NpcDialoguePortrait`; every shared portrait UI surface uses this common source. AI00 production portraits are the canonical runtime appearance, while AI04 owns narrative expression selection. Verify visually at F5: Elara is concerned before water restoration, curious at channel discovery, happy after flow returns. Gifts and completed personal tasks show happy portraits, and Lyra is curious about the grove. No new save fields. 

## Independent review remediation — canonical AI00 portrait source
The original AI04 four-expression atlases above are superseded for runtime and retained only as historical concept references. All five UI consumers (Elara dialogue/shop, Garrick crafting shop, Friendship/personal quests, Alden community requests, Lyra memory) resolve AI00's production PNGs through NpcDialoguePortrait. Neutral and Happy remain mapped to the canonical AI00 portraits; Concerned and Curious now map to their dedicated AI00 production PNGs for all four NPCs. If a requested expression is missing or cannot be loaded, the loader attempts that NPC's Neutral portrait; if Neutral is also unavailable it returns null without throwing. See [shared per-file manifest](V75_SHARED_PORTRAIT_MANIFEST.json) for all 16 files and provenance. No changes to world sprites or animations. The original description above is historical and no longer describes runtime art.
