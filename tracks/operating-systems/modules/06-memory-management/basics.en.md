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
updated: 2026-12-08
---

# Memory management: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [processes and threads](../02-processes-and-threads/basics.en.md) · **Time:** ~1 h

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

```python
holes = {0: 30, 100: 30, 200: 30}
print(sum(holes.values()), "free, but largest block is", max(holes.values()))
```

```text
90 free, but largest block is 30
```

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data structures](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)

## Sources

- [OSTEP: Free-Space Management](https://pages.cs.wisc.edu/~remzi/OSTEP/vm-freespace.pdf)
