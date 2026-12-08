---
title: "File systems: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# File systems: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Page cache and fsync

`write` copies data into the kernel cache and returns; the device gets it later. `fsync` waits until the file's data is written; to make a new name durable the directory is synced too.

## Atomic replacement

Readers see either the old file or the new one, complete.

```python
import os, tempfile

def atomic_write(path, data):
    directory = os.path.dirname(path) or "."
    fd, tmp = tempfile.mkstemp(dir=directory)       # same file system as the target
    try:
        with os.fdopen(fd, "wb") as f:
            f.write(data)
            f.flush()
            os.fsync(f.fileno())                    # data first
        os.replace(tmp, path)                       # then the atomic switch
    except BaseException:
        os.unlink(tmp)
        raise

with tempfile.TemporaryDirectory() as d:
    target = os.path.join(d, "config")
    atomic_write(target, b"v1")
    atomic_write(target, b"v2")
    print(open(target, "rb").read(), os.listdir(d))
```

```text
b'v2' ['config']
```

## Journaling

The intent is first written to a journal and committed, then the blocks themselves change. After a crash uncommitted work is discarded and committed work replayed.

```python
class Disk:
    def __init__(self):
        self.blocks, self.journal = {"a": 100, "b": 0}, []

    def transfer(self, amount, crash_at=None):
        new = {"a": self.blocks["a"] - amount, "b": self.blocks["b"] + amount}
        self.journal.append(("txn", new))
        if crash_at == "before_commit": return
        self.journal.append(("commit",))
        if crash_at == "after_commit": return
        self.blocks.update(new)
        self.journal.clear()

    def recover(self):
        if self.journal and self.journal[-1] == ("commit",):
            self.blocks.update(self.journal[0][1])        # redo
        self.journal.clear()                               # otherwise discard
        return self.blocks

for point in ("before_commit", "after_commit"):
    d = Disk()
    d.transfer(30, crash_at=point)
    print(point, d.recover())
```

```text
before_commit {'a': 100, 'b': 0}
after_commit {'a': 70, 'b': 30}
```

## Best practices

- Write configuration atomically.
- Check free space and free inodes.
- Resolve paths and check they stay inside the allowed directory.

## Common mistakes

- ❌ Overwriting an important file in place → ✅ a temp file and `os.replace`.
- ❌ A temp file on another file system → ✅ the rename will not be atomic.

## Comparison with other tracks

Databases use the same technique — a write-ahead log (WAL).

## Related materials

- Next: [expert theory](expert.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
- [Linux man-pages: fsync(2)](https://man7.org/linux/man-pages/man2/fsync.2.html)
- [OSTEP: Crash Consistency — FSCK and Journaling](https://pages.cs.wisc.edu/~remzi/OSTEP/file-journaling.pdf)
