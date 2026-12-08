---
title: "Memory hierarchy and caches: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Memory hierarchy and caches: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Prefetching.** The processor recognizes regular access patterns and loads lines in advance; random access gets no such help.

**False sharing.** Coherence works per line: if two cores write different variables in one line, it keeps bouncing between their caches.

```python
def invalidations(offset_a, offset_b, writes=1000, line=64):
    same_line = offset_a // line == offset_b // line
    owner, count = None, 0
    for i in range(writes):
        core = i % 2                                   # two cores write in turn
        if same_line and owner not in (None, core):
            count += 1                                 # the line bounces between caches
        owner = core
    return count

print(invalidations(0, 8), invalidations(0, 64))
```

```text
999 0
```

**LRU is not always good:** a loop slightly longer than capacity misses on every access.

```python
from collections import OrderedDict

def lru_misses(sequence, capacity):
    cache, misses = OrderedDict(), 0
    for x in sequence:
        if x in cache:
            cache.move_to_end(x)
        else:
            misses += 1
            cache[x] = True
            if len(cache) > capacity:
                cache.popitem(last=False)
    return misses

loop4 = list(range(4)) * 10
loop5 = list(range(5)) * 10
print(lru_misses(loop4, 4), lru_misses(loop5, 4))
```

```text
4 50
```

## Reference

| Organization | Where a line may go | Pros | Cons |
|---|---|---|---|
| direct-mapped | one place | fast and cheap | conflicts |
| N-way set associative | one of N ways in a set | compromise | compare N tags |
| fully associative | anywhere | no conflicts | expensive, small |

| Miss | Cause | Remedy |
|---|---|---|
| compulsory | first access | prefetching, large sequential reads |
| capacity | working set exceeds cache | blocking, smaller data |
| conflict | too many lines in a set | change stride and alignment |
| coherence | another core modified the line | separate data into lines |

## Gotchas

### A list of objects is not an array of values

```python
import sys
from array import array

n = 100_000
as_list = list(range(n))
as_array = array("q", range(n))
list_bytes = sys.getsizeof(as_list) + sum(map(sys.getsizeof, as_list))
array_bytes = sys.getsizeof(as_array)
print(array_bytes < list_bytes / 3)
```

```text
True
```

### The line is not 64 bytes everywhere

For example, Apple Silicon processors use 128-byte lines. Code assuming 64 may fail to remove false sharing.

### A microbenchmark measures the cache

Re-running over the same small data shows L1 speed, not the real workload.

### Fewer operations is not always faster

Binary search over a huge array jumps around memory; at small sizes a linear scan can be faster.

## Trade-offs and alternatives

- **Array of structs or struct of arrays:** the first suits whole-object work, the second scanning one field.
- **Line alignment:** removes false sharing but wastes memory.
- **Application caching:** the same principle at system level, with the invalidation problem.

## Interview questions

**1. What is locality?**

<details><summary>Answer</summary>

The tendency to access the same or neighbouring data.

</details>

**2. Why lines?**

<details><summary>Answer</summary>

Neighbours are likely needed and tag overhead is smaller.

</details>

**3. What is a 4-way cache?**

<details><summary>Answer</summary>

Each line has four possible places in its set.

</details>

**4. How do you compute the number of sets?**

<details><summary>Answer</summary>

Size / (ways × line size).

</details>

**5. What is false sharing?**

<details><summary>Answer</summary>

Independent variables in one line cause needless coherence traffic.

</details>

**6. Why is a linked list slow?**

<details><summary>Answer</summary>

Nodes are scattered, prefetching cannot help.

</details>

**7. What is the working set?**

<details><summary>Answer</summary>

The data actively used over a period.

</details>

**8. Write-back or write-through?**

<details><summary>Answer</summary>

The first defers the memory write, the second writes at once.

</details>

**9. How do you measure misses?**

<details><summary>Answer</summary>

With hardware counters, for example `perf stat`.

</details>

**10. What does AMAT give?**

<details><summary>Answer</summary>

Average access time including misses.

</details>

## Cheat sheet

| Technique | Effect |
|---|---|
| sequential access | prefetching |
| blocking | fewer capacity misses |
| compact types | more per line |
| separate per-thread counters | no false sharing |

## Related materials

- [Bloom filters and disk reads](../../../algorithms/modules/15-probabilistic-structures/overview.en.md)
- [Virtual memory in the OS](../../../operating-systems/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
- [Python: sys.getsizeof](https://docs.python.org/3/library/sys.html#sys.getsizeof)
