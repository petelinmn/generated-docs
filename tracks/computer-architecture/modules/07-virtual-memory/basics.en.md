---
title: "Virtual memory and I/O: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Virtual memory and I/O: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [memory hierarchy](../05-memory-hierarchy/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 05](../05-memory-hierarchy/basics.en.md) memory was a set of levels with addresses. This module shows that the addresses a program sees do not match physical ones: a translation works between them. By the end of the module the reader can:

- explain what a virtual address, a page and a page table are;
- trace an address translation and a page fault;
- understand why two processes use one address for different data and why a pointer is not physical.

## The model: an address book with forwarding

**Virtual memory** is a layer where each process sees its own contiguous address space and the physical main memory is shared between processes. The analogy: in an office each employee has their own list “room 1, room 2…”, and a secretary maps them to real offices by a table; two employees say “room 1” and end up in different places. Memory is divided into **pages** of 4 KiB; physical blocks of the same size are **frames**. A **page table** is a structure that maps a virtual page number to a frame number; an address consists of a page number and an **offset** inside it. Translation is done by the processor's memory management unit (**MMU**), and recent translations are cached by the **TLB**. If the page is absent, the processor calls the OS — this is a **page fault**.

```mermaid
flowchart LR
  V["virtual address<br/>page + offset"] --> T["MMU + page table"]
  T -->|present| P["physical address<br/>frame + offset"]
  T -->|absent| F["page fault → OS"]
```

## Preparation

Linux with Python 3.12 or newer is needed (the `python:3.13-slim` container will do); the example runs with `python app.py`. The scenario uses `fork` and `mmap`, so it does not work on Windows.

## Why it matters

Without virtual memory programs would interfere and have to know where they are loaded. Virtual addresses give isolation, protection and flexible placement.

## Address translation

The page number is replaced with a physical frame number, the offset stays.

```python
PAGE = 4096
page_table = {0: 7, 1: 3, 5: 9}                     # virtual page -> physical frame

def translate(address):
    page, offset = divmod(address, PAGE)
    if page not in page_table:
        raise LookupError(f"page fault on page {page}")
    return page_table[page] * PAGE + offset

print(hex(translate(0x1234)))
try:
    translate(0x2000)
except LookupError as e:
    print(e)
```

```text
0x3234
page fault on page 2
```

## Page fault

If a page is not present, the processor transfers control to the OS, which loads the page and retries the instruction — or kills the process if the access is invalid.

## A file as memory

```python
import mmap, os, tempfile

fd, path = tempfile.mkstemp()
os.write(fd, b"hello virtual memory")
with mmap.mmap(fd, 0) as view:               # the file appears as memory
    print(view[:5])
    view[0:5] = b"HELLO"
os.close(fd)
print(open(path, "rb").read())
os.remove(path)
print(mmap.PAGESIZE in (4096, 16384, 65536))
```

```text
b'hello'
b'HELLO virtual memory'
True
```

## Beginner mistakes

- ❌ Taking a pointer value for a physical address → ✅ it is virtual.
- ❌ Confusing reserved with resident memory → ✅ pages are provided on first touch.
- ❌ Treating every page fault as an error → ✅ it is a normal mechanism.

## A scenario: virtual addresses in a live process

The script runs on Linux (a Python 3.13 container). It splits an address by x86-64 page table levels, shows that a parent and a child after `fork` use the same virtual address for different data, counts page faults on the first touch of pages and provokes a crash by accessing an unmapped address.

`app.py`:

```python
import ctypes, mmap, os, resource, sys

PAGE = mmap.PAGESIZE

def split(vaddr):
    """x86-64 4-level split: four 9-bit indexes and a 12-bit offset."""
    offset = vaddr & 0xFFF
    idx = [(vaddr >> shift) & 0x1FF for shift in (39, 30, 21, 12)]
    return idx, offset

print("page size:", PAGE)
print("split(0x7f1234567abc):", split(0x7F1234567ABC))

# 1. Same virtual address, different data after fork (copy-on-write)
buf = mmap.mmap(-1, PAGE, flags=mmap.MAP_PRIVATE | mmap.MAP_ANONYMOUS)
buf[0:5] = b"AAAAA"
addr = ctypes.addressof(ctypes.c_char.from_buffer(buf))
r, w = os.pipe()
sys.stdout.flush()
pid = os.fork()
if pid == 0:
    buf[0:5] = b"BBBBB"
    os.write(w, f"{addr:x} {bytes(buf[0:5]).decode()}".encode())
    os._exit(0)
os.waitpid(pid, 0)
child_addr, child_data = os.read(r, 100).decode().split()
print("same virtual address in both:", int(child_addr, 16) == addr)
print("child sees:", child_data, "| parent sees:", bytes(buf[0:5]).decode())

# 2. Pages are mapped on first touch: count minor page faults
def faults():
    return resource.getrusage(resource.RUSAGE_SELF).ru_minflt

region = mmap.mmap(-1, 1000 * PAGE)
before = faults()
for i in range(0, 1000 * PAGE, PAGE):
    region[i] = 1
touched = faults() - before
print("pages touched: 1000, minor faults >= 1000:", touched >= 1000)
before = faults()
for i in range(0, 1000 * PAGE, PAGE):
    region[i] = 2
print("second pass adds few faults:", faults() - before < 10)

# 3. Access outside any mapping is a segmentation fault
pid = os.fork()
if pid == 0:
    ctypes.string_at(8)           # address 8 is not mapped
    os._exit(0)
_, status = os.waitpid(pid, 0)
print("child killed by signal:", os.WTERMSIG(status))
```

