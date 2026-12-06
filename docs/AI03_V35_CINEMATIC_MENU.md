# AI 03 — V3.5 Cinematic Menu
Base: integration/v3.2-bright-cozy-rc. Independent branch; no gameplay or save-schema change.

- TitleAtmosphere adds bounded 30 Hz drifts, stepped warm lighting and fireflies; reduced motion disables them.
- TitleMenu exposes optional MenuArtwork and MenuLogo Texture2D inspector properties. AI 00 artwork was not present in the checked-out base or project sources; legacy artwork remains the fallback. Assign approved assets in scenes/main/title_menu.tscn when delivered, record provenance. No replacement generated.
- Existing avatar art is reused on save buttons, with selected slot and backup/recovery retained.
- Character preview reports the current facing in a localized tooltip. Intro separates title/page count from story, preserving the three canon pages.
- SceneArrivalFade displays localized loading caption during accepted scene transition, hides it on completion/failure and respects reduced motion on arrival. This is not asynchronous resource streaming and no artificial progress is shown.
- Regressions: Week280MenuTest covers English/Vietnamese title switching, preferences, reduced motion, intro and save lifecycle. Graphical layout and loading visibility require desktop playtest.

## Follow-up
- Latest save selects the newest valid primary save by local file modification time (does not overwrite or load a slot automatically).
- Outfit preview supports the existing directional walk animation; reduced motion retains a static preview.
- Fixed transition overlay processing so an earlier arrival fade cannot dismiss the next loading caption.
- AI 00 player-art branch contains the gender-specific player sprites and save changes, not the requested logo/menu background. Leave that independent branch for integration rather than duplicating it.
