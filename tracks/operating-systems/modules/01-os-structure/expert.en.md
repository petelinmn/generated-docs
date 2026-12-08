---
title: "What an operating system does: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# What an operating system does: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The path of a call.** A library wrapper puts the call number and arguments in registers and executes `syscall` (x86-64) or `svc` (ARM64); the kernel saves state, picks a handler by number, validates arguments and returns the result.

**Three ways into the kernel:** a system call, an exception (divide by zero, page fault) and a device interrupt.

**vDSO:** some Linux calls, such as reading the time, run without entering the kernel via code mapped into the process.

## Reference

| Area | POSIX | Windows API |
|---|---|---|
| processes | `fork`, `execve`, `waitpid` | `CreateProcess`, `WaitForSingleObject` |
| files | `open`, `read`, `write`, `close` | `CreateFile`, `ReadFile`, `WriteFile`, `CloseHandle` |
| memory | `mmap`, `munmap` | `VirtualAlloc`, `MapViewOfFile` |
| network | `socket`, `connect`, `send` | Winsock |

| Kernel type | Inside | Examples |
|---|---|---|
| monolithic (with modules) | almost everything | Linux |
| microkernel | scheduling, IPC, memory | seL4, QNX |
| hybrid | a compromise | Windows NT, XNU |

## Gotchas

### Less was written than requested

```python
import io

class Slow(io.RawIOBase):
    def writable(self):
        return True
    def write(self, data):
        return min(len(data), 3)              # accepts only part of the data

def write_all(stream, data):
    view, calls = memoryview(data), 0
    while view:
        n = stream.write(view)
        view, calls = view[n:], calls + 1
    return calls

print(Slow().write(b"abcdefgh"), write_all(Slow(), b"abcdefgh"))
```

```text
3 3
```

### Written is not on disk

```python
import os, tempfile

fd, path = tempfile.mkstemp()
os.close(fd)
f = open(path, "w")
f.write("important")
print(os.path.getsize(path))          # still in the process buffer
f.flush()
print(os.path.getsize(path))          # now the kernel has it
f.close()
os.remove(path)
```

```text
0
9
```

`flush` hands data to the kernel, but only `os.fsync` guarantees it reaches storage.

### Check and use separately

Between `os.path.exists` and `open` the file may be removed or swapped (TOCTOU). Only act-and-handle is reliable.

### Interrupted calls

A signal may interrupt a blocking call with `EINTR`; Python retries most calls itself since 3.5 (PEP 475), while C code must do it explicitly.

## Trade-offs and alternatives

- **Safety or speed:** every boundary costs time.
- **Monolith or microkernel:** performance versus fault isolation.
- **Buffering or immediate writes:** speed versus risk of data loss.

## Interview questions

**1. Why kernel mode?**

<details><summary>Answer</summary>

So only trusted code controls hardware.

</details>

**2. What is a system call?**

<details><summary>Answer</summary>

A request to the kernel with a switch to privileged mode.

</details>

**3. How does it differ from a function call?**

<details><summary>Answer</summary>

Mode switch, checks and a fixed entry point — more expensive.

</details>

**4. What is a file descriptor?**

<details><summary>Answer</summary>

An index into the process's table of open objects.

</details>

**5. What is `strace`?**

<details><summary>Answer</summary>

A tool showing a process's system calls.

</details>

**6. Why might output be lost on a crash?**

<details><summary>Answer</summary>

It stayed in the process buffer.

</details>

**7. What does `fsync` do?**

<details><summary>Answer</summary>

Asks to commit file data to storage.

</details>

**8. What is a microkernel?**

<details><summary>Answer</summary>

A kernel with minimal functions, the rest being user-space servers.

</details>

**9. How does a container use the kernel?**

<details><summary>Answer</summary>

It shares the host kernel and is isolated by its mechanisms.

</details>

**10. What is TOCTOU?**

<details><summary>Answer</summary>

A race between checking and using a resource.

</details>

## Cheat sheet

| Action | Python |
|---|---|
| descriptor | `os.open`, `os.read` |
| buffered file | `open` |
| to disk | `flush` + `os.fsync` |
| new process | `subprocess.run` |

## Related materials

- [Interrupts](../../../computer-architecture/modules/07-virtual-memory/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux man-pages: intro to system calls](https://man7.org/linux/man-pages/man2/intro.2.html)
- [Linux man-pages: vdso(7)](https://man7.org/linux/man-pages/man7/vdso.7.html)
- [PEP 475: Retry system calls failing with EINTR](https://peps.python.org/pep-0475/)
