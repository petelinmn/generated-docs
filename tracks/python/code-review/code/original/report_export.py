import os
from collections.abc import Iterable


def export_report(base: str, name: str, rows: Iterable[list[str]]) -> int:
    path = os.path.join(base, name)
    if not path.startswith(base):
        raise ValueError("invalid name")

    with open(path, "w", encoding="utf-8") as file:
        for row in rows:
            file.write(";".join(row) + "\n")

    return len(list(rows))
