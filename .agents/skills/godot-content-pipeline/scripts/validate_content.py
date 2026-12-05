#!/usr/bin/env python3
"""Validate JSON collections, stable IDs, enums, and references from a config."""

from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path
from typing import Any


def load_json(path: Path) -> Any:
    with path.open(encoding="utf-8") as handle:
        return json.load(handle)


def collection(payload: Any, name: str) -> list[dict[str, Any]]:
    value = payload if isinstance(payload, list) else payload.get(name) if isinstance(payload, dict) else None
    if not isinstance(value, list) or not all(isinstance(item, dict) for item in value):
        raise ValueError(f"collection {name!r} must be an array of objects")
    return value


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--config", required=True)
    args = parser.parse_args()
    config_path = Path(args.config).resolve()
    root = config_path.parent
    errors: list[str] = []
    try:
        config = load_json(config_path)
    except (OSError, json.JSONDecodeError) as error:
        print(f"CONTENT_INVALID: {error}", file=sys.stderr)
        return 1
    loaded: dict[str, list[dict[str, Any]]] = {}
    ids: dict[str, set[str]] = {}
    specs = config.get("files", []) if isinstance(config, dict) else []
    for spec in specs:
        try:
            name = spec["collection"]
            items = collection(load_json(root / spec["path"]), name)
            loaded[name] = items
            id_field = spec.get("id_field", "id")
            seen: set[str] = set()
            for index, item in enumerate(items):
                prefix = f"{name}[{index}]"
                for field in spec.get("required", []):
                    if field not in item or item[field] in (None, ""):
                        errors.append(f"{prefix}: missing required field {field}")
                item_id = item.get(id_field)
                if not isinstance(item_id, str) or not item_id:
                    errors.append(f"{prefix}: invalid {id_field}")
                elif item_id in seen:
                    errors.append(f"{prefix}: duplicate ID {item_id}")
                else:
                    seen.add(item_id)
                for field, choices in spec.get("enums", {}).items():
                    if field in item and item[field] not in choices:
                        errors.append(f"{prefix}: invalid {field}={item[field]!r}")
            ids[name] = seen
        except (KeyError, OSError, json.JSONDecodeError, ValueError) as error:
            errors.append(str(error))
    for spec in specs:
        name = spec.get("collection")
        for index, item in enumerate(loaded.get(name, [])):
            for field, target in spec.get("references", {}).items():
                values = item.get(field)
                values = values if isinstance(values, list) else [] if values is None else [values]
                for value in values:
                    if value not in ids.get(target, set()):
                        errors.append(f"{name}[{index}]: {field} references missing {target} ID {value!r}")
    if errors:
        print("CONTENT_INVALID", file=sys.stderr)
        for error in errors:
            print(f"- {error}", file=sys.stderr)
        return 1
    print(f"CONTENT_OK: {sum(len(items) for items in loaded.values())} items in {len(loaded)} collections")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
