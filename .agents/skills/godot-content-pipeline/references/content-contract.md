# Content Contract

Definition IDs identify rules content across versions. Instance IDs identify individual runtime copies. Localized names, source order, filenames, and array indexes are not stable IDs.

## Generic validator configuration

```json
{
  "files": [
    {
      "path": "rules/cards.json",
      "collection": "cards",
      "id_field": "id",
      "required": ["id", "name_key", "effects"],
      "enums": {"rarity": ["common", "rare", "legendary"]},
      "references": {"upgrade_id": "cards"}
    },
    {
      "path": "rules/characters.json",
      "collection": "characters",
      "id_field": "id",
      "required": ["id", "name_key"]
    }
  ]
}
```

Collections may be a top-level JSON array or an object field named by `collection`. Reference values may be strings, arrays, or null. The validator checks shape, required fields, duplicate IDs, enum values, and cross-collection references.

Keep effect vocabulary project-owned. Unknown effects should fail validation or be explicitly marked provisional with a reason and source reference.

## Asset manifest minimum

Each entry needs `name`, `author`, `source_url`, `license`, `retrieved`, `purpose`, `files`, and `sha256`. Also record modifications. Use an allowlist appropriate to the project; permissive code licenses and redistributable asset licenses are separate decisions.
