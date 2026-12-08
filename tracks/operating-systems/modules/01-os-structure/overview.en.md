---
title: "What an operating system does"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 01-os-structure
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# What an operating system does

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An operating system shares hardware between programs and protects them from each other. The kernel runs in privileged mode, applications in user mode, reaching the kernel through system calls. Files, processes, memory and networking are abstractions the OS builds over hardware.

## Key ideas

- Three jobs: abstraction, resource sharing, isolation.
- Two processor modes: user and kernel.
- A system call is the controlled entry into the kernel.
- Entering the kernel costs, hence buffering.
- The kernel checks permissions and arguments.
- Monolithic and microkernel designs trade differently.

## Minimal example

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

## When to use and when not

- ✅ Understanding permission errors, descriptors, buffers and I/O performance.
- ✅ The basis for containers and administration.
- ❌ Application code normally uses libraries rather than raw calls.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | kernel, system calls, errors |
| [2. Advanced](advanced.en.md) | modes, kernel designs, buffering |
| [3. Expert](expert.en.md) | syscall mechanics, reference, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 01-os-structure level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 01-os-structure level 6` |

## Related materials

- Prerequisites: [CPU and instructions](../../../computer-architecture/modules/03-cpu-and-instructions/overview.en.md)
- Next: [02 · Processes and threads](../02-processes-and-threads/overview.en.md)
- Practice: [Linux](../../../linux/overview.en.md)
