---
title: "Sorting: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Sorting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Quicksort

Choose a pivot, split into smaller, equal and larger, sort the outer parts.

```python
import random

def quick_sort(a):
    if len(a) <= 1:
        return a
    pivot = random.choice(a)
    less = [x for x in a if x < pivot]
    equal = [x for x in a if x == pivot]
    greater = [x for x in a if x > pivot]
    return quick_sort(less) + equal + quick_sort(greater)

print(quick_sort([5, 2, 4, 1, 3, 2]))
```

```text
[1, 2, 2, 3, 4, 5]
```

This version is simple but spends memory. The classic one rearranges elements in place. A random pivot makes the quadratic case unlikely; separating the equal ones protects against many duplicates.

## Heapsort

Build a heap in `O(n)` and take the minimum `n` times:

```python
import heapq

def heap_sort(a):
    heap = list(a)
    heapq.heapify(heap)
    return [heapq.heappop(heap) for _ in range(len(heap))]

print(heap_sort([5, 2, 4, 1, 3]))
print(heapq.nsmallest(2, [5, 2, 4, 1, 3]))
```

```text
[1, 2, 3, 4, 5]
[1, 2]
```

## Counting and radix sort

```python
def counting_sort(a, max_value):
    counts = [0] * (max_value + 1)
    for x in a:
        counts[x] += 1
    return [value for value, c in enumerate(counts) for _ in range(c)]

def radix_sort(a):                       # non-negative integers
    shift = 0
    while a and max(a) >> shift:
        buckets = [[] for _ in range(256)]
        for x in a:
            buckets[(x >> shift) & 255].append(x)
        a = [x for bucket in buckets for x in bucket]
        shift += 8
    return a

print(counting_sort([3, 0, 3, 1], 3))
print(radix_sort([70000, 5, 300, 5]))
```

```text
[0, 1, 3, 3]
[5, 5, 300, 70000]
```

Counting sort is `O(n + k)`, where `k` is the range of values. Radix sort is `O(d·(n + b))` for `d` digits in base `b`; every pass must be stable.

## Stability and several keys

```python
rows = [("dev", "bob"), ("ops", "ann"), ("dev", "ann")]
rows.sort(key=lambda r: r[1])      # secondary key first
rows.sort(key=lambda r: r[0])      # primary key last
print(rows)
print(sorted(rows, key=lambda r: (r[0], r[1])) == rows)
```

```text
[('dev', 'ann'), ('dev', 'bob'), ('ops', 'ann')]
True
```

## Comparing the algorithms

| Algorithm | Average | Worst | Memory | Stable |
|---|---|---|---|---|
| insertion | `O(n²)` | `O(n²)` | `O(1)` | yes |
| merge | `O(n log n)` | `O(n log n)` | `O(n)` | yes |
| quick (in place) | `O(n log n)` | `O(n²)` | `O(log n)` on average | no |
| heap (in place) | `O(n log n)` | `O(n log n)` | `O(1)` | no |
| counting | `O(n + k)` | `O(n + k)` | `O(n + k)` | yes, in a stable implementation |

## Best practices

- Provide a `key`, not a comparison function.
- Descending by number and ascending by string: `key=lambda r: (-r.score, r.name)`.
- For the top `k` of `n` with small `k` use `heapq`.

## Common mistakes

- ❌ The pivot is always the first element → ✅ on sorted data that is `O(n²)`.
- ❌ Counting sort with a huge range → ✅ memory is `O(k)`.
- ❌ Comparing incomparable types → ✅ bring them to one type with a key.

## Comparison with other tracks

In .NET `Array.Sort` and `List<T>.Sort` use introspective sort and are **unstable**, while LINQ's `OrderBy` is stable.

## Related materials

- Next: [expert theory](expert.en.md)
- [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [Python: Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
- [.NET: `List<T>.Sort`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.sort)
- [.NET: Enumerable.OrderBy](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.orderby)
