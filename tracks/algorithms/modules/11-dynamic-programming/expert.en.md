---
title: "Dynamic programming: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Dynamic programming: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

DP is a traversal of the directed acyclic [graph](../08-graphs/overview.en.md) of states in topological order. Memoization finds that order by itself, tabulation requires you to state it.

**DP over subsets.** When it matters which elements were used, the set is encoded in bits. Travelling salesman: `O(2ⁿ·n²)` instead of `O(n!)`.

```python
from functools import cache

dist = [[0, 10, 15, 20], [10, 0, 35, 25], [15, 35, 0, 30], [20, 25, 30, 0]]
n = len(dist)

@cache
def tour(city, visited):
    if visited == (1 << n) - 1:
        return dist[city][0]
    return min(dist[city][t] + tour(t, visited | 1 << t) for t in range(n) if not visited >> t & 1)

print(tour(0, 1))
```

```text
80
```

## Reference

| Class | State | Example | Time |
|---|---|---|---|
| linear | position | staircase, house robber | `O(n)` |
| knapsack | item and capacity | 0/1, unbounded | `O(n·W)` |
| two strings | two prefixes | LCS, distance | `O(n·m)` |
| intervals | left and right bound | matrix chain | `O(n³)` |
| trees | vertex and choice | independent set | `O(n)` |
| subsets | bit mask | travelling salesman | `O(2ⁿ·n²)` |
| digits | position and constraint | counting numbers | `O(length·states)` |

`O(n·W)` for knapsack is **pseudo-polynomial**: `W` grows exponentially with the number of bits used to write it.

## Gotchas

### Loop order changes what is counted

```python
def combinations_count(amount, coins):
    dp = [1] + [0] * amount
    for c in coins:                      # coins outside: order does not matter
        for a in range(c, amount + 1):
            dp[a] += dp[a - c]
    return dp[amount]

def sequences_count(amount, coins):
    dp = [1] + [0] * amount
    for a in range(1, amount + 1):       # amount outside: order matters
        dp[a] = sum(dp[a - c] for c in coins if c <= a)
    return dp[amount]

print(combinations_count(4, [1, 2]), sequences_count(4, [1, 2]))
```

```text
3 5
```

### Traversal direction in knapsack

```python
def zero_one(capacity, items, downward):
    dp = [0] * (capacity + 1)
    for value, weight in items:
        order = range(capacity, weight - 1, -1) if downward else range(weight, capacity + 1)
        for c in order:
            dp[c] = max(dp[c], dp[c - weight] + value)
    return dp[capacity]

print(zero_one(10, [(7, 5)], True), zero_one(10, [(7, 5)], False))
```

```text
7 14
```

Going upwards takes one item repeatedly — that is the unbounded knapsack.

### `[[0] * m] * n` is one row repeated

```python
wrong = [[0] * 3] * 2
wrong[0][0] = 1
right = [[0] * 3 for _ in range(2)]
right[0][0] = 1
print(wrong)
print(right)
```

```text
[[1, 0, 0], [1, 0, 0]]
[[1, 0, 0], [0, 0, 0]]
```

### Deep memoization hits the stack

```python
from functools import cache

@cache
def count(n):
    return 0 if n == 0 else 1 + count(n - 1)

try:
    count(100_000)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

## Trade-offs and alternatives

- **Memoization or tabulation:** the first computes only needed states, the second has no call overhead and no stack overflow.
- **Memory or reconstruction:** a compressed table saves memory but loses the path.
- **DP or greedy:** greedy is faster but not always correct.

## Interview questions

**1. When does DP apply?**

<details><summary>Answer</summary>

There are overlapping subproblems and optimal substructure.

</details>

**2. How does DP differ from divide and conquer?**

<details><summary>Answer</summary>

The subproblems overlap.

</details>

**3. How do you estimate complexity?**

<details><summary>Answer</summary>

Number of states times transition cost.

</details>

**4. Why go downwards in 0/1 knapsack?**

<details><summary>Answer</summary>

To use values of the previous step and not take an item twice.

</details>

**5. Is the knapsack algorithm polynomial?**

<details><summary>Answer</summary>

It is pseudo-polynomial.

</details>

**6. How do you reconstruct the answer?**

<details><summary>Answer</summary>

Store the choice in each state or walk the table backwards.

</details>

**7. Where is edit distance used?**

<details><summary>Answer</summary>

Spell checking, fuzzy search, sequence comparison.

</details>

**8. What is optimal substructure?**

<details><summary>Answer</summary>

An optimal solution consists of optimal solutions of subproblems.

</details>

**9. Why is the longest simple path not solved this way?**

<details><summary>Answer</summary>

Subproblems are not independent: a path may not revisit vertices.

</details>

**10. What if there are too many states?**

<details><summary>Answer</summary>

Look for a more compact state, approximations or other methods.

</details>

## Cheat sheet

| Problem | State |
|---|---|
| fewest coins | amount |
| knapsack | capacity |
| two strings | pair of prefixes |
| no adjacent items | taken or not |
| which are used | bit mask |

## Related materials

- [Backtracking](../12-backtracking/overview.en.md)
- [Shortest paths](../09-shortest-paths-and-mst/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: functools](https://docs.python.org/3/library/functools.html)
- [cp-algorithms: Knapsack](https://cp-algorithms.com/dynamic_programming/knapsack.html)
