# AI 03 — Menu & Settings V2.8

Branch base: feature/v2.6-bright-cozy-ui-preview. This component uses the existing Bright Cozy frames and does not change gameplay, save schema, or global release version (integration owner updates the latter).

## Delivered
- Animated title fireflies, with a static reduced-motion mode.
- Three existing adventure profiles, previews, continue/new adventure and recovery kept intact.
- Five outfit choices, name validation, four-way character preview and the Travelling Season introduction.
- Existing pause flow, resume, save with overwrite confirmation, return to title with confirmation.
- Quit confirmation from title; existing audio, locale, display scale, accessibility and touch preferences.
- Fullscreen and VSync controls, persisted in preferences schema 6; schemas 1–5 retain defaults.
- Short menu entrance fade respecting reduced motion, including paused gameplay. Modal closing remains immediate so input ownership cannot leak.

## Verification
Run Godot 4.7.2 .NET and `dotnet build`, then run `godot --headless tests/week280_menu_test.tscn`. Verify windowed/fullscreen, English/Vietnamese layout and motion settings in a graphical Windows session before release. No save deletion is introduced.

## Integration
Merge after reconciling PreferenceSession with the audio branch (preserve both schema additions) and shared theme changes. Keep existing scene and named-node paths for regression tests.

## Player experience follow-up
- Title help dialog gives controls and first-day guidance without changing canon.
- Random outfit selector uses existing five approved sprites; no new art.
- Starting a new adventure in an occupied slot requires a second click within five seconds. Selecting another slot clears the confirmation.
- Existing SceneArrivalFade provides reduced-motion-aware arrival transitions; no new scene ownership.
- User-supplied main menu artwork is pending delivery; retain existing texture path until approved artwork is provided.
