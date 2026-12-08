---
title: "Memory hierarchy and caches: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Memory hierarchy and caches: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## Why it matters

A processor can execute hundreds of instructions in the time of one main memory access.

| Level | Latency order |
|---|---|
| register | fraction of a ns |
| L1 | ~1 ns |
| L2 | a few ns |
| L3 | tens of ns |
| main memory | ~100 ns |
| SSD | tens to hundreds of µs |

These are rough guides, not figures for a specific machine.

## A cache model

Reading 4 bytes at a time sequentially, a miss happens once per line: the other 15 reads hit.

```python
from collections import OrderedDict

class Cache:
    def __init__(self, size=1024, line=64, ways=2):
        self.line, self.ways = line, ways
        self.sets = [OrderedDict() for _ in range(size // line // ways)]
        self.hits = self.misses = 0

    def access(self, address):
        tag = address // self.line                    # which memory line
        s = self.sets[tag % len(self.sets)]           # which set it may live in
        if tag in s:
            self.hits += 1
            s.move_to_end(tag)
        else:
            self.misses += 1
            if len(s) == self.ways:
                s.popitem(last=False)                  # evict least recently used
            s[tag] = True

    def hit_rate(self):
        return round(self.hits / (self.hits + self.misses), 3)

c = Cache()
for i in range(1024):
    c.access(i * 4)             # sequential 4-byte reads
print(c.hit_rate(), c.misses)
```

```text
0.938 64
```

## Traversal order

The matrix is stored row by row. Column traversal jumps a whole row each time and wastes the neighbours.

```python
from collections import OrderedDict

def misses(addresses, size=4096, line=64):
    cache, count = OrderedDict(), 0                 # fully associative LRU
    for a in addresses:
        tag = a // line
        if tag in cache:
            cache.move_to_end(tag)
        else:
            count += 1
            cache[tag] = True
            if len(cache) > size // line:
                cache.popitem(last=False)
    return count

N = 128                                              # N x N matrix of 4-byte ints, stored row by row
rows = [(r * N + c) * 4 for r in range(N) for c in range(N)]
cols = [(r * N + c) * 4 for c in range(N) for r in range(N)]
print(misses(rows), misses(cols))
```

```text
1024 16384
```

## Average access time

```python
def amat(hit_ns, miss_rate, miss_penalty_ns):
    return hit_ns + miss_rate * miss_penalty_ns

for rate in (0.01, 0.05, 0.20):
    print(rate, round(amat(1, rate, 100), 1))
```

```text
0.01 2.0
0.05 6.0
0.2 21.0
```

## Beginner mistakes

- ❌ Treating all memory accesses as equal → ✅ they differ by two orders of magnitude.
- ❌ Traversing a row-major matrix by columns → ✅ by rows.
- ❌ Benchmarking on tiny data → ✅ it fits entirely in cache.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)

## Sources

- [Python: collections.OrderedDict](https://docs.python.org/3/library/collections.html#collections.OrderedDict)
- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
