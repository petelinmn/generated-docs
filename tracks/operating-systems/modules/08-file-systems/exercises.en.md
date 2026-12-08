---
title: "Exercises: file systems"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: file systems

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Path normalization

**Task:** remove `.`, `..` and empty components.

**Expected result:**

```text
/a/c/d /etc
```

<details><summary>Hint</summary>

A stack of names.

</details>

<details><summary>Solution</summary>

```python
def normalize(path):
    parts = []
    for p in path.split("/"):
        if p == "..":
            if parts:
                parts.pop()
        elif p not in ("", "."):
            parts.append(p)
    return "/" + "/".join(parts)

print(normalize("/a/b/../c/./d//"), normalize("/../../etc"))
```

```text
/a/c/d /etc
```

String normalization ignores symbolic links.

</details>

## 2. 🟡 Stay inside the folder

**Task:** check a user path stays inside the base directory.

**Expected result:**

```text
True False False
```

<details><summary>Hint</summary>

`resolve` and `is_relative_to`.

</details>

<details><summary>Solution</summary>

```python
from pathlib import Path
import tempfile

def inside(base, user_path):
    base = Path(base).resolve()
    target = (base / user_path).resolve()
    return target.is_relative_to(base)

with tempfile.TemporaryDirectory() as d:
    print(inside(d, "reports/q1.txt"), inside(d, "../secret"), inside(d, "a/../../secret"))
```

```text
True False False
```

Validate the resolved path, not the request string.

</details>

## 3. 🔴 Journal replay

**Task:** apply only committed transactions.

**Expected result:**

```text
{'x': 1}
```

<details><summary>Hint</summary>

Buffer changes until `commit`.

</details>

<details><summary>Solution</summary>

```python
def replay(log):
    data, pending = {}, {}
    for record in log:
        if record[0] == "set":
            _, txn, key, value = record
            pending.setdefault(txn, []).append((key, value))
        elif record[0] == "commit":
            data.update(pending.pop(record[1], []))
    return data

log = [("set", 1, "x", 1), ("set", 2, "y", 2), ("commit", 1), ("set", 2, "x", 9)]
print(replay(log))
```

```text
{'x': 1}
```

The unfinished transaction 2 leaves no trace.

</details>
