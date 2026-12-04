---
title: "Exercises: Files and I/O"
lang: en
track: python
kind: module
doc: exercises
slug: 11-files-and-io
part: 2
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exercises: Files and I/O

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 File statistics

**Task:** a function `stats(path)` returns the number of lines, words and characters of a text file, reading it line by line.

**Expected result:** `{'lines': 3, 'words': 7, 'chars': 34}`.

<details><summary>Hint</summary>

`for line in f`, the counters grow in the loop.

</details>

<details><summary>Solution</summary>

```python
from pathlib import Path


def stats(path: Path) -> dict[str, int]:
    lines = words = chars = 0
    with open(path, encoding="utf-8") as f:
        for line in f:
            lines += 1
            words += len(line.split())
            chars += len(line)
    return {"lines": lines, "words": words, "chars": chars}


Path("poem.txt").write_text("roses are red\nviolets are blue\nhi\n", encoding="utf-8")
print(stats(Path("poem.txt")))
```

```text
{'lines': 3, 'words': 7, 'chars': 34}
```

</details>

## 2. 🟡 CSV → JSON

**Task:** convert a CSV with orders to JSON: totals per customer, numbers as numbers, the result sorted by descending total; the functions work with file objects, the test uses `io.StringIO`.

**Expected result:** `[{"customer": "bob", "total": 45.5}, {"customer": "ann", "total": 30.0}]`.

<details><summary>Hint</summary>

`csv.DictReader(f)`, `defaultdict(float)`, `json.dump(..., out)`.

</details>

<details><summary>Solution</summary>

```python
import csv
import io
import json
from collections import defaultdict
from typing import TextIO


def totals(src: TextIO, out: TextIO) -> None:
    sums: defaultdict[str, float] = defaultdict(float)
    for row in csv.DictReader(src):
        sums[row["customer"]] += float(row["amount"])
    result = [{"customer": c, "total": t} for c, t in sorted(sums.items(), key=lambda kv: -kv[1])]
    json.dump(result, out)


src = io.StringIO("customer,amount\nann,10\nbob,40.5\nann,20\nbob,5\n")
out = io.StringIO()
totals(src, out)
print(out.getvalue())
```

```text
[{"customer": "bob", "total": 45.5}, {"customer": "ann", "total": 30.0}]
```

</details>

## 3. 🟡 Finding duplicates

**Task:** find files with identical contents in a directory tree: group by size, then by SHA-256 (reading in blocks).

**Expected result:** `[['a/one.txt', 'b/copy.txt']]`.

<details><summary>Hint</summary>

`defaultdict(list)` by `stat().st_size`, then `hashlib.file_digest`.

</details>

<details><summary>Solution</summary>

```python
import hashlib
from collections import defaultdict
from pathlib import Path


def duplicates(root: Path) -> list[list[str]]:
    by_size: defaultdict[int, list[Path]] = defaultdict(list)
    for p in root.rglob("*"):
        if p.is_file():
            by_size[p.stat().st_size].append(p)
    groups = []
    for same_size in by_size.values():
        if len(same_size) < 2:
            continue
        by_hash: defaultdict[str, list[str]] = defaultdict(list)
        for p in same_size:
            with open(p, "rb") as f:
                by_hash[hashlib.file_digest(f, "sha256").hexdigest()].append(p.relative_to(root).as_posix())
        groups += [sorted(g) for g in by_hash.values() if len(g) > 1]
    return sorted(groups)


for name, text in {"a/one.txt": "same", "b/copy.txt": "same", "b/other.txt": "diff", "c/x.txt": "longer text"}.items():
    path = Path("tree") / name
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")
print(duplicates(Path("tree")))
```

```text
[['a/one.txt', 'b/copy.txt']]
```

</details>

## 4. 🔴 Saving state safely

**Task:** a class `JsonStore(path)`: `load()` returns a dict (empty if there is no file), `save(data)` writes atomically; the path in `get_file(name)` must not escape the store directory.

**Expected result:** `{}`, `{'runs': 1}`, `{'runs': 2}`, `ValueError: unsafe name: '../etc/passwd'`.

<details><summary>Hint</summary>

`os.replace`; for the check — `(base / name).resolve().is_relative_to(base.resolve())`.

</details>

<details><summary>Solution</summary>

```python
import json
import os
import tempfile
from pathlib import Path


class JsonStore:
    def __init__(self, base: Path) -> None:
        self.base = base
        base.mkdir(parents=True, exist_ok=True)
        self.path = base / "state.json"

    def load(self) -> dict:
        try:
            return json.loads(self.path.read_text(encoding="utf-8"))
        except FileNotFoundError:
            return {}

    def save(self, data: dict) -> None:
        fd, tmp = tempfile.mkstemp(dir=self.base, suffix=".tmp")
        try:
            with os.fdopen(fd, "w", encoding="utf-8") as f:
                json.dump(data, f)
            os.replace(tmp, self.path)
        except BaseException:
            os.unlink(tmp)
            raise

    def get_file(self, name: str) -> Path:
        target = (self.base / name).resolve()
        if not target.is_relative_to(self.base.resolve()):
            raise ValueError(f"unsafe name: {name!r}")
        return target


store = JsonStore(Path("store"))
print(store.load())
for _ in range(2):
    data = store.load()
    data["runs"] = data.get("runs", 0) + 1
    store.save(data)
    print(store.load())
try:
    store.get_file("../etc/passwd")
except ValueError as e:
    print("ValueError:", e)
```

```text
{}
{'runs': 1}
{'runs': 2}
ValueError: unsafe name: '../etc/passwd'
```

</details>
