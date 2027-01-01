---
title: "Virtual memory"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 07-virtual-memory
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtual memory

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Hardware translates addresses, while the OS decides which pages stay in memory. Pages are loaded on demand and rarely needed ones are evicted. If processes' working sets do not fit, the system spends its time paging instead of working.

## Key ideas

- Demand paging: a page appears on first access.
- The replacement policy determines the fault count.
- LRU is approximated by the clock algorithm.
- The working set is what a process needs right now.
- Thrashing: memory shortage becomes an avalanche of faults.
- `mmap` and copy-on-write share pages.

## Minimal example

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

## When to use and when not

- ✅ Investigating slowdowns under memory pressure.
- ✅ Choosing between reading a file and mapping it.
- ❌ Tuning swap without metrics is pointless.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | demand paging and replacement |
| [2. Advanced](advanced.en.md) | clock, working set, thrashing |
| [3. Expert](expert.en.md) | mmap, Linux, OOM, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 07-virtual-memory level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 07-virtual-memory level 6` |

## Related materials

- Prerequisites: [06 · Memory management](../06-memory-management/overview.en.md)
- Next: [08 · File systems](../08-file-systems/overview.en.md)
- Hardware part: [virtual memory and TLB](../../../computer-architecture/modules/07-virtual-memory/overview.en.md)
- [07 · Allocators (Rust systems)](../../../rust-systems/modules/07-allocators/overview.en.md)
