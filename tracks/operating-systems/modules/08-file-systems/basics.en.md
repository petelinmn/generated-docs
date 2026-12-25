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
updated: 2026-12-24
---

# File systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 01](../01-os-structure/basics.en.md) files were descriptor numbers. The module explains what stands behind a file name on disk. By the end of the module the reader can:

- explain an inode, a directory, a hard link and a symbolic link;
- understand when file data is really freed;
- update a file safely: a temporary file, `fsync`, an atomic rename.

## The model: a directory as a phone book

A device can only read and write blocks. A **file system** turns blocks into files with names, directories, rights and crash resilience. A file is described by an **inode** record: size, owner, rights and the location of data blocks, but not the name. A **directory** is a table “name → inode number”. The analogy is a phone book: a name leads to a number and the number to a subscriber; one subscriber may have several entries. An entry in a directory is a **hard link** and the link count in the inode shows how many names a file has. A **symbolic link** (symlink) is a separate file storing a path. Data is freed when the count of names fell to zero and the last descriptor is closed.

```mermaid
flowchart LR
  P["path /home/notes.txt"] --> D1["directory / : home → inode 2"]
  D1 --> D2["directory home : notes.txt → inode 3"]
  D2 --> I["inode 3: size, rights, blocks"]
  I --> B["data blocks"]
```

## Preparation

The scenario runs in a Linux container: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. The other examples run with ordinary Python.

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

## A scenario: names, links and a safe file replacement

A file gets a hard link and a symbolic link and is then deleted while a descriptor is open. After that a configuration is replaced safely: writing to a temporary file, `fsync` and an atomic rename. It runs in a Linux container.

`app.py`:

```python
import os
import tempfile

with tempfile.TemporaryDirectory() as d:
    path = os.path.join(d, "data.txt")
    with open(path, "w") as f:
        f.write("version 1")

    # a symbolic link is a file that stores a path; a hard link is another name for the inode
    sym, hard = os.path.join(d, "sym"), os.path.join(d, "hard")
    os.symlink(path, sym)
    os.link(path, hard)
    print("same inode: symlink", os.lstat(sym).st_ino == os.stat(path).st_ino,
          "| hard link", os.stat(hard).st_ino == os.stat(path).st_ino,
          "| links:", os.stat(path).st_nlink)

    # unlink while a file is open: the name goes, the data stays until the last descriptor closes
    fd = os.open(path, os.O_RDONLY)
    os.remove(path)
    os.remove(hard)
    print("name exists:", os.path.exists(path), "| link count:", os.fstat(fd).st_nlink,
          "| still readable:", os.read(fd, 20))
    print("symlink is now dangling:", os.path.islink(sym) and not os.path.exists(sym))
    os.close(fd)

    # safe update: write a temporary file, flush it to disk and rename (atomic replace)
    target = os.path.join(d, "config.json")
    with open(target, "w") as f:
        f.write("old")
    tmp = target + ".tmp"
    with open(tmp, "w") as f:
        f.write("new")
        f.flush()
        os.fsync(f.fileno())              # data reaches the disk before the rename
    os.replace(tmp, target)                # readers see either the old or the new file, never half
    print("after replace:", open(target).read(), "| tmp left:", os.path.exists(tmp))
```

```text
same inode: symlink False | hard link True | links: 2
name exists: False | link count: 0 | still readable: b'version 1'
symlink is now dangling: True
after replace: new | tmp left: False
```

### Walkthrough

- The hard link has the same inode number as the original: it is a second name of the same file and the link count is 2. A symbolic link is a separate file with its own inode that stores a path (`lstat` looks at the link itself and `stat` follows it to the target) so its inode is different (`False`).
- After both names are deleted the file is still reachable through the open descriptor: the link count became 0 but the data is freed when the last descriptor closes. So “deleted but the space was not freed” is a sign of a forgotten open file.
- The symbolic link stayed “dangling”: it stores a path along which there is no file any more.
- Replacing through a temporary file and `os.replace` is atomic: a reader sees either the old content or the new one but never half. `fsync` is needed so that data reaches the disk before the rename; without it after a power loss an empty file is possible.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a second name for a file | a hard link (within one FS) | a copy |
| a link to a directory or to another FS | a symbolic link | a hard one |
| updating a configuration reliably | a temporary file, `fsync`, `os.replace` | writing straight into the file: a crash leaves half |
| building a path | `pathlib` | string concatenation |
| freeing space | close the descriptors of a deleted file | a restart without finding the owner |

Comparison with analogues: File system work in Linux is covered in detail in the [Linux](../../../linux/overview.en.md) track; storage at the level of a database is in [databases](../../../postgresql/overview.en.md): the log and `fsync` solve the same durability task there. The directory hierarchy is a tree and so is close to [trees](../../../algorithms/modules/06-trees/overview.en.md). Object stores give up directories and work with flat keys.

## Try it yourself

1. What happens to the data if all names of a file are deleted while it is open?
2. Why does a hard link have the same inode and a symbolic link another?
3. Why is `os.fsync` needed before `os.replace`?

<details>
<summary>Answers</summary>

1. The data stays reachable through the descriptor and is freed when it closes (scenario).
2. A hard link is one more name of one inode; a symbolic link is a separate file with a path (scenario).
3. So that data reaches the disk before the rename: otherwise after a crash an empty file is possible (scenario).

</details>

## Summary

- A directory is a table “name → inode”; the file itself is described by the inode.
- A hard link is one more name, a symbolic link is a file with a path.
- Data is freed when there are no names and the last descriptor is closed.
- A safe update: a temporary file, `fsync`, `os.replace`.
- Paths are built with `pathlib`, the text encoding is given explicitly.

**Next:** how a program waits for slow devices without blocking is in [module 09](../09-io-and-async/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Hash tables and trees](../../../algorithms/modules/06-trees/overview.en.md)

## Sources

- [Python: pathlib](https://docs.python.org/3/library/pathlib.html)
- [OSTEP: Files and Directories](https://pages.cs.wisc.edu/~remzi/OSTEP/file-intro.pdf)
