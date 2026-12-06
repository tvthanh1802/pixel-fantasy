# V5.4 — Advanced Action RPG (AI 02)
Base: integration/v5.0-living-fantasy-rc.
Reference: https://github.com/limbonaut/limboai — inspiration for separate state and transition responsibilities, not a runtime dependency.
- Preserve existing blade/bow/staff and combo timing. Hammer/dagger deferred until after demo.
- Greenwood prototype: hold C / gamepad right-stick click for 0.65 s then release to commit a two-point strike, 0.75 s recovery even on miss. Early release cancels. Damage, dodge, scene exit and blocked input cancel charge.
- Direction/range plus terrain ray checks for Greenwood and Mine melee; Lost City melee/ranged attacks and guardian pulses also respect terrain. This is not a new shape-based hitbox system.
- Slime stops during windup and recovery. Existing pursuit hysteresis and leash remain. Guardian alternates 62/100-pixel pulse radii with visible charge rings. Frontier dodge now actually moves the character.
- Impact markers show actual damage in Greenwood, Mine and Guardian; reduced motion keeps number stationary.
- Safe zones unchanged, no new assets, no save migration. Existing pickup, XP and gathering feedback retained.
- Six additional model checks; static git check only. Godot .NET build, runtime and device checks remain required.
- Deferred: charge integration for bow/staff and Mine, touch charge button, richer patrol/pathfinding and directional boss attacks, explicit hurtbox shapes.
