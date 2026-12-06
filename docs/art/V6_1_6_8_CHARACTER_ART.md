# V6.1–V6.8 character art — implementation checkpoint

Base: V6 integrated release candidate. This checkpoint adds a runtime action-pose presentation layer, not a hand-drawn replacement atlas. The 32px customized idle cell is transformed in integer pixel space for action-specific poses, four samples per action. The source SpriteFrames resource, gameplay collision and save schema remain unchanged. The overlay uses the existing sprite origin and a bounded cache. Dodge and hit presentation follow the actual controller/combat state. Existing tool presentation remains independent.

Remaining: high-resolution original male/female silhouette redesign, full independently authored body/hair/clothing/weapon layers with occluded pixels, truly hand-drawn action cycles and directional weapon animation, distinct seasonal garment silhouettes, comprehensive NPC expressions and item icon refresh. Do not represent this checkpoint as completion of those tasks.

Local V5.1-derived regression harness: build 0 warnings/errors; 130 pose cases and 31 combat cases pass. Full V6 merged-source QA and visual review remain necessary.

Elara happy portrait: original image-generation edit of the project's existing Elara portrait, retaining leaf clip, chestnut hair and herbalist costume; smiling closed eyes. Transparent 96×96 runtime asset. Dialogue switches to this expression upon completion of First Flow, excluding the trading view.
