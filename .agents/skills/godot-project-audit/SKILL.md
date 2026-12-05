---
name: godot-project-audit
description: Audit an existing Godot 4 project before implementation. Use when adopting a project, establishing a trustworthy baseline, diagnosing unreliable tests, checking project structure, or selecting the next safe development checkpoint.
license: MIT
---

# Godot Project Audit

Establish facts before proposing architecture or changing gameplay.

## Procedure

1. Read repository instructions and inspect `git status`. Preserve unrelated changes.
2. Locate `project.godot`, its configured main scene, Godot version evidence, addons, test runners, exports, CI, content files, and license records.
3. Run `scripts/audit_project.py <project-root>` from this plugin. Treat its report as an inventory, not proof that the project works.
4. Locate Godot with `scripts/discover_godot.py`. Prefer `GODOT_BIN`, then PATH, then standard application locations.
5. Run the narrowest existing compile or parse check. Capture exit code and full logs.
6. Inspect test runners for false-positive behavior: swallowed errors, missing markers, warning-only failures, fixed absolute paths, and scripts that always return zero.
7. Trace one gameplay path from input through rules, state mutation, events, UI, AI, save, and test. Record where scene nodes own rule decisions or hidden state is leaked.
8. Report evidence under: baseline, high-risk gaps, missing evidence, and smallest next checkpoint.

Do not rewrite architecture during the audit. Do not infer test coverage from filenames alone. If compilation is already broken, the first checkpoint is a reproducible hard failure and the smallest repair.

Read `references/godot-cli-and-ci.md` for command patterns and `references/checkpoint-contract.md` before defining acceptance criteria.

## Output

Give exact commands, observed results, affected paths, and a short prioritized risk list. A checkpoint must have one concrete outcome and verifiable exit criteria.
