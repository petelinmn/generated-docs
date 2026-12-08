---
title: "Sorting: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Sorting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

CPython sorts with an adaptive merge sort (Timsort): it finds already ordered runs, extends short ones with binary insertion and merges them; since 3.11 the merge order is chosen by the Powersort strategy. Ordered data needs `n − 1` comparisons:

```python
class Counted:
    comparisons = 0

    def __init__(self, v):
        self.v = v

    def __lt__(self, other):
        Counted.comparisons += 1
        return self.v < other.v

for data in (range(1000), range(999, -1, -1)):
    Counted.comparisons = 0
    sorted(Counted(v) for v in data)
    print(Counted.comparisons)
```

```text
999
999
```

A strictly descending run is reversed, so it also costs `n − 1` comparisons. The `__lt__` method is enough for sorting.

## Reference

| Tool | Purpose |
|---|---|
| `sorted(it, key=None, reverse=False)` | a new list from any iterable |
| `list.sort(key=None, reverse=False)` | in place, lists only |
| `functools.cmp_to_key(cmp)` | a comparison function as a key |
| `functools.total_ordering` | complete a class's comparison operations |
| `operator.itemgetter`, `attrgetter` | keys by index and attribute |
| `heapq.nsmallest`, `nlargest` | the `k` extremes |
| `heapq.merge(*iterables)` | lazy merge of sorted inputs |
| `bisect.insort` | keep a list sorted |

```python
import heapq
from functools import cmp_to_key
from operator import itemgetter

print(list(heapq.merge([1, 4], [2, 3])))
print(sorted([("a", 2), ("b", 1)], key=itemgetter(1)))
print(sorted(["10", "9"], key=cmp_to_key(lambda a, b: int(a + b < b + a) - int(a + b > b + a))))
```

```text
[1, 2, 3, 4]
[('b', 1), ('a', 2)]
['9', '10']
```

The key is computed once per element:

```python
calls = []
sorted([3, 1, 2], key=lambda x: calls.append(x) or x)
print(len(calls))
```

```text
3
```

## Gotchas

### `reverse=True` is not the same as reversing the result

```python
rows = [("a", 1), ("b", 1)]
print(sorted(rows, key=lambda r: r[1], reverse=True))
print(sorted(rows, key=lambda r: r[1])[::-1])
```

```text
[('a', 1), ('b', 1)]
[('b', 1), ('a', 1)]
```

`reverse=True` keeps the original order of equal elements.

### NaN breaks the order

```python
nan = float("nan")
print(sorted([3.0, nan, 1.0]))
```

```text
[3.0, nan, 1.0]
```

Any comparison with NaN is false. Filter them out or use the key `(math.isnan(x), x)`.

### The list during sorting

```python
a = [3, 1, 2]
try:
    a.sort(key=lambda x: a.append(x) or x)
except ValueError as error:
    print(error)
```

```text
list modified during sort
```

### Mixed types

```python
try:
    sorted([1, "2", 3])
except TypeError as error:
    print(error)
print(sorted([1, "2", 3], key=int))
```

```text
'<' not supported between instances of 'str' and 'int'
[1, '2', 3]
```

## Trade-offs and alternatives

- **Stability against memory:** merge sort is stable but needs a buffer.
- **Full against partial sorting:** for a median there is quickselect — `O(n)` on average.
- **External sorting:** data does not fit in memory — sort chunks and merge (`heapq.merge`).
- **Maintained order:** with frequent insertions a tree beats repeated sorting.

## Interview questions

**1. Why can't a comparison sort be faster than `n log n`?**

<details><summary>Answer</summary>

It must tell `n!` permutations apart; the decision tree is at least `log₂ n!` high.

</details>

**2. What is stability and why does it matter?**

<details><summary>Answer</summary>

Elements with equal keys keep their order; this allows sorting by several keys in passes.

</details>

**3. When is quicksort quadratic?**

<details><summary>Answer</summary>

When partitioning is constantly degenerate: for example, an end pivot on a sorted array.

</details>

**4. Why is quicksort better than merge sort in practice?**

<details><summary>Answer</summary>

It works in place and is cache friendly. But it is unstable and has a quadratic worst case.

</details>

**5. What is introspective sort?**

<details><summary>Answer</summary>

Quicksort that switches to heapsort when recursion is too deep and to insertion sort for small parts.

</details>

**6. How do you find the k-th largest element?**

<details><summary>Answer</summary>

Quickselect in `O(n)` on average or a heap of size `k` in `O(n log k)`.

</details>

**7. How do you sort an array of 0, 1 and 2 in one pass?**

<details><summary>Answer</summary>

Three-way partitioning (the Dutch national flag problem) with three pointers.

</details>

**8. How many times is `key` called?**

<details><summary>Answer</summary>

Once per element.

</details>

**9. How do you sort a file larger than memory?**

<details><summary>Answer</summary>

External merge: sorted chunks on disk, then a k-way merge.

</details>

**10. Is `List<T>.Sort` in .NET stable?**

<details><summary>Answer</summary>

No. Use `OrderBy` for stability.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| sort | `sorted(x, key=...)` |
| several keys | a tuple in `key` |
| top k | `heapq.nlargest` |
| merge sorted inputs | `heapq.merge` |

## Related materials

- [Search trees: when order must be maintained](../06-trees/overview.en.md)
- [PostgreSQL query plans: sorting in a database](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
- [CPython: listsort.txt](https://github.com/python/cpython/blob/main/Objects/listsort.txt)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
