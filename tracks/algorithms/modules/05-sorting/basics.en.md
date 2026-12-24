---
title: "Sorting: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Sorting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) and [complexity analysis](../01-complexity-analysis/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The binary search from [module 04](../04-recursion-and-binary-search/basics.en.md) needs ordered data. Sorting is also needed in itself: results by price, ratings, merging samples. By the end of the module the reader can:

- use `sorted`, `list.sort` and the `key` parameter;
- write insertion sort and merge sort and name their complexity;
- explain the stability of sorting and apply it to several keys;
- choose a sort in real tasks.

## The model: ordering cards in a hand and merging two piles

There are two fundamentally different approaches. **Insertion sort** is like arranging cards in a hand: take the next one and move it to its place among those already ordered; simple, fast on small and nearly ordered data but `O(n²)` in the worst case. **Merge sort** is "divide and conquer": split into halves, sort each (the recursion from [module 04](../04-recursion-and-binary-search/basics.en.md)) and merge two ordered piles in one pass. The depth of splitting is `log n`, each level does `n` work and the total is `O(n log n)`. A sort is **stable** if equal elements keep their former order.

```mermaid
flowchart TD
  A["[5, 2, 4, 1, 3]"] --> B["[5, 2]"]
  A --> C["[4, 1, 3]"]
  B --> D["[2, 5]"]
  C --> E["[1, 3, 4]"]
  D --> F["merge: [1, 2, 3, 4, 5]"]
  E --> F
```

## Why it matters

In sorted data it is easy to search, find duplicates, take the top N and merge two sets.

## Built-in sorting

```python
words = ["pear", "Apple", "fig"]
print(sorted(words))
print(sorted(words, key=str.lower))
print(sorted(words, key=len, reverse=True))
words.sort()
print(words)
```

```text
['Apple', 'fig', 'pear']
['Apple', 'fig', 'pear']
['Apple', 'pear', 'fig']
['Apple', 'fig', 'pear']
```

`sorted` returns a new list, `list.sort` changes the list and returns `None`. `key` computes what to compare by.

## Insertion sort

Take the next element and shift it left into place, like cards in a hand.

```python
def insertion_sort(a):
    for i in range(1, len(a)):
        x, j = a[i], i - 1
        while j >= 0 and a[j] > x:
            a[j + 1] = a[j]
            j -= 1
        a[j + 1] = x
    return a

print(insertion_sort([5, 2, 4, 1, 3]))
```

```text
[1, 2, 3, 4, 5]
```

`O(n²)` in the worst case, `O(n)` for already sorted input.

## Merge sort

Split in half, sort the halves, merge.

```python
def merge_sort(a):
    if len(a) <= 1:
        return a
    mid = len(a) // 2
    left, right = merge_sort(a[:mid]), merge_sort(a[mid:])
    result, i, j = [], 0, 0
    while i < len(left) and j < len(right):
        if right[j] < left[i]:
            result.append(right[j])
            j += 1
        else:
            result.append(left[i])
            i += 1
    return result + left[i:] + right[j:]

print(merge_sort([5, 2, 4, 1, 3]))
```

```text
[1, 2, 3, 4, 5]
```

There are `log n` levels of splitting with `O(n)` work on each: `O(n log n)` in total.

## A scenario: sorting orders and counting comparisons

Orders must be ordered by customer and by amount within a customer. **Stability** of sorting helps here: elements equal by key keep their former order. The second part compares insertion sort with the built-in sort by the number of comparisons: the count does not depend on the machine.

