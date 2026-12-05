---
name: godot-release-pipeline
description: Prepare and verify a Godot 4 desktop release. Use for export presets, GitHub Actions, Windows or macOS artifacts, smoke tests, hashes, versioning, licenses, release notes, prereleases, and release-readiness gates.
license: MIT
---

# Godot Release Pipeline

An export file is an input to release verification, not proof of readiness.

## Procedure

1. Confirm the target commit, clean or intentionally dirty state, version identifiers, Godot version, export templates, and release channel.
2. Run compile, rules, integrations, deterministic smoke, UI checks, content validation, and the agreed simulation gate.
3. Validate asset provenance and notices with `scripts/validate_asset_manifest.py`.
4. Export each platform from a pinned Godot version. Fail on missing artifacts or unexpected log errors.
5. Run the exported binary's fixed-seed smoke path, not only the editor version.
6. Verify platform architecture, signing status where applicable, and clean-directory startup.
7. Generate SHA-256 and byte sizes using `scripts/hash_artifacts.py`.
8. Record known limits, save compatibility, human-test status, and exact verification commands in release notes.
9. Use CI artifacts for candidate review; publish a GitHub release only after its required jobs pass.

Do not label a platform tested when it was only cross-exported. Keep third-party licenses outside the project's MIT grant. Never overwrite prior prerelease assets silently.

Read `references/release-gates.md` before defining a candidate.

## Done when

Artifacts are traceable to a commit, hashes are recorded, exported smoke tests pass on required environments, licenses reconcile, and every unmet human or platform gate is explicit.
