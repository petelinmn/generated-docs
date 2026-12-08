---
title: "Virtual memory: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 07-virtual-memory
part: 2
tags: [computer-science, operating-systems, virtual-memory, page-replacement, thrashing, copy-on-write, mmap]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtual memory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Clock

True LRU is too expensive. Hardware just sets an accessed bit; a hand sweeps pages giving used ones a second chance.

```python
def clock(refs, frames):
    pages, used, hand, faults = [None] * frames, [0] * frames, 0, 0
    for p in refs:
        if p in pages:
            used[pages.index(p)] = 1                 # hardware sets the accessed bit
            continue
        faults += 1
        while used[hand]:                            # second chance
            used[hand] = 0
            hand = (hand + 1) % frames
        pages[hand], used[hand] = p, 1
        hand = (hand + 1) % frames
    return faults

refs = [7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1]
print(clock(refs, 3))
```

```text
14
```

## Working set

```python
def working_set_sizes(refs, window):
    return [len(set(refs[max(0, i - window + 1):i + 1])) for i in range(len(refs))]

print(working_set_sizes([1, 2, 1, 2, 1, 3, 4, 5, 3, 4], window=4))
```

```text
[1, 2, 2, 2, 2, 3, 4, 4, 3, 3]
```

## Thrashing

One page too many in a loop and every access faults.

```python
def fault_rate(working_set, frames, rounds=100):
    memory, faults, total = [], 0, 0
    for _ in range(rounds):
        for page in range(working_set):
            total += 1
            if page in memory:
                memory.remove(page)
            else:
                faults += 1
                if len(memory) == frames:
                    memory.pop(0)
            memory.append(page)
    return round(faults / total, 2)

print(fault_rate(10, 10), fault_rate(11, 10))
```

```text
0.01 1.0
```

## Dirty pages

```python
frames, dirty, writes = [1, 2, 3], {2}, 0

for page in frames:
    if page in dirty:            # only modified pages must be written out before reuse
        writes += 1
print(writes, "of", len(frames))
```

```text
1 of 3
```

## Best practices

- Measure major page faults and memory pressure (PSI).
- Limit the number of processes rather than allow thrashing.
- Set memory limits for services.

## Common mistakes

- ❌ Adding workers under memory shortage → ✅ the working set only grows.
- ❌ Reading a huge file whole → ✅ stream it or use `mmap`.

## Comparison with other tracks

Databases often manage their own buffer pool and choose what to evict themselves.

## Related materials

- Next: [expert theory](expert.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [Linux kernel: PSI — Pressure Stall Information](https://docs.kernel.org/accounting/psi.html)
- [Linux kernel: Multi-Gen LRU](https://docs.kernel.org/admin-guide/mm/multigen_lru.html)
