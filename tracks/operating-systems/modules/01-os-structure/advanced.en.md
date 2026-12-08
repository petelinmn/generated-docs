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
updated: 2026-12-08
---

# What an operating system does: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Two modes

Privileged operations in user mode raise a fault. A system call switches mode and transfers control to an address chosen by the kernel.

```python
class CPU:
    mode = "user"

    def privileged(self, what):
        if self.mode != "kernel":
            return f"fault: {what} is not allowed in user mode"
        return f"{what} done"

    def trap(self, what):                   # the only way into the kernel
        self.mode = "kernel"
        try:
            return self.privileged(what)
        finally:
            self.mode = "user"

cpu = CPU()
print(cpu.privileged("disable interrupts"))
print(cpu.trap("disable interrupts"), "/", cpu.mode)
```

```text
fault: disable interrupts is not allowed in user mode
disable interrupts done / user
```

## Checks in the kernel

A model: the kernel does not trust the caller and checks permissions itself.

```python
class Kernel:
    def __init__(self):
        self.files = {"/etc/motd": ("root", b"welcome"), "/etc/shadow": ("root", b"secret")}
        self.public = {"/etc/motd"}

    def syscall(self, user, name, path):
        if name != "read":
            return "ENOSYS"
        if path not in self.files:
            return "ENOENT"
        owner, data = self.files[path]
        if user != owner and path not in self.public:      # the kernel checks, not the caller
            return "EACCES"
        return data

k = Kernel()
print(k.syscall("ann", "read", "/etc/motd"), k.syscall("ann", "read", "/etc/shadow"))
print(k.syscall("root", "read", "/etc/shadow"), k.syscall("ann", "reboot", ""))
```

```text
b'welcome' EACCES
b'secret' ENOSYS
```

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

```python
def boundary_crossings(design, operations):
    per_operation = {"monolithic": 1, "microkernel": 4}      # app->kernel vs app->kernel->server->kernel->app
    return per_operation[design] * operations

print(boundary_crossings("monolithic", 1000), boundary_crossings("microkernel", 1000))
```

```text
1000 4000
```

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
