# AI 01: V2.7.1–V2.7.7 framework

This branch extends the global Aether theme without replacing individual screens owned by other workstreams.

| Milestone | Deliverable |
|---|---|
| 2.7.1 | 40×40 original botanical nine-slice frames, 10px margins, light/dark pixel inlays |
| 2.7.2 | 100 named glyph/action variants built from 25 base silhouettes; normal/selected/disabled/locked states at 16px and 32px |
| 2.7.3 | Reduced-motion-aware opacity helpers; safe immediate modal dismissal, optional nonmodal close fade, tab and notification transitions; native hover/pressed/focus styling and existing click sound |
| 2.7.4 | 12 native Godot control factories, no gameplay dependencies |
| 2.7.5 | Greenhaven, Aether, Frostlands, Moonlight, Parchment and HighContrast scoped themes |
| 2.7.6 | Bundled Vietnamese Noto Sans and Noto Serif headings (same OFL license), font-size theme variants 12–22, high contrast, existing display scale and reduced-motion preferences |
| 2.7.7 | Interactive showcase scene and automated tests |

## Integrate safely
```csharp
PFTheme.Apply(root, PFMaterial.Greenhaven, 14);
var window = PFComponents.PFWindow("Hành trang", out VBoxContainer body);
body.AddChild(PFComponents.PFItemSlot(PFIcon.Bag, "Túi đồ", true));
body.AddChild(PFComponents.PFProgressBar(65));
root.AddChild(window);
PFMotion.Reveal(window);
```
Do not mutate cached Theme or AtlasTexture instances. Use native containers and size flags; test at different resolutions. Apply theme to a panel root, not the entire scene, to avoid overriding another workstream. Icon suffixes Add/Remove/Upgrade represent action badges; they are not 100 independently drawn base silhouettes. Existing 12px atlas remains compatible. High contrast is a scoped preset, not a persisted gameplay preference. Display scale and reduced motion retain the existing settings implementation; font size and theme selectors are demonstrated in the lab. No gameplay settings schema changes.

Run `res://scenes/ui/ui_showcase.tscn` in Godot (F6). Run `res://tests/ui_framework_test.tscn` headless for resource and control validation. Rebuild pixel assets with `python docs/art/generate_ui_design_system.py`.
