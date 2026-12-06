# Week 72 — Adventure HUD (Days 498–504)

- Replace flat header, guide, interaction and notification frames with the original Aether nine-slice skin.
- Read actual HP in all five regions, with a five-segment meter and numeric value. Use the real attack cooldown in the forest and mine; no stamina simulation or new gameplay restriction.
- Animate HP changes with bounded interpolation and stop processing when settled. Reduced-motion mode snaps directly to the latest model value.
- Give Elara a framed portrait and separate dialogue, navigation, coin balance, offers and feedback rows; preserve all nine shop pages and existing action IDs.
- Add the four-step First Flow progress strip to the existing region journal and retain its context-specific objective and map.
- Protect pointer input: decorative frames and meters ignore mouse events, existing quick actions and key bindings remain unchanged.
- Validate presentation in actual scene trees, EN/VI text, reduced motion, gameplay regressions and Windows packaging. Manual Windows visual acceptance remains pending.
