# Week 13 — Adventure Profiles & Playtest QoL
Scope: The First Flow. Do not expand the region or change quest economics.

| Day | Deliverable |
|---|---|
| 085 | Three isolated save paths; original save stays in slot 1 |
| 086 | Read-only preview: name, day, region, quest milestone |
| 087 | Title profile selector; safe selection and independent recovery |
| 088 | In-game slot indicator; existing overwrite safeguards |
| 089 | English/Vietnamese profile UI and original illustration |
| 090 | Isolation, migration, recovery and cold restart integration tests |
| 091 | Full regression and Windows package |

Acceptance: old saves still load without migration, switching slots does not mutate game state or any save, new adventures save only to selected slot, corrupted/backup-only slots are clearly distinguished and can recover independently. Settings remain global. Slot 1 is selected on fresh launch; returning to title keeps selected slot. Manual desktop and user playtest remain pending.
