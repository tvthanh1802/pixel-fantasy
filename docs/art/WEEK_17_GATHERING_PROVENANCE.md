# Week 17 original artwork
Built-in image generation prompt: "Original PixelFantasy cozy fantasy 2D pixel art game sprite atlas on genuine transparent canvas, exactly 3 columns and 2 rows of evenly spaced separate isolated sprites with ample empty margins, no labels or text. Top left a wood gathering site of short fallen branches and cuttable deadwood beside a little mossy stump (not a living tree), top middle the same depleted mossy stump with only a few tiny twigs, top right an iron axe with amber wooden handle and little teal wrapping as a clean diagonal inventory icon. Bottom left an exposed grey slate gathering deposit with small loose blue-gray rocks and moss, bottom middle same depleted flat rubble and moss, bottom right a simple iron pickaxe with wooden handle and teal wrapping as a clean diagonal inventory icon. All props viewed from front top-down 3/4 for 2D tilemap, earthy moss green, brown, slate, muted gold, crisp chunky 16-bit pixel clusters with dark outlines. No gradients, no shadows outside sprites, no background or ground tiles, no overlaps; each sprite fully within its independent cell."

Postprocessing: six 512x512 cells; alpha threshold 170; tight crop; aspect ratio preserving nearest-neighbour resize and bottom-center transparent padding; depleted sprites smaller in same world footprint. Tools are styled slate-colored fantasy field tools, no new metal ore required for prototype recipe.

| Asset path under assets/sprites | Size |
|---|---|
| environment/gathering/deadwood_ready.png | 36×28 |
| environment/gathering/deadwood_depleted.png | 36×28 |
| environment/gathering/slate_ready.png | 36×28 |
| environment/gathering/slate_depleted.png | 36×28 |
| ui/inventory/field_axe.png | 24×24 |
| ui/inventory/field_pickaxe.png | 24×24 |
