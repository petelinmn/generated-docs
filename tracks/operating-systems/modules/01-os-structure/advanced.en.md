---
title: "What an operating system does: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# What an operating system does: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Two modes

Privileged operations in user mode raise a fault. A system call switches mode and transfers control to an address chosen by the kernel.

```mermaid
sequenceDiagram
    participant P as Program (user mode)
    participant K as Kernel (kernel mode)
    P->>P: disable interrupts directly
    Note over P: the processor raises a fault: the instruction is forbidden
    P->>K: system call (trap)
    Note over K: mode switched, the entry address is set by the kernel
    K->>K: check and perform
    K-->>P: result, user mode again
```

## Checks in the kernel

The kernel does not trust the caller and checks permissions itself on every call.

| Call | What the kernel checks | Result |
|---|---|---|
| `ann` reads `/etc/motd` | the file exists, reading is allowed to everyone | the data |
| `ann` reads `/etc/shadow` | the file belongs to `root`, no permission | `EACCES` |
| `root` reads `/etc/shadow` | the owner | the data |
| `ann` calls an unknown operation | there is no such call | `ENOSYS` |
| reading a path that does not exist | there is no file | `ENOENT` |

## Buffering

A thousand one-byte writes are a thousand kernel entries. A buffer in the process merges them.

```python
import io

class Device(io.RawIOBase):
    calls = 0
    def writable(self):
        return True
    def write(self, data):
        Device.calls += 1                  # stands for one system call
        return len(data)

raw = Device()
for _ in range(1000):
    raw.write(b"x")
unbuffered = Device.calls

Device.calls = 0
with io.BufferedWriter(Device(), buffer_size=256) as buffered:
    for _ in range(1000):
        buffered.write(b"x")
print(unbuffered, Device.calls)
```

```text
1000 4
```

## Kernel designs

A monolithic kernel (Linux) keeps drivers and file systems inside. A microkernel moves them into processes: stronger isolation but more transitions.

```mermaid
flowchart LR
    subgraph M["Monolithic kernel: 1 kernel crossing per operation"]
        A1["program"] --> K1["kernel: file system and driver"]
    end
    subgraph U["Microkernel: 4 crossings"]
        A2["program"] --> K2["kernel"] --> S["server process"] --> K3["kernel"] --> A3["program"]
    end
```

For 1000 operations that is 1000 crossings against 4000.

## Best practices

- Batch small I/O operations.
- Run programs with minimal privileges.
- Inspect system calls when debugging (`strace`, Process Monitor).

## Common mistakes

- ❌ Taking every library call for a system call → ✅ many stay entirely in user mode.
- ❌ Running as root "to get it out of the way" → ✅ grant what is needed.

## Comparison with other tracks

Windows and Linux expose different call sets; Python and .NET hide the differences.

## Related materials

- Next: [expert theory](expert.en.md)
- [Processor modes](../../../computer-architecture/modules/03-cpu-and-instructions/overview.en.md)

## Sources

- [Python: io](https://docs.python.org/3/library/io.html)
- [OSTEP: Limited Direct Execution](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-mechanisms.pdf)
- [Linux man-pages: syscalls(2)](https://man7.org/linux/man-pages/man2/syscalls.2.html)
