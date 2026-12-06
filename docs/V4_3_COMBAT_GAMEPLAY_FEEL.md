# AI 02 — V4.3 Combat & Gameplay Feel
Base: integration/v4.0-bright-cozy-rc.

- Blade: three-step chain within 0.85 seconds, second strike recovery 0.40 s versus 0.45 s baseline; directional arcs alternate and finisher is larger.
- Bow: two-step chain, baseline interval; staff/pulse remains independent. Dodge, damage, miss (Greenwood), expiry and defense reset clear chain. No save schema change.
- Greenwood Slime: 0.45 s stationary windup, visible strike-radius indicator, 0.9 s recovery; leaving the pursuit zone cancels the warning. Damage only on resolution and within radius; existing dodge/ward rules remain authoritative.
- Camera lead reduced during dodge; no added shake. Existing reduced-motion settings respected.
- Existing audio cues retained, guardian contact sparks added. No new audio assets or reward changes.
- Balance: health, damage, dodge cooldown and rewards unchanged; review combat tuning after playtesting. No combat added to Greenhaven.
- 11 new model checks in Week06GreenwoodTest. Existing scene tests remain. Static diff check passed; Godot .NET runtime/build and manual device checks still required.

Manual checks: walk and dodge from the warning ring, attack during recovery, resolve all three blade steps, use bow/staff, change regions, verify Greenhaven safety and compare accessibility settings.
