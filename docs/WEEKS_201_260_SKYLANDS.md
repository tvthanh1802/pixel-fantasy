# V2.60 technical candidate — Skylands & exploration HUD

Scope: optional full-game expansion after Awakening; First Flow remains independent.

| Milestone | Implemented |
|---|---|
| 2.1 | Style-linked Q skill, existing attack/pulse cooldown, weapon ranks |
| 2.2 | Aether forge: three ranks per style, crystal + fitting costs, improved reach and damage |
| 2.3 | Aether Vault with sentinel, phase change, atomic one-time cache |
| 2.4 | Reused projectile node, arrival-based hit, line-of-sight obstruction, patrol/charge/recovery behavior |
| 2.5 | Skylands landscape, skiff transit, material repair, beacon restoration and safe waystone to Greenhaven |
| 2.6 | Compact rustic region/quest, clock/date/weather/coins, hearts, hotbar, contextual clickable interaction, collapsible tools and save controls |

Progression: restore Lost City, deliver archive to Guild Board in Greenhaven, explore Vault via its Lost City gate. Upgrade a selected style at the forge. Calm the construct, claim the cache, repair the skiff and restore the beacon. Its 65 coins and safe waystone support returning to the community. Region access and ranks persist in schema 3; missing new fields read as defaults.

Original procedural sprites and terrain, no third-party air-combat code or assets. The skiff is a region transit, not a piloted airborne vehicle. The equipment extension uses style ranks, not armor/rarity/socket inventories. Skill upgrade cost, reach and sentinel hit counts are balance hypotheses pending playtest. HUD is an original implementation based on the supplied layout reference. 640×360 logical canvas retains integer-scaled output; review on a Windows device is pending.
