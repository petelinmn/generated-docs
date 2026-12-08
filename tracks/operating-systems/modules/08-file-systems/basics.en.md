---
title: "File systems: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# File systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## Why it matters

A device can only read and write blocks. Names, directories, permissions and crash safety are the file system's job.

## inodes and directories

A model: a directory is a "name → inode number" table, and a path is resolved component by component.

```python
inodes = {1: {"type": "dir", "entries": {"home": 2}},
          2: {"type": "dir", "entries": {"notes.txt": 3}},
          3: {"type": "file", "data": b"hello", "links": 1}}

def resolve(path, root=1):
    inode = root
    for name in path.strip("/").split("/"):
        inode = inodes[inode]["entries"][name]        # a directory maps names to inode numbers
    return inode

number = resolve("/home/notes.txt")
print(number, inodes[number]["data"])
```

```text
3 b'hello'
```

## Working from code

```python
import tempfile
from pathlib import Path

with tempfile.TemporaryDirectory() as d:
    root = Path(d)
    (root / "data").mkdir()
    f = root / "data" / "a.txt"
    f.write_text("hi", encoding="utf-8")
    print(f.read_text(encoding="utf-8"), f.stat().st_size, sorted(p.name for p in root.rglob("*")))
```

```text
hi 2 ['a.txt', 'data']
```

## Hard links

A file lives while at least one name or open descriptor refers to it.

```python
import os, tempfile

with tempfile.TemporaryDirectory() as d:
    a, b = os.path.join(d, "a"), os.path.join(d, "b")
    with open(a, "w") as f:
        f.write("data")
    os.link(a, b)                                    # a second name for the same inode
    print(os.stat(a).st_ino == os.stat(b).st_ino, os.stat(a).st_nlink)
    os.remove(a)
    print(open(b).read(), os.stat(b).st_nlink)
```

```text
True 2
data 1
```

## Beginner mistakes

- ❌ Concatenating path strings → ✅ `pathlib`.
- ❌ Opening text without an encoding → ✅ `encoding="utf-8"`.
- ❌ Assuming deletion frees space at once → ✅ an open file still occupies blocks.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Hash tables and trees](../../../algorithms/modules/06-trees/overview.en.md)

## Sources

- [Python: pathlib](https://docs.python.org/3/library/pathlib.html)
- [OSTEP: Files and Directories](https://pages.cs.wisc.edu/~remzi/OSTEP/file-intro.pdf)
