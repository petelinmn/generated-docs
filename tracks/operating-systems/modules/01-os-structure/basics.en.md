---
title: "What an operating system does: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# What an operating system does: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic programming · **Time:** ~1 h

## Why it matters

Without an OS every program would drive the disk and network itself, and one bug would crash the whole machine.

## System calls

Open, read, write, close — all are requests to the kernel. The `os` module gives almost direct access to them.

```python
import os, tempfile

fd, path = tempfile.mkstemp()              # open
written = os.write(fd, b"hello\n")         # write
os.lseek(fd, 0, os.SEEK_SET)               # seek
data = os.read(fd, 100)                    # read
os.close(fd)                               # close
os.remove(path)                            # unlink
print(written, data)
```

```text
6 b'hello\n'
```

## Errors

The kernel returns an error code, and the language turns it into an exception.

```python
import errno

try:
    open("no-such-file.txt")
except OSError as e:
    print(type(e).__name__, e.errno == errno.ENOENT)
```

```text
FileNotFoundError True
```

## Processes and exit codes

```python
import os, subprocess, sys

child = subprocess.run([sys.executable, "-c", "import os; print(os.getpid())"], capture_output=True, text=True)
print(int(child.stdout) != os.getpid(), child.returncode)
```

```text
True 0
```

```python
import subprocess, sys

result = subprocess.run([sys.executable, "-c", "raise SystemExit(3)"])
print(result.returncode)
```

```text
3
```

## Beginner mistakes

- ❌ Not closing descriptors → ✅ `with`.
- ❌ Swallowing `OSError` → ✅ distinguish causes.
- ❌ Check existence then open → ✅ open and handle the error.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Docker](../../../docker/overview.en.md)

## Sources

- [Python: os — File Descriptor Operations](https://docs.python.org/3/library/os.html#file-descriptor-operations)
- [OSTEP: Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/intro.pdf)
