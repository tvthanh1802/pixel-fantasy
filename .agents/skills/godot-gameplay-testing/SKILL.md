---
name: godot-gameplay-testing
description: Create or harden Godot 4 gameplay tests and CI. Use for headless rule tests, integration tests, fixed-seed replay tests, export smoke tests, regression coverage, false-positive test runners, or warning and error log gates.
license: MIT
---

# Godot Gameplay Testing

Build a layered suite whose failures cannot masquerade as success.

## Test layers

1. Parse and load: project opens headlessly without script errors.
2. Rule units: costs, targets, movement, damage, statuses, state transitions, and invalid commands.
3. Integrations: full turns, elimination, deck cycles, empty states, pending choices, and save restoration.
4. Determinism: identical seed and commands yield identical events and normalized snapshots.
5. Export smoke: the exported executable completes a fixed scenario and exits zero.
6. UI smoke: target viewports, focus, scaling, overlays, and text containment.

## Procedure

1. Reproduce the bug or risk with the narrowest test first.
2. Require a unique success marker from each Godot runner.
3. Use `scripts/run_godot_check.py` so non-zero exits, engine errors, warnings, load failures, or missing markers fail the process.
4. Keep logs as CI artifacts on failure.
5. Add a regression test that fails on the old behavior before declaring a fix complete.
6. Run the narrow check, then the affected suite, then the release gate only when justified.

Do not make all warnings fatal without documenting project policy and allowlisted engine noise. Never accept a green wrapper around a failed inner process.

Read `references/godot-cli-and-ci.md` and `references/checkpoint-contract.md`.

## Done when

The intended defect is reproduced and guarded, the runner returns meaningful exit codes, success markers are mandatory, and evidence names the exact environment and command.
