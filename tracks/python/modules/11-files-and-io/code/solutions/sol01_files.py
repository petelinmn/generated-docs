"""Solution: exercises 1 to 3, file statistics, CSV to JSON and duplicate search.

Module: python/11-files-and-io (exercises)
Tests: uv run pytest -k files
"""

import csv
import hashlib
import json
from collections import defaultdict
from pathlib import Path


def file_stats(path: Path) -> dict[str, int]:
    text = path.read_text(encoding="utf-8")
    return {"lines": len(text.splitlines()), "words": len(text.split()), "chars": len(text)}


def csv_to_json(source: Path, target: Path) -> int:
    with source.open(newline="", encoding="utf-8") as handle:
        rows = list(csv.DictReader(handle))
    target.write_text(json.dumps(rows, ensure_ascii=False, indent=2), encoding="utf-8")
    return len(rows)


def find_duplicates(folder: Path) -> list[list[str]]:
    groups: dict[str, list[str]] = defaultdict(list)
    for path in sorted(folder.rglob("*")):
        if path.is_file():
            groups[hashlib.sha256(path.read_bytes()).hexdigest()].append(path.name)
    return [names for names in groups.values() if len(names) > 1]


if __name__ == "__main__":
    print("see tests for usage")
