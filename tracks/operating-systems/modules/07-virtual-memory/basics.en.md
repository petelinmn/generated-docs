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
updated: 2026-12-08
---

# Virtual memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [memory management](../06-memory-management/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [LRU with a list and a dict](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md)

## Sources

- [OSTEP: Beyond Physical Memory — Mechanisms](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys.pdf)
- [OSTEP: Beyond Physical Memory — Policies](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-beyondphys-policy.pdf)
