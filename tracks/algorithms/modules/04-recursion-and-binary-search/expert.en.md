---
title: "Recursion and binary search: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Recursion and binary search: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Python limits recursion depth so that infinite recursion ends with an exception rather than a crashed process. The limit is read with `sys.getrecursionlimit()` and changed with `sys.setrecursionlimit()`; too high a value can lead to a crash. CPython has no tail call elimination.

```python
import sys

def countdown(n):
    return 0 if n == 0 else countdown(n - 1)

print(sys.getrecursionlimit())
try:
    countdown(100_000)
except RecursionError:
    print("RecursionError")
```

```text
1000
RecursionError
```

## Reference

### Kinds of recursion

| Kind | Sign | Example |
|---|---|---|
| linear | one call | factorial |
| tail | the call is the last action | a loop written as recursion |
| tree | several calls | naive Fibonacci |
| mutual | `f` calls `g`, `g` calls `f` | expression parsing |

### The bisect module

| Function | What it does |
|---|---|
| `bisect_left(a, x, lo=0, hi=len(a), key=None)` | position before the equal `x` |
| `bisect_right(...)`, `bisect(...)` | position after the equal `x` |
| `insort_left`, `insort_right`, `insort` | find and insert, `O(n)` |

The `key` parameter appeared in Python 3.10. It is applied to the array elements, and for `bisect_*` the argument `x` is compared with the result of `key`.

```python
from bisect import bisect_left

people = [("ann", 20), ("bob", 30), ("eve", 40)]
print(bisect_left(people, 30, key=lambda p: p[1]))
```

```text
1
```

### Binary search templates

| Task | Condition `ok(i)` |
|---|---|
| first `>= x` | `a[i] >= x` |
| first `> x` | `a[i] > x` |
| last `<= x` | (first `> x`) − 1 |
| boundary in a rotated array | `a[i] <= a[-1]` |

## Gotchas

### Unsorted data raises no error

```python
from bisect import bisect_left

a = [5, 1, 4, 2, 3]
i = bisect_left(a, 5)
print(i, 5 in a)
```

```text
5 True
```

The search "does not find" an existing element and stays silent.

### A cache keeps objects and grows

```python
from functools import cache

@cache
def square(n):
    return n * n

for i in range(1000):
    square(i)
print(square.cache_info().currsize)
square.cache_clear()
print(square.cache_info().currsize)
```

```text
1000
0
```

For a long-running process use `lru_cache(maxsize=...)`.

### Memoization does not remove the depth limit

```python
from functools import cache

@cache
def depth(n):
    return 0 if n == 0 else depth(n - 1) + 1

try:
    depth(100_000)
except RecursionError:
    print("RecursionError")
for i in range(0, 100_001, 500):
    depth(i)
print(depth(100_000))
```

```text
RecursionError
100000
```

Filling the cache from the bottom in portions keeps the stack shallow.

### The middle and overflow

Python integers do not overflow, so `(lo + hi) // 2` is safe. In languages with fixed width the sum may overflow; people write `lo + (hi - lo) / 2`.

## Trade-offs and alternatives

- **Recursion or your own stack:** recursion reads easier, your own stack does not hit the limit.
- **Binary search or hash table:** the table is faster for exact match, the search gives neighbours and ranges.
- **Memoization or tabulation:** the first computes only what is needed, the second uses no stack.

## Interview questions

**1. What is mandatory in a recursive function?**

<details><summary>Answer</summary>

A base case and a step that moves towards it.

</details>

**2. How much memory does binary search take?**

<details><summary>Answer</summary>

Iterative: `O(1)`; recursive: `O(log n)` of stack.

</details>

**3. Does Python optimize tail recursion?**

<details><summary>Answer</summary>

No, CPython keeps a frame for every call.

</details>

**4. How do you count occurrences of an element in a sorted array?**

<details><summary>Answer</summary>

`bisect_right - bisect_left`, `O(log n)`.

</details>

**5. How do you search a rotated sorted array without duplicates?**

<details><summary>Answer</summary>

Find the rotation point by binary search with the condition `a[i] <= a[-1]`, then search the right part.

</details>

**6. When does binary search on the answer apply?**

<details><summary>Answer</summary>

When checking a candidate is monotonic and cheaper than building the answer directly.

</details>

**7. What is the complexity of `insort`?**

<details><summary>Answer</summary>

`O(n)` because elements shift, although the position is found in `O(log n)`.

</details>

**8. Solve the Towers of Hanoi: how many moves?**

<details><summary>Answer</summary>

`2ⁿ − 1`: move `n−1` disks, the big disk, and `n−1` again.

</details>

**9. How do you rewrite a recursive tree traversal without recursion?**

<details><summary>Answer</summary>

An explicit stack of nodes; for post-order you must remember whether the children were processed.

</details>

**10. Can you binary search a linked list in `O(log n)`?**

<details><summary>Answer</summary>

No: getting to the middle costs `O(n)` by itself.

</details>

## Cheat sheet

| Sign of the task | Technique |
|---|---|
| nested structure | recursion |
| repeated subproblems | `cache` |
| sorted | `bisect` |
| "the smallest k that works" | search on the answer |

## Related materials

- [Theory of computation: induction and invariants](../../../theory-of-computation/overview.en.md)
- [Compilers: recursive descent](../../../compilers/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
- [Python: functools](https://docs.python.org/3/library/functools.html)
