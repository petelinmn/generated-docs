---
title: "Exercises: virtual memory and I/O"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 07-virtual-memory
part: 2
tags: [computer-science, computer-architecture, virtual-memory, page-table, tlb, interrupts, dma]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: virtual memory and I/O

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Page size

**Task:** split an address into page number and offset for 4 and 16 KiB.

**Expected result:**

```text
(2, 1808) (0, 10000)
```

<details><summary>Hint</summary>

`divmod`, or `//` and `%`.

</details>

<details><summary>Solution</summary>

```python
def split(va, page):
    return va // page, va % page

print(split(10000, 4096), split(10000, 16384))
```

```text
(2, 1808) (0, 10000)
```

One address falls on different pages with different sizes.

</details>

## 2. 🟡 LRU replacement

**Task:** count LRU faults and compare with FIFO from level 2.

**Expected result:**

```text
10 8
```

<details><summary>Hint</summary>

Move a used page to the end.

</details>

<details><summary>Solution</summary>

```python
def lru_faults(references, frames):
    memory, faults = [], 0
    for page in references:
        if page in memory:
            memory.remove(page)
        else:
            faults += 1
            if len(memory) == frames:
                memory.pop(0)
        memory.append(page)
    return faults

refs = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5]
print(lru_faults(refs, 3), lru_faults(refs, 4))
```

```text
10 8
```

LRU has no Belady anomaly: more frames never give more faults.

</details>

## 3. 🔴 Effective access time

**Task:** account for the TLB hit probability and a 4-level walk.

**Expected result:**

```text
105.0 181.0
```

<details><summary>Hint</summary>

A miss adds table reads.

</details>

<details><summary>Solution</summary>

```python
def effective_access(tlb_hit, tlb_ns, memory_ns, levels=4):
    hit = tlb_ns + memory_ns
    miss = tlb_ns + levels * memory_ns + memory_ns
    return round(tlb_hit * hit + (1 - tlb_hit) * miss, 1)

print(effective_access(0.99, 1, 100), effective_access(0.80, 1, 100))
```

```text
105.0 181.0
```

Real processors cache table entries too, so walks are usually cheaper.

</details>
