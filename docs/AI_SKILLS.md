# PixelFantasy · Agent Skills

This repository vendors a focused set of Agent Skills for Codex and other compatible agents. They are Markdown skill folders under `.agents/skills/`; they do not add game-runtime dependencies.

## Installed skills

### Game development routing and implementation
- `router`
- `godot-csharp`
- `godot-nodes-scenes`
- `godot-2d-movement`
- `godot-tilemap`
- `godot-physics`
- `godot-animation`
- `godot-resources`
- `godot-export`
- `create-game-assets`
- `game-ai`
- `save-systems`
- `rpg`
- `survival-crafting`
- `game-docs`

### Quality and release workflows
- `godot-project-audit`
- `godot-gameplay-testing`
- `godot-content-pipeline`
- `godot-release-pipeline`

The project-specific `pixelfantasy-design` skill remains authoritative for Aetheria canon and The First Flow.

## Sources and licenses

| Source | Pinned revision | License | Installed scope |
|---|---|---|---|
| [awesome-gamedev-agent-skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills) | `523eb36dee00ab9c4c1d7a5eff1406e49ea5bc10` | Apache-2.0 | Router, Godot 4.7, asset, AI, save, RPG, survival-crafting and documentation skills |
| [codex-godot-game-studio](https://github.com/jeffxuan/codex-godot-game-studio) | `5fe144b14c6ad6fd135a0bf65e2c356b2c2bd213` | MIT | Project audit, gameplay testing, content pipeline and release pipeline skills |

Full license texts are retained in `licenses/third-party/`. Source skill text and selected bundled references/scripts are retained beside their skills. Review upstream licenses before redistributing this repository.

## Use

Codex discovers project skills from `.agents/skills/<skill-name>/SKILL.md`. Start game-development tasks with `router`, then load only the minimal relevant skills. For PixelFantasy, preserve the pinned Godot .NET toolchain and project invariants in `AGENTS.md`.

## Boundaries

- Skills are guidance and helper scripts, not proof that code compiles or a game runs.
- Never report PASS without running the actual check and retaining its command/output.
- Visual quality requires a real runtime/editor screenshot and human review.
- Asset provenance and commercial-use rights must be recorded per asset; unknown rights remain blocked from shipping.