```text
page size: 4096
split(0x7f1234567abc): ([254, 72, 418, 359], 2748)
same virtual address in both: True
child sees: BBBBB | parent sees: AAAAA
pages touched: 1000, minor faults >= 1000: True
second pass adds few faults: True
child killed by signal: 11
```

### Walkthrough

- The address `0x7f1234567abc` splits into four 9-bit indexes (254, 72, 418, 359) and a 12-bit offset 2748 (`0xabc`). Each index selects an entry in the table of its level; the offset inside a 4096-byte page does not change during translation. Four levels instead of one huge table exist to store only the used parts of the address space.
- After `fork` the address is the same and the data differ: the child wrote `BBBBB` and the parent still sees `AAAAA`. The address is virtual: each process has its own page table, and one address points to different physical frames. On a write the kernel copies the page (copy-on-write): before the write both tables point to one frame.
- 1000 pages on first touch gave at least 1000 minor page faults: a page is mapped into physical memory on first access, not on allocation. This is an ordinary mechanism, not a crash. The second pass added fewer than 10 faults: the pages are already mapped.
- Access to address 8 ended the child with signal 11 (SIGSEGV): the address has no entry and the kernel found no mapping for it. Unlike an ordinary page fault, this cannot be fixed.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| process isolation | each has its own page table | shared memory without protection |
| a big file | `mmap`: the file as memory, pages on demand | reading the whole file into a buffer |
| starting similar processes | `fork` with copy-on-write, shared frames until a write | copying all memory in advance |
| memory for a working set | pages in RAM as they are touched | assuming allocated memory is already physically used |
| ultra-low latency | pinning pages in RAM, huge pages | relying on swapping to disk |

Comparison with analogues: The same ideas are in [operating systems](../../../operating-systems/modules/07-virtual-memory/basics.en.md): there the page replacement algorithm and swapping are shown, here the hardware side of translation. The page cache and `mmap` are used by [databases](../../../databases-internals/overview.en.md), and container isolation relies on every process having its own address space ([Docker](../../../docker/overview.en.md)). The alternative to pages is segments used by old processors: a segment has a variable size and produces fragmentation, so modern systems moved to pages. Attacks of the Meltdown class use caches and speculation around the border between address spaces: the [performance and security module](../10-performance-and-security/basics.en.md).

## Try it yourself

1. Change the address in `split` to `0x1000`. What indexes and offset result?
2. Replace `MAP_PRIVATE` in `mmap` with `MAP_SHARED`. What will the parent see after the child's write?
3. Raise the number of pages in `region` to 2000. How does the number of page faults on the first pass change?

<details>
<summary>Answers</summary>

1. Address 0x1000 is page 1 with offset 0: the indexes are `[0, 0, 0, 1]` and the offset is `0`. The three upper levels point to the first entries, the last selects the second page.
2. With `MAP_SHARED` both processes map the same frame: the child's write is visible to the parent, and the parent sees `BBBBB`. Copy-on-write works only for private mappings.
3. There will be at least 2000 faults: each page causes one minor fault on first touch. The number of faults grows linearly with the number of touched new pages, not with the size of the allocation.

</details>

## Summary

- An address in a program is virtual: a translation by the MMU using a page table works between it and physical memory.
- A virtual address is a page number plus an offset; a multi-level table stores only the used parts.
- Each process has its own table: one address in two processes points to different data, which gives isolation.
- Pages are mapped into physical memory on first touch; a page fault is an ordinary mechanism and access to an unmapped address ends with SIGSEGV.
- `fork` and `mmap` use shared frames and copy-on-write to avoid copying memory needlessly.

**Next:** what happens when several cores use the same data and how their caches stay consistent is in [module 08](../08-multicore-and-memory-models/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [CPU and modes](../03-cpu-and-instructions/overview.en.md)

## Sources

- [Linux kernel: Memory management concepts](https://docs.kernel.org/admin-guide/mm/concepts.html)
- [Python: mmap](https://docs.python.org/3/library/mmap.html)
