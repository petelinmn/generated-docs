---
title: "Backtracking: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Backtracking: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Pruning: eight queens

Place one queen per row and discard occupied columns and diagonals at once. About two thousand nodes are visited instead of millions of placements.

```python
def queens(n):
    columns, down, up = set(), set(), set()
    count = nodes = 0
    def place(row):
        nonlocal count, nodes
        if row == n:
            count += 1
            return
        for c in range(n):
            if c in columns or row - c in down or row + c in up:
                continue                       # prune the whole branch at once
            nodes += 1
            columns.add(c); down.add(row - c); up.add(row + c)
            place(row + 1)
            columns.remove(c); down.remove(row - c); up.remove(row + c)
    place(0)
    return count, nodes

print(queens(8), 8**8)
```

```text
(92, 2056) 16777216
```

## Duplicates and early exit

Sorting allows both skipping equal values at the same level and breaking out of the loop.

```python
def combination_sum(numbers, target):
    numbers = sorted(numbers)
    result, current = [], []
    def go(start, left):
        if left == 0:
            result.append(current.copy())
            return
        for i in range(start, len(numbers)):
            if numbers[i] > left:              # sorted: the rest are too big as well
                break
            if i > start and numbers[i] == numbers[i - 1]:
                continue                       # same value at the same depth: duplicate
            current.append(numbers[i])
            go(i + 1, left - numbers[i])
            current.pop()
    go(0, target)
    return result

print(combination_sum([10, 1, 2, 7, 6, 1, 5], 8))
```

```text
[[1, 1, 6], [1, 2, 5], [1, 7], [2, 6]]
```

## Branch and bound

For optimization an optimistic estimate of a branch is computed; if it is not better than the best found, the branch is dropped.

```python
def best_knapsack(capacity, items):
    items = sorted(items, key=lambda i: i[0] / i[1], reverse=True)
    best = 0
    def bound(i, room, value):                 # optimistic estimate: fractions allowed
        for v, w in items[i:]:
            if w > room:
                return value + v * room / w
            room, value = room - w, value + v
        return value
    def go(i, room, value):
        nonlocal best
        best = max(best, value)
        if i == len(items) or bound(i, room, value) <= best:
            return
        v, w = items[i]
        if w <= room:
            go(i + 1, room - w, value + v)
        go(i + 1, room, value)
    go(0, capacity, 0)
    return best

print(best_knapsack(50, [(60, 10), (100, 20), (120, 30)]))
```

```text
220
```

## Lazy enumeration

A generator yields solutions one at a time: out of `2⁴⁰` subsets you can take the first suitable one.

```python
def subsets_lazy(items):
    if not items:
        yield []
        return
    for rest in subsets_lazy(items[1:]):
        yield rest
        yield [items[0]] + rest

for s in subsets_lazy(list(range(40))):
    if len(s) == 2:
        print(s)
        break
```

```text
[0, 1]
```

## Best practices

- Maintain sets of occupied resources instead of rechecking the whole board.
- Start with the most constrained variables.
- Exploit symmetries to avoid searching the same thing twice.

## Common mistakes

- ❌ Copying the whole state at every step → ✅ modify and roll back.
- ❌ Collecting all solutions when one is needed → ✅ return `True` and stop.

## Comparison with other tracks

SAT and constraint solvers are the industrial development of this method, learning from dead ends.

## Related materials

- Next: [expert theory](expert.en.md)
- [Coping with hard problems](../../../theory-of-computation/overview.en.md)

## Sources

- [Python: itertools.permutations](https://docs.python.org/3/library/itertools.html#itertools.permutations)
- [Python: Generators](https://docs.python.org/3/howto/functional.html#generators)
