---
title: "Virtual memory: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Virtual memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [memory management](../06-memory-management/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 06](../06-memory-management/basics.en.md) memory was allocated in contiguous blocks and resident memory lagged behind the allocated. The module explains the mechanism behind it: virtual memory. By the end of the module the reader can:

- explain a page, a frame, a page table and a page fault;
- compare the replacement policies FIFO, LRU and optimal;
- estimate the cost of a page fault that reads the disk.

## The model: an address in a book instead of an address on a shelf

**Virtual memory** gives every process its own address space: the addresses a program sees do not match addresses in RAM. Memory is split into **pages** (usually 4096 bytes); RAM pages correspond to **frames**. The analogy is a book's subject index: “page 12” in the contents does not tell which shelf the volume lies on; the translation is made by the **page table**. The processor speeds translation up with the **TLB** cache. If a page is not in memory a **page fault** occurs: the kernel finds a free frame, loads the data (from disk or zero-filled) and repeats the instruction. When frames run out a **replacement policy** chooses which page to evict.

```mermaid
flowchart LR
  V["virtual address = page + offset"] --> T["TLB / page table"]
  T -->|"present"| P["physical frame + offset"]
  T -->|"absent: page fault"| K["kernel loads the page, may evict another"]
  K --> P
```

## Preparation

The scenario reads kernel counters and runs in a Linux container: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. The other examples run with ordinary Python.

## Why it matters

Programs reserve more virtual memory than they use, and in total often more than there is RAM.

## On demand

```python
class Space:
    def __init__(self, size):
        self.size, self.resident, self.faults = size, {}, 0

    def read(self, page):
        if page >= self.size:
            raise MemoryError("segfault")
        if page not in self.resident:
            self.faults += 1
            self.resident[page] = 0           # zero-filled on first touch
        return self.resident[page]

s = Space(1_000_000)
for p in (0, 1, 1, 500):
    s.read(p)
print(s.size, len(s.resident), s.faults)
```

```text
1000000 3 3
```

## Replacement policies

FIFO evicts the oldest, LRU the least recently used, optimal the one needed furthest ahead (it requires knowing the future and serves as a yardstick).

```python
def faults(refs, frames, policy):
    memory, count = [], 0
    for i, page in enumerate(refs):
        if page in memory:
            if policy == "lru":
                memory.remove(page)
                memory.append(page)
            continue
        count += 1
        if len(memory) == frames:
            if policy == "optimal":          # evict the page needed furthest in the future
                future = refs[i + 1:]
                victim = max(memory, key=lambda p: future.index(p) if p in future else len(future))
                memory.remove(victim)
            else:
                memory.pop(0)
        memory.append(page)
    return count

refs = [7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1]
for policy in ("fifo", "lru", "optimal"):
    print(policy, faults(refs, 3, policy))
```

```text
fifo 15
lru 12
optimal 9
```

## The cost of a fault

Even rare faults that read the disk dominate the average (numbers are illustrative).

```python
def effective_ns(fault_rate, memory_ns=100, fault_ns=8_000_000):
    return (1 - fault_rate) * memory_ns + fault_rate * fault_ns

for p in (0, 0.000001, 0.001):
    print(p, round(effective_ns(p)))
```

```text
0 100
1e-06 108
0.001 8100
```

## Beginner mistakes

- ❌ Treating swap as free extra memory → ✅ it is orders of magnitude slower.
- ❌ Confusing virtual size with memory used → ✅ look at resident size.
- ❌ Thinking LRU is optimal → ✅ it is just a good approximation.

## A scenario: address translation, the FIFO anomaly and real page faults

Three experiments: a model of translating a virtual address through a page table with a TLB cache; a sequence of accesses on which FIFO makes more faults with more memory; counting the process's page faults by the kernel itself (`ru_minflt`).

`app.py`:

