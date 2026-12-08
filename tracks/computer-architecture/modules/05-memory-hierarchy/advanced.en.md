---
title: "Memory hierarchy and caches: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Memory hierarchy and caches: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Splitting an address

The low bits are the offset within a line, the next ones the set index, the rest the tag.

```python
def split(address, line=64, sets=64):
    offset = address % line
    index = address // line % sets
    tag = address // line // sets
    return tag, index, offset

print(split(0x12345))
print(split(0x12345 + 64 * 64))      # same set, different tag
```

```text
(18, 13, 5)
(19, 13, 5)
```

## Conflict misses

Two addresses in one set evict each other in a direct-mapped cache although it is nearly empty.

```python
from collections import OrderedDict

def hit_rate(addresses, ways, size=4096, line=64):
    sets = [OrderedDict() for _ in range(size // line // ways)]
    hits = 0
    for a in addresses:
        tag = a // line
        s = sets[tag % len(sets)]
        if tag in s:
            hits += 1
            s.move_to_end(tag)
        else:
            if len(s) == ways:
                s.popitem(last=False)
            s[tag] = True
    return round(hits / len(addresses), 2)

alternating = [0, 4096] * 100                 # two addresses that map to the same set
print(hit_rate(alternating, ways=1), hit_rate(alternating, ways=2))
```

```text
0.0 0.99
```

## Blocking

Processing a matrix in squares that fit in cache cuts misses sharply.

```python
from collections import OrderedDict

def misses(addresses, lines=64, line=64):
    cache, count = OrderedDict(), 0
    for a in addresses:
        tag = a // line
        if tag in cache:
            cache.move_to_end(tag)
        else:
            count += 1
            cache[tag] = True
            if len(cache) > lines:
                cache.popitem(last=False)
    return count

N, B = 128, 16
def transpose(order):
    out = []
    for r, c in order:
        out += [(r * N + c) * 4, 100_000 + (c * N + r) * 4]      # read src[r][c], write dst[c][r]
    return out

plain = ((r, c) for r in range(N) for c in range(N))
blocked = ((r, c) for br in range(0, N, B) for bc in range(0, N, B)
           for r in range(br, br + B) for c in range(bc, bc + B))
print(misses(transpose(plain)) > 4 * misses(transpose(blocked)))
```

```text
True
```

## Writes

With write-back a modified line goes to memory on eviction, with write-through immediately. Modern data caches are usually write-back.

## Best practices

- Keep together data that is read together.
- Prefer contiguous arrays to pointer chains.
- Shrink hot structures: more elements per line.

## Common mistakes

- ❌ A stride that is a large power of two → ✅ lines map to the same sets.
- ❌ An object per element in a hot loop → ✅ an array of values.

## Comparison with other tracks

In C# an array of structs is contiguous, while an array of objects is an array of references.

## Related materials

- Next: [expert theory](expert.en.md)
- [C#: value and reference types](../../../csharp/modules/02-types-and-variables/overview.en.md)

## Sources

- [Python: array](https://docs.python.org/3/library/array.html)
- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
