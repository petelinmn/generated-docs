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
updated: 2026-12-08
---

# Sorting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) and [complexity analysis](../01-complexity-analysis/basics.en.md) · **Time:** ~1.5 h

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

## Beginner mistakes

- ❌ `a = a.sort()` → ✅ `a.sort()` or `a = sorted(a)`.
- ❌ Sorting to take the minimum → ✅ `min(a)` in `O(n)`.
- ❌ Sorting numbers written as strings → ✅ `key=int`.

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
