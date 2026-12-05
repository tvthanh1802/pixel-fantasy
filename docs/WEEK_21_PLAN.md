# Week 21 — NPC Friendship (v0.21.0-dev)

Optional demo community foundation; preserve The First Flow, Elara's seed trade and Garrick's workshop. Platonic friendship only; optional conversations and gifts, no penalty for ignoring them or missing days. Numbers are playtest hypotheses.

| Day | Implementation |
|---|---|
| 141 | Define two NPC relationship records, four ranks and daily limits |
| 142 | Original friendship emblem and gift UI art |
| 143 | Talk and gift model, preference catalog and atomic inventory mutation |
| 144 | Greenhaven friendship panel via G; nearby actions and remote overview |
| 145 | Rank-based dialogue, English/Vietnamese, existing modal guards |
| 146 | Save validation, migrate legacy snapshots, profile isolation |
| 147 | Automated regression, Windows export and review |

Each NPC starts at 0/100. Ranks: Acquaintance 0–19, Friend 20–49, Trusted friend 50–79, Close friend 80–100. Chat +2 once per NPC per in-game day; one gift per NPC per day. Elara accepts Moonroot (+8), Sunberry (+12), Frostbloom (+12); Garrick accepts Wood (+4), Wooden plank (+8), Stone fitting (+12). Gift only from bag, consumes one on success, capped at 100; no consumption if unavailable/maxed. Talk and gift stamps are independent. No relationship decay, romantic mechanics, unlock gate or added quests.

Press G anywhere in Greenhaven for status; near Elara or Garrick, the panel also offers chat and gifts. E retains old actions. Closing by G/Esc restores input. Clock pauses while panel is open. State fields default to zero when omitted; validate ranges and dates. Existing saves, quest rewards and crop/material balance unchanged.

Manual: both languages and large dialogue at 640×360, NPC proximity at different schedules, gifts/disabled buttons, next-day reset, max points, migration, profile switch and restart.
