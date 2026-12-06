import tempfile
import json
import hashlib
import unittest
from pathlib import Path
from qa_beta_evidence import inspect_save, LIMIT, inventory, ROOT

class EvidenceTests(unittest.TestCase):
    def test_save_boundary_and_privacy(self):
        with tempfile.TemporaryDirectory() as tmp:
            p = Path(tmp) / "copy.json"
            raw = b'{"Schema":3,"PlayerName":"Private"}'
            p.write_bytes(raw + b" " * (LIMIT-len(raw)))
            before = p.read_bytes()
            result = inspect_save(p)
            self.assertTrue(result["within_budget"])
            self.assertTrue(result["json_object"])
            self.assertEqual(result["schema"], 3)
            self.assertFalse(result["migration_verified"])
            self.assertNotIn("Private", str(result))
            self.assertEqual(before, p.read_bytes())
            p.write_bytes(before+b" ")
            self.assertFalse(inspect_save(p)["within_budget"])
            p.write_bytes(b"{broken")
            self.assertFalse(inspect_save(p)["json_object"])
    def test_inventory(self):
        report = inventory()
        self.assertGreater(len(report["assets"]), 0)
        self.assertFalse(report["provenance_reviewed"])
        self.assertEqual(report["localization_duplicate_keys"], [])
        for kind, counts in report["counts"].items():
            entries = [a for a in report["assets"] if a["classification"] == kind]
            self.assertEqual(counts["files"], len(entries))
            self.assertEqual(counts["png"], sum(a["path"].endswith(".png") for a in entries))
        manifest = json.loads((ROOT/"docs/qa/reference/inventory.json").read_text())
        self.assertEqual(len(manifest), 40)
        indexed = {a["path"]: a for a in report["assets"]}
        self.assertEqual(len({a["path"] for a in manifest}), 40)
        for entry in manifest:
            self.assertFalse(entry["runtime_evidence"])
            self.assertEqual(indexed[entry["path"]]["classification"], "reference")
            self.assertEqual(hashlib.sha256((ROOT/entry["path"]).read_bytes()).hexdigest(), entry["sha256"])

if __name__ == "__main__":
    unittest.main()
