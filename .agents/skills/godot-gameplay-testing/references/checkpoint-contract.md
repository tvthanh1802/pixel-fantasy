# Checkpoint Contract

A checkpoint is a small, independently verifiable project state.

Record:

- intended behavior and explicitly excluded scope;
- files or systems expected to change;
- acceptance examples and edge cases;
- exact verification commands;
- observed output markers and metrics;
- remaining risks, provisional behavior, and human gates;
- git commit or working-tree status.

Use narrow checks during iteration. Before handing off, run every gate affected by the change and `git diff --check`. Do not claim release readiness from compilation alone, and do not call balance successful when only stability passed.
