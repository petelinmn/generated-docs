---
title: "Memory management: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Memory management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [processes and threads](../02-processes-and-threads/basics.en.md) · **Time:** ~1 h

## What this module is about

The processes from [module 02](../02-processes-and-threads/basics.en.md) constantly create and release objects. The module explains how the OS and allocators manage memory. By the end of the module the reader can:

- compare placement strategies (first fit, best fit, worst fit);
- explain external fragmentation and coalescing of adjacent free blocks;
- tell memory reserved by a process from memory occupied in RAM.

## The model: a street with parking spaces of different length

Memory is a set of bytes; programs ask for blocks of different sizes and return them in arbitrary order. The analogy is parking along a street: cars come and go and free gaps remain. The **holes** are kept in a list; a **placement strategy** decides which of them takes a new block: *first fit* the first suitable, *best fit* the tightest, *worst fit* the largest. **External fragmentation** is a state where free memory is enough in total but is split into pieces smaller than needed; **coalescing** glues adjacent free holes together. Besides block accounting the OS tells the **address space** (what is promised to the process) from **resident memory** (what really lies in RAM).

```mermaid
flowchart LR
  R["request: 20 bytes"] --> S["strategy"]
  S -->|"first fit"| H1["hole at 0 (100)"]
  S -->|"best fit"| H2["hole at 200 (30)"]
  S -->|"worst fit"| H3["hole at 300 (500)"]
```

## Preparation

The scenario reads `/proc` so it runs in a Linux container: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. The examples with `holes` run with ordinary Python.

## Why it matters

Objects are created and destroyed millions of times. Poor allocation makes memory grow even without leaks.

## Placement strategies

The first that fits, the tightest, or the largest free region.

```python
def allocate(holes, size, strategy):
    fits = [(length, start) for start, length in holes.items() if length >= size]
    if not fits:
        return None
    if strategy == "first":
        start = min(s for _, s in fits)
    elif strategy == "best":
        start = min(fits)[1]
    else:                                    # worst
        start = max(fits)[1]
    length = holes.pop(start)
    if length > size:
        holes[start + size] = length - size
    return start

for strategy in ("first", "best", "worst"):
    print(strategy, allocate({0: 100, 200: 30, 300: 500}, 20, strategy))
```

```text
first 0
best 200
worst 300
```

## Fragmentation

Three free regions of 30 units each:

```text
[ 30 free ][ used ][ 30 free ][ used ][ 30 free ]
```

90 units are free in total, but the largest contiguous block is 30: a request for 40 fails.

## Coalescing

```python
def free(holes, start, size):
    holes[start] = size
    merged = {}
    for s in sorted(holes):
        last = max(merged, default=None)
        if last is not None and last + merged[last] == s:
            merged[last] += holes[s]            # glue adjacent free blocks
        else:
            merged[s] = holes[s]
    return merged

print(free({0: 10, 20: 10}, 10, 10))
```

```text
{0: 30}
```

## Beginner mistakes

- ❌ Treating total free memory as enough → ✅ a contiguous block is needed.
- ❌ Not coalescing neighbours → ✅ fragmentation grows.
- ❌ Expecting `free` to return memory to the OS at once → ✅ the allocator often keeps it.

## A scenario: memory is allocated but not occupied

The program asks the kernel for 256 MiB of anonymous memory with `mmap`, then writes one byte into each page of the first 64 MiB and releases the region. `/proc/self/status` gives the size of the address space (`VmSize`) and resident memory (`VmRSS`): pages that really lie in RAM.

`app.py`:

```python
import mmap
import os

PAGE = os.sysconf("SC_PAGE_SIZE")

def rss_mib():
    with open("/proc/self/status") as f:
        for line in f:
            if line.startswith("VmRSS"):
                return int(line.split()[1]) / 1024        # kB -> MiB

def vsz_mib():
    with open("/proc/self/status") as f:
        for line in f:
            if line.startswith("VmSize"):
                return int(line.split()[1]) / 1024

print("page size:", PAGE)
base_rss, base_vsz = rss_mib(), vsz_mib()

region = mmap.mmap(-1, 256 * 1024 * 1024)                 # ask for 256 MiB of anonymous memory
print("after mmap:   address space +%d MiB, resident +%d MiB" % (round(vsz_mib() - base_vsz), round(rss_mib() - base_rss)))

for offset in range(0, 64 * 1024 * 1024, PAGE):           # touch the first 64 MiB, one byte per page
    region[offset] = 1
print("after touch:  address space +%d MiB, resident +%d MiB" % (round(vsz_mib() - base_vsz), round(rss_mib() - base_rss)))

region.close()
print("after close:  address space +%d MiB, resident +%d MiB" % (round(vsz_mib() - base_vsz), round(rss_mib() - base_rss)))
```

```text
page size: 4096
after mmap:   address space +256 MiB, resident +0 MiB
after touch:  address space +256 MiB, resident +64 MiB
after close:  address space +0 MiB, resident +0 MiB
```

### Walkthrough

- After `mmap` the address space grew by 256 MiB but resident memory hardly did: the kernel only reserved a range of addresses and promised pages. Allocation is lazy (demand paging).
- Writing one byte into each page of the first 64 MiB caused 16,384 page faults (an access to a page that is not in memory yet; details in [module 07](../07-virtual-memory/basics.en.md)), one per 4096-byte page: every time the kernel gave a real page and resident memory grew by about 64 MiB while the address space did not change.
- After `close` both values returned to the original: the region went back to the kernel. Ordinary `malloc` and `free` often keep memory in the process for reuse so `free` does not always reduce `VmRSS`.
- Conclusion: “how much memory a process takes” is a question about two different numbers; running out of RAM is decided by the resident one and not the reserved one.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| fast allocation, losses are acceptable | first fit | best fit: scans the whole list |
| many small blocks of one size | a pool (slab) | a general allocator |
| avoiding fragmentation | fixed-size blocks, pages | contiguous blocks of arbitrary size |
| releasing memory | coalescing adjacent holes | leaving holes unmerged |
| estimating the load of a process | resident memory | the size of the address space |

Comparison with analogues: Textbooks compare placement strategies by fragmentation: none wins always. Modern OSes give up contiguous blocks: [virtual memory](../07-virtual-memory/basics.en.md) splits memory into pages of fixed size so external fragmentation almost disappears. Languages with automatic management ([C#](../../../csharp/overview.en.md), [Go](../../../golang/overview.en.md)) add a garbage collector on top of an allocator and in systems languages ([Rust](../../../rust/overview.en.md)) the choice of an allocator stays with the programmer.

## Try it yourself

1. Which hole would `first`, `best` and `worst` choose for a request of 20 bytes in the scenario with the list `{0: 100, 200: 30, 300: 500}`?
2. Why did resident memory hardly grow after an `mmap` of 256 MiB?
3. What does coalescing adjacent free holes give?

<details>
<summary>Answers</summary>

1. `first` the hole 0, `best` 200, `worst` 300 (section “Placement strategies”).
2. The kernel allocates pages lazily on first access (scenario).
3. Two small holes become one large one: external fragmentation decreases (section “Coalescing”).

</details>

## Summary

- The first, best and worst fit strategies differ in how a free hole is chosen; none wins always.
- External fragmentation: a lot is free but there is no large enough piece.
- Coalescing glues adjacent free holes.
- Allocated memory is not occupied memory: pages are handed out on first access.
- `free` need not return memory to the system at once.

**Next:** how the OS gives each program its own address space and what a page is is in [module 07](../07-virtual-memory/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data structures](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)

## Sources

- [OSTEP: Free-Space Management](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-freespace.pdf)
