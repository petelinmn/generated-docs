---
title: "Exercises: greedy algorithms"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: greedy algorithms

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Hand out cookies

**Task:** the maximum number of children who get a cookie at least as big as their appetite.

**Expected result:**

```text
1 2
```

<details><summary>Hint</summary>

Sort both lists.

</details>

<details><summary>Solution</summary>

```python
def assign_cookies(greed, sizes):
    greed, sizes = sorted(greed), sorted(sizes)
    child = 0
    for size in sizes:
        if child < len(greed) and size >= greed[child]:
            child += 1
    return child

print(assign_cookies([1, 2, 3], [1, 1]), assign_cookies([1, 2], [1, 2, 3]))
```

```text
1 2
```

The smallest suitable cookie goes to the least demanding child.

</details>

## 2. 🟡 Can you reach the end

**Task:** each cell holds the maximum jump length; is the end reachable.

**Expected result:**

```text
True False
```

<details><summary>Hint</summary>

Track the farthest reachable cell.

</details>

<details><summary>Solution</summary>

```python
def can_reach(jumps):
    furthest = 0
    for i, step in enumerate(jumps):
        if i > furthest:
            return False
        furthest = max(furthest, i + step)
    return True

print(can_reach([2, 3, 1, 1, 4]), can_reach([3, 2, 1, 0, 4]))
```

```text
True False
```

One pass instead of searching all routes.

</details>

## 3. 🔴 Gas stations in a circle

**Task:** find a station from which you can complete the circle, or `-1`.

**Expected result:**

```text
3 -1
```

<details><summary>Hint</summary>

If the tank goes negative, none of the passed stations can be the start.

</details>

<details><summary>Solution</summary>

```python
def gas_station(gas, cost):
    if sum(gas) < sum(cost):
        return -1
    start, tank = 0, 0
    for i, (g, c) in enumerate(zip(gas, cost)):
        tank += g - c
        if tank < 0:                      # no station up to i can be the start
            start, tank = i + 1, 0
    return start

print(gas_station([1, 2, 3, 4, 5], [3, 4, 5, 1, 2]), gas_station([2, 3, 4], [3, 4, 3]))
```

```text
3 -1
```

Existence of a solution follows from the total fuel being sufficient.

</details>
