---
title: "Exercises: dynamic programming"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: dynamic programming

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 House robber

**Task:** the maximum sum when adjacent houses cannot both be taken.

**Expected result:**

```text
12 10
```

<details><summary>Hint</summary>

Two states: took the current one or not.

</details>

<details><summary>Solution</summary>

```python
def rob(houses):
    take, skip = 0, 0
    for money in houses:
        take, skip = skip + money, max(skip, take)
    return max(take, skip)

print(rob([2, 7, 9, 3, 1]), rob([5, 1, 1, 5]))
```

```text
12 10
```

Constant memory: only the previous step is needed.

</details>

## 2. 🟡 Split equally

**Task:** can the numbers be split into two parts with equal sums.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

It is a knapsack over reachable sums.

</details>

<details><summary>Solution</summary>

```python
def can_split(a):
    total = sum(a)
    if total % 2:
        return False
    reachable = 1                         # bit k is set if sum k is reachable
    for x in a:
        reachable |= reachable << x
    return bool(reachable >> (total // 2) & 1)

print(can_split([1, 5, 11, 5]), can_split([1, 2, 3, 5]))
```

```text
True False
```

A Python integer works as a bitset: one shift updates all sums at once.

</details>

## 3. 🔴 Word break

**Task:** split a string into dictionary words or return `None`.

**Expected result:**

```text
['cat', 'sand', 'dog']
None
```

<details><summary>Hint</summary>

The state is a position in the string.

</details>

<details><summary>Solution</summary>

```python
from functools import cache

def word_break(text, words):
    words = frozenset(words)

    @cache
    def solve(i):
        if i == len(text):
            return []
        for j in range(i + 1, len(text) + 1):
            if text[i:j] in words:
                rest = solve(j)
                if rest is not None:
                    return [text[i:j]] + rest
        return None

    return solve(0)

print(word_break("catsanddog", ["cat", "cats", "and", "sand", "dog"]))
print(word_break("catsandog", ["cats", "dog", "sand", "and", "cat"]))
```

```text
['cat', 'sand', 'dog']
None
```

Without the cache failing suffixes would be explored exponentially often.

</details>
