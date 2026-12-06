# AI 02 — V3.4 Gameplay Feel & HUD
Base: integration/v3.2-bright-cozy-rc. Preserve existing Bright Cozy palette, assets, layout, input bindings and save format.
- HUD: faster objective collapse, keep hotbar readable during drag and touch; retain cinematic and minimal modes.
- Feedback: First Flow completion receipt, existing stacked pickup/XP receipts; avoid stacking arrival over completion.
- Animation: eased tool reach, brief character recoil returning to original anchor, contrasting combat contact marker.
- Camera: exponential frame-independent lead, integer pixel snapping, existing world bounds; no shake.
- Touch: continuous rescaled radial deadzone, existing pointer ownership and keyboard coexistence.
- Reduced motion: static tool/impact presentation, centered camera and no character displacement.
- Regression tests: Week72 HUD test adds 30/144 Hz lead comparison and touch deadzone endpoints.
Acceptance pending Godot .NET build, actual keyboard/mouse/touch playthrough and visual review on desktop/mobile.
