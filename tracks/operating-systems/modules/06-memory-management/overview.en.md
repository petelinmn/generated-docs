---
title: "Memory management"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 06-memory-management
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Memory management

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Memory must be handed out and returned without being fragmented or lost. The OS distributes pages between processes, and an allocator inside a process cuts them into small blocks. Different strategies — free lists, arenas, slabs, the buddy system — pay differently for speed and fragmentation.

## Key ideas

- External fragmentation: much is free but in pieces.
- Internal: more is handed out than needed.
- Paging removes external fragmentation of physical memory.
- Adjacent free blocks are coalesced.
- Specialized allocators beat general ones.
- A garbage collector does not prevent logical leaks.

## Minimal example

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

## When to use and when not

- ✅ Analysing memory growth and leaks.
- ✅ Systems and high-performance programming.
- ❌ A custom allocator without measurements is almost never needed.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | allocation, strategies, fragmentation |
| [2. Advanced](advanced.en.md) | coalescing, arenas, slabs, buddy |
| [3. Expert](expert.en.md) | CPython and allocators, leaks, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 06-memory-management level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 06-memory-management level 6` |

## Related materials

- Prerequisites: [02 · Processes](../02-processes-and-threads/overview.en.md)
- Next: [07 · Virtual memory](../07-virtual-memory/overview.en.md)
- Hardware side: [virtual memory](../../../computer-architecture/modules/07-virtual-memory/overview.en.md)
- In other tracks: [runtime and garbage collection](../../../compilers/modules/09-runtime-and-gc/overview.en.md) — how languages manage the heap on top of the OS