```python
import random
from functools import cmp_to_key

orders = [("ann", 30), ("bob", 10), ("ann", 10), ("bob", 30), ("cid", 20)]

# Sorting is stable: equal keys keep their order, so two passes sort by two keys.
by_amount = sorted(orders, key=lambda o: o[1])
by_customer_then_amount = sorted(by_amount, key=lambda o: o[0])
print(by_customer_then_amount)
print(sorted(orders, key=lambda o: (o[0], -o[1])))      # one pass: customer, amount descending

# Counting comparisons: insertion sort against the built-in sort.
def count_comparisons(sort, data):
    count = 0
    def compare(a, b):
        nonlocal count
        count += 1
        return (a > b) - (a < b)
    sort(list(data), compare)
    return count

def insertion(a, compare):
    for i in range(1, len(a)):
        x, j = a[i], i - 1
        while j >= 0 and compare(a[j], x) > 0:
            a[j + 1] = a[j]
            j -= 1
        a[j + 1] = x

def builtin(a, compare):
    a.sort(key=cmp_to_key(compare))

random.seed(1)
print(f"{'n':>6} {'insertion':>12} {'built-in':>10}")
for n in (500, 1000, 2000):
    data = random.sample(range(10 * n), n)
    print(f"{n:>6} {count_comparisons(insertion, data):>12,} {count_comparisons(builtin, data):>10,}")
print("sorted input, n=2000:", count_comparisons(insertion, range(2000)), count_comparisons(builtin, range(2000)))
```

```text
[('ann', 10), ('ann', 30), ('bob', 10), ('bob', 30), ('cid', 20)]
[('ann', 30), ('ann', 10), ('bob', 30), ('bob', 10), ('cid', 20)]
     n    insertion   built-in
   500       64,390      3,835
  1000      251,197      8,664
  2000    1,014,042     19,308
sorted input, n=2000: 1999 1999
```

### Walkthrough

- First sorting by amount and then by customer: thanks to stability the amounts within each customer stay ascending. The same result comes from one sort by the tuple key `(customer, amount)`; the minus sign on the amount reverses the order for that field only.
- The number of comparisons in insertion sort grows about 4 times when `n` doubles (`O(n²)`) and in the built-in sort a little more than twice (`O(n log n)`).
- On an already sorted input insertion sort makes `n − 1` comparisons (`O(n)`) and the built-in sort (Timsort) also finds the ready run and makes `n − 1` comparisons. This explains why Python sorts nearly ordered data very fast.
- For small arrays insertion sort is not worse than complex algorithms; complex algorithms win on large ones.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| ordinary sorting in a program | `sorted`, `list.sort` (Timsort, stable) | your own implementation |
| order by several fields | a tuple key or several stable passes | one sort by one field |
| only the first N by value are needed | `heapq.nsmallest` / `nlargest` ([module 07](../07-heaps-and-priority-queues/basics.en.md)) | sorting the whole array |
| a very small or nearly ordered array | insertion (the built-in sort uses it inside) | merge with recursion |
| data does not fit in memory | external merge sort (by parts) | in-memory sort |

Comparison with analogues: Other `O(n log n)` sorts: quicksort (fast on average but `O(n²)` in the worst case and unstable) and heapsort (in place, unstable). The built-in sorts of Python (Timsort) and many languages are hybrid: merge and insertion. The lower bound for comparison sorts is `O(n log n)`; special cases (integers in a small range) are solved by counting in `O(n)`. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why do two sorts in a row (first by amount then by customer) give the order "customer, then amount"?
2. By about how many times will the number of comparisons of insertion sort grow when `n` grows from 1000 to 4000?
3. What is the advantage of `sorted(..., key=...)` over writing your own comparison?

<details>
<summary>Answers</summary>

1. The second sort is stable: customers with equal key keep the order after the first one, that is by amount.
2. About 16 times: `n²` grows `4² = 16` times.
3. `key` is called once per element and not per comparison and the code is shorter; your own comparison (`cmp_to_key`) is called many times and is slower.

</details>

## Beginner mistakes

- ❌ `a = a.sort()` → ✅ `a.sort()` or `a = sorted(a)`.
- ❌ Sorting to take the minimum → ✅ `min(a)` in `O(n)`.
- ❌ Sorting numbers written as strings → ✅ `key=int`.

## Summary

- `sorted` returns a new list and `list.sort` changes the current one; `key` says what to compare by.
- Insertion: `O(n²)`, `O(n)` on ordered data; merge: `O(n log n)` always but needs extra memory.
- A stable sort keeps the order of equal elements; this gives sorting by several keys.
- Python's built-in sort (Timsort) is stable and uses ordered runs in the data.
- Own sorts are written rarely; understanding their cost matters.

**Next:** how to store data so that search and traversal are fast and order is built into the structure — trees — in [module 06](../06-trees/basics.en.md).

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
