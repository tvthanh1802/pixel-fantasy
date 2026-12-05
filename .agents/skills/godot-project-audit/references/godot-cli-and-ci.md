# Godot CLI and CI

## Executable discovery

Use this priority: explicit `GODOT_BIN`, executable on PATH (`godot`, `godot4`), standard macOS application paths, then platform-specific configured locations. Never commit a developer's absolute path.

## Hard-fail check

A reliable headless check requires all three conditions:

1. the process exits zero;
2. output contains its unique success marker;
3. output contains no project-policy error pattern.

Example:

```bash
python3 scripts/run_godot_check.py \
  --project . \
  --marker RULE_TESTS_OK \
  -- --script res://tests/run_rules_tests.gd
```

Default fatal patterns include `SCRIPT ERROR`, `Parse Error`, `ERROR:`, `WARNING:`, and `Failed loading resource`. Add narrow allow patterns only for understood engine output. Preserve logs as CI artifacts.

## Suggested CI order

1. JSON and asset manifest validation
2. editor parse/load
3. rule units
4. save and replay integration
5. UI smoke
6. fixed-seed exported smoke
7. simulation batch
8. platform export and artifact upload

Pin the Godot version and include export templates only in jobs that export.
