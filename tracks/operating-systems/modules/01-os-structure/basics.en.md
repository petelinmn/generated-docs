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
updated: 2026-12-24
---

# What an operating system does: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic programming · **Time:** ~1 h

## What this module is about

The module opens the track and introduces the main idea: a program does not work with devices directly, it asks the kernel to. By the end of the module the reader can:

- explain what the kernel, user space and a system call are;
- work with file descriptors through `os.open`, `os.read`, `os.write`, `os.dup2`;
- tell a process exit code from a system call error.

## The model: the kernel as a gatekeeper

An **operating system** (OS) shares the processor, memory and devices between programs and isolates them from each other. Its main part is the **kernel**: code with full access to the hardware. Ordinary programs run in **user space** where direct access to devices is closed. The analogy is a bank: a client does not walk into the vault but asks a teller. A request to the kernel is a **system call** (syscall): `open`, `read`, `write`, `close`, `fork` and others. The result is a number (for example a file number) or an error code (`errno`) that the language turns into an exception.

```mermaid
flowchart LR
  P["program (user space)"] -->|"syscall: open, read, write"| K["kernel"]
  K --> D["disk, network, memory"]
  K -->|"result or errno"| P
```

## Preparation

Docker is needed to run the Linux container `python:3.13-slim`: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. The other examples run with ordinary Python 3.12 or newer.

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

## A scenario: file descriptors are numbers handed out by the kernel

The program opens files with the `open` system call, looks at the numbers handed out, closes one, redirects standard output with `dup2` and reads from a closed descriptor. It runs inside a Linux container (`python:3.13-slim`) because descriptors behave differently on Windows.

`app.py`:

```python
import os
import sys

a = os.open("/tmp/a.txt", os.O_CREAT | os.O_WRONLY | os.O_TRUNC)
b = os.open("/tmp/b.txt", os.O_CREAT | os.O_WRONLY | os.O_TRUNC)
print("descriptors:", a, b)

os.close(a)
c = os.open("/tmp/c.txt", os.O_CREAT | os.O_WRONLY | os.O_TRUNC)
print("lowest free number is reused:", c == a)

# redirect: make descriptor 1 (stdout) point to the file of descriptor b
sys.stdout.flush()
saved = os.dup(1)
os.dup2(b, 1)
print("this line goes to the file")
sys.stdout.flush()  # Python buffers output: flush before and after switching
os.dup2(saved, 1)
os.close(saved)

for fd in (b, c):
    os.close(fd)
print(repr(open("/tmp/b.txt").read()))

try:
    os.read(a, 10)
except OSError as e:
    print("closed descriptor:", e.errno, e.strerror)
```

```text
descriptors: 3 4
lowest free number is reused: True
'this line goes to the file\n'
closed descriptor: 9 Bad file descriptor
```

### Walkthrough

- Descriptors 0, 1 and 2, standard input, output and error, are already open so the first `open` got number 3 and the second 4: the kernel hands out the **lowest free** number.
- After `close(a)` the next `open` returned the number `a` again (`True`): numbers are reused. That is why a forgotten `close` leaks numbers and a double `close` may close somebody else's file.
- `dup2(b, 1)` made descriptor 1 a copy of descriptor `b`: an ordinary `print` wrote the line not to the screen but to the file `/tmp/b.txt` (the last output line shows the file content). This is how a shell implements `> file`: the program does not know about it. The calls `sys.stdout.flush()` before and after the switch are required: Python first accumulates output in its own buffer and without the flush the lines would land not where the descriptor pointed at the moment of `print`.
- The kernel rejects reading from a closed descriptor with the code `EBADF` (9, “Bad file descriptor”) and Python turns the code into an `OSError` exception.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| reading a file | `open()` and `with`: the library makes the system calls for you | manual `os.read` without need |
| redirecting a process output | `dup2` or `subprocess` with `stdout=` | a global replacement of `sys.stdout` |
| checking that a file exists and then opening it | open it and handle `FileNotFoundError` | a check before opening: the file may change in between |
| starting another program | `subprocess.run`, the exit code | `os.system` with a string |
| isolating programs from each other | OS processes | threads inside one process |

Comparison with analogues: System calls are the same in meaning in Linux, macOS and Windows but are named and behave differently: in Linux everything is a file with a descriptor, in Windows “handles” are used. Practice with a specific system is in the [Linux](../../../linux/overview.en.md) track; containers ([Docker](../../../docker/overview.en.md)) share one kernel and virtual machines have their own (module 10). How a language hides system calls is covered in the [Python](../../../python/overview.en.md) and [Go](../../../golang/overview.en.md) tracks.

## Try it yourself

1. What number will the first `os.open` get in an ordinary program and why?
2. What happens if `os.read` is called on a closed descriptor?
3. Why flush `sys.stdout.flush()` when replacing descriptor 1?

<details>
<summary>Answers</summary>

1. Number 3: 0, 1 and 2 are taken by the standard streams and the kernel hands out the lowest free number (scenario).
2. The kernel returns the error `EBADF` (9) and Python raises `OSError` (scenario).
3. Python accumulates output in its own buffer and without the flush the lines go not where the descriptor pointed at `print` (scenario).

</details>

## Summary

- An OS shares resources between programs and isolates them; the kernel is the only code with full access to devices.
- A program talks to the kernel with system calls, the result is a value or `errno`.
- A file descriptor is a number; the kernel hands out the lowest free one and `dup2` replaces the target of a number.
- Language libraries (buffers, exceptions) hide system calls but do not cancel them.
- A process exit code tells the parent how the work ended.

**Next:** how the kernel starts programs and how a process differs from a thread is in [module 02](../02-processes-and-threads/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Docker](../../../docker/overview.en.md)

## Sources

- [Python: os — File Descriptor Operations](https://docs.python.org/3/library/os.html#file-descriptor-operations)
- [OSTEP: Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/intro.pdf)
