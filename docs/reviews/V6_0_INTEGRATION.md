# V6.0 Living Aetheria — integration RC
Base 02dde1e (integration/v5.0-living-fantasy-rc). Seven upstream branches merged with their full commit history:
- AI00 93ea99d character and art
- AI01 ffb392e management UI
- AI02 65bc534 combat
- AI03 ae78bff cinematic and audio
- AI04 fbb4c7f living story
- AI05 3963c1b land and living world
- AI06 0b7634d release quality

## Reconciliation
Combined localization (no duplicate keys), map custom pin + nearest journal artwork, both asset registry sections, combined QA baseline with higher stress/soak floors. Version synchronized to 6.0.0-alpha. Updated two historical image checks to explicitly assert the new 640x360 art paths, not legacy 320x180 dimensions. Audio tests now emit countable TC IDs for all 26 checks. Management shows authoritative Leyline progress and mastery-aware crafting costs; reuses UI rows. Modal close cancels animation tweens. Kept both saved presentation metadata and character wardrobe fields; no save schema bump. Asset sheet review: UI illustration and journal card intentionally differ in detail from terrain sprites; runtime world sprites retain original canvas footprints. Visual approval requires rendered gameplay, not contact sheets.
## Scope limits
Branch docs explicitly identify remaining work: layered character masks are not full hidden silhouettes or a complete hand-drawn action atlas; five leyline categories map current milestones rather than new separate puzzles; Alden is board dialogue; audio score is procedural placeholder; land decoration uses existing owned land, not a complete new purchasable parcel. Do not certify full V5 plan or public demo merely from integration. Hardware, visual, real saves and player experience gates remain pending.
