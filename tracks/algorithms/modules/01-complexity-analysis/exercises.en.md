---
title: "Exercises: complexity analysis"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 01-complexity-analysis
part: 1
tags: [computer-science, algorithms, complexity, big-o, amortized-analysis]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: complexity analysis

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A pair with a given sum

**Task:** return `True` if the list has two different elements adding up to `target`. Required: `O(n)` on average.

**Expected result:**

```text
[2, 7, 11], 9 -> True
[5], 10 -> False
```

<details><summary>Hint</summary>

Which number must you have seen earlier for the current one to complete a pair?

</details>

<details><summary>Solution</summary>

```python
def has_pair(items, target):
    seen = set()
    for x in items:
        if target - x in seen:
            return True
        seen.add(x)
    return False

print(has_pair([2, 7, 11], 9), has_pair([5], 10))
```

```text
True False
```

`O(n)` memory is traded for time: looking up the complement in a set is constant on average. The check comes before the insert, so an element does not pair with itself.

</details>

## 2. 🟡 Prefix sums

**Task:** given a list of numbers and many queries "sum of elements from `i` to `j` exclusive", answer a query in `O(1)`.

**Expected result:**

```text
[3, 1, 4, 1, 5]: (0, 3) -> 8, (2, 5) -> 10
```

<details><summary>Hint</summary>

The sum of a range is the difference of two sums from the start.

</details>

<details><summary>Solution</summary>

```python
from itertools import accumulate

prefix = list(accumulate([3, 1, 4, 1, 5], initial=0))

def range_sum(i, j):
    return prefix[j] - prefix[i]

print(range_sum(0, 3), range_sum(2, 5))
```

```text
8 10
```

`O(n)` time and memory for preprocessing, then every query is `O(1)` instead of `O(j − i)`.

</details>

## 3. 🔴 Fibonacci without the exponent

**Task:** compute the `n`-th Fibonacci number in `O(n)` arithmetic operations and `O(1)` variables.

**Expected result:**

```text
fib(10) -> 55, fib(90) -> 2880067194370816120
```

<details><summary>Hint</summary>

The next number needs only the previous two.

</details>

<details><summary>Solution</summary>

```python
def fib(n):
    a, b = 0, 1
    for _ in range(n):
        a, b = b, a + b
    return a

print(fib(10), fib(90))
```

```text
55 2880067194370816120
```

`O(n)` operations. But the numbers themselves grow to `Θ(n)` bits, so for huge `n` addition is no longer constant and the total bit work becomes `Θ(n²)`.

</details>
