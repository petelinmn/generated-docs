import csv
import os
import tempfile
from collections.abc import Iterable
from pathlib import Path


def export_report(base: str, name: str, rows: Iterable[list[str]]) -> int:
    root = Path(base).resolve()
    path = (root / name).resolve()
    if not path.is_relative_to(root) or path == root:
        raise ValueError("invalid name")

    count = 0
    handle, temp = tempfile.mkstemp(dir=root, suffix=".tmp")
    try:
        with open(handle, "w", encoding="utf-8", newline="") as file:
            writer = csv.writer(file, delimiter=";")
            for row in rows:
                writer.writerow(row)
                count += 1
        os.replace(temp, path)
    finally:
        Path(temp).unlink(missing_ok=True)

    return count
