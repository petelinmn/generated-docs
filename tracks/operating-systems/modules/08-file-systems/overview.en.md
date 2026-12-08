---
title: "File systems"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 08-file-systems
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# File systems

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A file system turns a storage device's array of blocks into a tree of named files. A file's metadata lives in an inode, and a directory maps names to numbers. Journaling survives crashes, and `fsync` makes data actually reach the disk.

## Key ideas

- A file name is not the file.
- A hard link is another name for the same inode.
- A write first lands in the page cache.
- A journal restores consistency.
- Atomic replacement is write to a temp file and rename.
- Paths from users must be validated.

## Minimal example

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

## When to use and when not

- ✅ Reliably saving configuration and data.
- ✅ Diagnosing "disk full" and permission problems.
- ❌ For transactional data use a database rather than files.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | files, directories, inodes, links |
| [2. Advanced](advanced.en.md) | cache, fsync, atomic writes, journaling |
| [3. Expert](expert.en.md) | file system internals, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 08-file-systems level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 08-file-systems level 6` |

## Related materials

- Prerequisites: [01 · What an OS does](../01-os-structure/overview.en.md)
- Next: [09 · I/O and asynchrony](../09-io-and-async/overview.en.md)
- Practice: [Linux](../../../linux/overview.en.md)
