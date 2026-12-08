---
title: "Backtracking: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Backtracking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Backtracking is [DFS](../08-graphs/overview.en.md) over an implicit tree of states. Memory is proportional to the depth, not to the number of options.

The **minimum remaining values** (MRV) heuristic: choose the variable with the fewest allowed values — dead ends are found earlier.

```python
def solve(grid):
    empty = [(r, c) for r in range(4) for c in range(4) if grid[r][c] == 0]
    if not empty:
        return True
    def options(cell):
        r, c = cell
        used = set(grid[r]) | {grid[i][c] for i in range(4)}
        used |= {grid[i][j] for i in range(r // 2 * 2, r // 2 * 2 + 2) for j in range(c // 2 * 2, c // 2 * 2 + 2)}
        return [d for d in range(1, 5) if d not in used]
    r, c = min(empty, key=lambda cell: len(options(cell)))     # most constrained cell first
    for d in options((r, c)):
        grid[r][c] = d
        if solve(grid):
            return True
    grid[r][c] = 0
    return False

grid = [[1, 0, 0, 0], [0, 0, 3, 0], [0, 4, 0, 0], [0, 0, 0, 2]]
print(solve(grid))
for row in grid:
    print(row)
```

```text
True
[1, 3, 2, 4]
[4, 2, 3, 1]
[2, 4, 1, 3]
[3, 1, 4, 2]
```

## Reference

| What is enumerated | How many | Tool |
|---|---|---|
| subsets | `2ⁿ` | recursion, bit masks |
| permutations | `n!` | `itertools.permutations` |
| k-combinations | `C(n, k)` | `itertools.combinations` |
| with repetition | `nᵏ` | `itertools.product` |
| balanced parentheses | Catalan number | pruned search |

```python
from math import factorial

for n in (10, 15, 20):
    print(n, 2**n, factorial(n))
```

```text
10 1024 3628800
15 32768 1307674368000
20 1048576 2432902008176640000
```

## Gotchas

### A reference instead of a copy

```python
result, current = [], []
for x in (1, 2):
    current.append(x)
    result.append(current)          # the same list object, not a snapshot
current.clear()
print(result)
```

```text
[[], []]
```

### The mark was not removed

```python
def count_paths(graph, start, end, undo):
    seen = set()
    def go(node):
        if node == end:
            return 1
        seen.add(node)
        total = sum(go(t) for t in graph[node] if t not in seen)
        if undo:
            seen.discard(node)
        return total
    return go(start)

graph = {1: [2, 3], 2: [4], 3: [2], 4: []}
print(count_paths(graph, 1, 4, undo=True), count_paths(graph, 1, 4, undo=False))
```

```text
2 1
```

Without rollback this is a traversal, not path enumeration: some paths are lost.

### `itertools` does not know about equal values

```python
from itertools import permutations

print(len(list(permutations("aab"))), len(set(permutations("aab"))))
```

```text
6 3
```

### Caching over mutable state

Memoization is correct only if the result depends solely on the arguments. A shared `seen` set or board outside the key makes the cache wrong.

## Trade-offs and alternatives

- **Own search or a solver:** for complex constraints a SAT or CP solver is often faster than any home-made heuristic.
- **Accuracy or time:** under a time limit return the best found.
- **Search or DP:** if the state is small and repeats, DP wins.

## Interview questions

**1. How does backtracking differ from brute force?**

<details><summary>Answer</summary>

It cuts branches without waiting for a complete solution.

</details>

**2. What is the memory of backtracking?**

<details><summary>Answer</summary>

Proportional to the depth.

</details>

**3. How do you avoid duplicate solutions?**

<details><summary>Answer</summary>

Sort and skip equal values at the same level.

</details>

**4. What is branch and bound?**

<details><summary>Answer</summary>

Pruning by an estimate of the best possible result of a branch.

</details>

**5. What must the estimate be?**

<details><summary>Answer</summary>

Optimistic: never worse than the true best in the branch.

</details>

**6. How do you enumerate subsets without recursion?**

<details><summary>Answer</summary>

With numbers 0 to `2ⁿ − 1` as masks.

</details>

**7. Up to which n is enumerating permutations feasible?**

<details><summary>Answer</summary>

Roughly 10–11 in pure Python.

</details>

**8. What does variable ordering give?**

<details><summary>Answer</summary>

Early detection of dead ends and a smaller tree.

</details>

**9. Can it be parallelized?**

<details><summary>Answer</summary>

Yes, branches are independent; but their sizes vary widely.

</details>

**10. When can a problem not beat search?**

<details><summary>Answer</summary>

For NP-hard problems no polynomial algorithms are known.

</details>

## Cheat sheet

| Step | Action |
|---|---|
| check | are constraints violated |
| choose | change the state |
| explore | recursive call |
| undo | restore the state |
| save | a copy of the solution |

## Related materials

- [Graphs](../08-graphs/overview.en.md)
- [Dynamic programming](../11-dynamic-programming/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: itertools](https://docs.python.org/3/library/itertools.html)
- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