```python
import mmap
import resource

PAGE = 4096

# 1. translating a virtual address: page number + offset, a page table and a small TLB cache
page_table = {0: 7, 1: 3, 2: 9}                  # virtual page -> physical frame
tlb, hits, misses = {}, 0, 0

def translate(address):
    global hits, misses
    page, offset = divmod(address, PAGE)
    if page in tlb:
        hits += 1
    else:
        misses += 1
        if page not in page_table:
            raise MemoryError(f"page fault on page {page}")
        tlb[page] = page_table[page]             # fill the cache after walking the table
    return tlb[page] * PAGE + offset

for address in (5000, 5100, 100, 8200, 5004):
    print(address, "->", translate(address))
print("TLB hits:", hits, "misses:", misses)

# 2. FIFO can get worse with more memory (Belady's anomaly)
def fifo_faults(refs, frames):
    memory, faults = [], 0
    for page in refs:
        if page not in memory:
            faults += 1
            if len(memory) == frames:
                memory.pop(0)
            memory.append(page)
    return faults

refs = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5]
print("FIFO faults with 3 frames:", fifo_faults(refs, 3), "| with 4 frames:", fifo_faults(refs, 4))

# 3. real page faults counted by the kernel
region = mmap.mmap(-1, 4096 * 1000)
before = resource.getrusage(resource.RUSAGE_SELF).ru_minflt
for i in range(1000):
    region[i * PAGE] = 1
after = resource.getrusage(resource.RUSAGE_SELF).ru_minflt
print("page faults for 1000 touched pages:", after - before)
```

```text
5000 -> 13192
5100 -> 13292
100 -> 28772
8200 -> 36872
5004 -> 13196
TLB hits: 2 misses: 3
FIFO faults with 3 frames: 9 | with 4 frames: 10
page faults for 1000 touched pages: 1000
```

### Walkthrough

- An address splits into the page number and the offset in it: `5000 = 1 × 4096 + 904`, page 1 lies in frame 3 so the physical address is `3 × 4096 + 904 = 13192`. The offset is carried over unchanged.
- Of five accesses two (`5100` and `5004`) hit page 1 that was already in the **TLB**, a small cache of translations in the processor: the page table did not have to be walked. The other three accesses missed and filled the cache.
- On the classic sequence of 12 accesses FIFO with 3 frames makes 9 faults and with 4 frames 10: more memory made the result worse (Belady's anomaly). LRU has no such effect because it does not depend on the load order.
- The kernel counted 1000 minor page faults for 1000 touched pages: one per page as in the `Space` model above.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| processes need isolation | their own address space | shared physical addressing |
| reserve a lot, touch little | lazy allocation of pages | filling with zeros at once |
| reading a big file without copying | `mmap` | a `read` loop into a buffer |
| RAM is short | add memory or shrink the working set | relying on swap |
| choosing a page to evict | LRU or its approximations (clock) | FIFO: Belady's anomaly is possible |

Comparison with analogues: Virtual memory displaced segmentation and contiguous blocks of [module 06](../06-memory-management/basics.en.md): external fragmentation almost disappeared at the cost of page tables and TLB misses. The same lazy allocation trick is used by containers ([Docker](../../../docker/overview.en.md)) with memory limits (cgroups): a process gets an error not at reservation but when resident memory exceeds the limit. The LRU cache from [data structures](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) repeats the same idea of evicting what was used long ago.

## Try it yourself

1. What physical address will the virtual address 8200 have in the scenario model if page 2 lies in frame 9?
2. Why does FIFO sometimes make more faults when the number of frames increases?
3. Why do rare page faults that read the disk still slow a program a lot?

<details>
<summary>Answers</summary>

1. `9 × 4096 + 8 = 36872`: page 2, offset 8 (scenario).
2. FIFO evicts the oldest page regardless of how often it is used: this is Belady's anomaly (scenario).
3. A disk read is tens of thousands of times slower than a memory access and even a fault rate of 0.001 gives an average time of 8100 ns against 100 ns (section “The cost of a fault”).

</details>

## Summary

- Virtual memory gives a process its own address space made of pages.
- The page table translates a page into a frame; the TLB caches the translation.
- A page fault loads a page on first access; allocation is lazy.
- FIFO, LRU and optimal policies evict differently; FIFO may show Belady's anomaly.
- Swapping to disk is orders of magnitude slower than memory: look at the resident size.

**Next:** how the OS stores data on disk, file systems, is in [module 08](../08-file-systems/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [LRU with a list and a dict](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md)

## Sources

- [OSTEP: Beyond Physical Memory — Mechanisms](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys.pdf)
- [OSTEP: Beyond Physical Memory — Policies](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys-policy.pdf)
