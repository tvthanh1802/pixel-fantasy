# V7.3 AI02 handoff

Baseline 6ff0a81cb88d5ce9265db2f6e9f722109c46c41a. Optional Lost City training at (112,240): choose style, E or strike. Session hit counter; no material, coin or mastery reward. No additional area or quest gate. Existing material offering remains available.

AI00 contract proposal: authoritative FrontierWorld.ActionFrame while melee pending (0/1; impact at 80ms, frame 2 of a 160ms four-frame action), CharacterAction.Attack, direction vector, existing foot pivot (16,30) / 32×32; no atlas edits. Needs AI00 agreement and true action clips to verify frame-level sync.

Balance hypotheses: blade counter during guardian recovery adds charged damage bonus, staff interrupts windup and creates 0.6s/1.2s recovery. Existing bow projectile flight, dodge cooldown and reward caps retained. V7.7 economy/stamina review with AI04/05 still open.

Evidence: static asset validation and git diff --check only in environment without Godot .NET / dotnet. Runtime test added to Week200AwakeningTest; no real screenshot or runtime acceptance yet.
