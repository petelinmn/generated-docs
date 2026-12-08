---
title: "Memory hierarchy and caches"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 05-memory-hierarchy
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Memory hierarchy and caches

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Memory forms a ladder: registers, L1–L3 caches, main memory, storage. The lower, the larger and slower. Caching works because programs tend to touch recently used and neighbouring data. So traversal order can change speed several times over with the same number of operations.

## Key ideas

- Temporal and spatial locality.
- Memory moves in whole cache lines, usually 64 bytes.
- Associativity limits where a line may live.
- Misses are compulsory, capacity or conflict.
- Average latency depends on the miss rate.
- False sharing slows multithreaded code.

## Minimal example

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

## When to use and when not

- ✅ Hot loops over large data: matrices, analytics, games.
- ✅ Explaining why equal O(n) code performs differently.
- ❌ Do not tune data layout without a profile.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the hierarchy, locality, a cache model |
| [2. Advanced](advanced.en.md) | associativity, misses, blocking |
| [3. Expert](expert.en.md) | false sharing, data layout, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 05-memory-hierarchy level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 05-memory-hierarchy level 6` |

## Related materials

- Prerequisites: [03 · CPU](../03-cpu-and-instructions/overview.en.md)
- Next: [06 · Pipelining and branch prediction](../06-pipelining/overview.en.md)
- Data structures: [arrays and lists](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)
