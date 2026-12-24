---
title: "Backtracking: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 12-backtracking
part: 2
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Backtracking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) · **Time:** ~1 h

## What this module is about

[Recursion](../04-recursion-and-binary-search/basics.en.md) can split a task into parts; backtracking uses it to enumerate options. It is needed when there is no formula or greedy rule and all solutions or any solution under constraints are required. By the end of the module the reader can:

- enumerate subsets and permutations with a recursive search with undoing of the choice;
- prune hopeless branches before the leaves and see the gain in the number of nodes;
- use ready `itertools` where pruning is not needed.

## The model: a maze and chalk

An explorer walks along a corridor marking the way with chalk. At a dead end they return and erase the mark trying another turn. **Backtracking** is a traversal of a tree of choices: at each step a choice is made, the rest is solved recursively and then the choice is **undone**. **Pruning** is giving up on a branch as soon as it is clear it has no solution. Without pruning backtracking equals full brute force; with good pruning it is often practical on tasks where brute force is impossible.

```mermaid
flowchart TD
  R[Start] --> A[Choose a]
  R --> B[Choose b]
  A --> A1["a, then c"]
  A --> A2["a, then d: invalid, cut"]
  B --> B1[...]
```

## Why it matters

Some problems have no quick formula: options have to be tried. The point is to do it without repetition and wasted work.

## Subsets

For each element there are two decisions: take or skip. After returning, the choice is undone.

```python
def subsets(items):
    result, current = [], []
    def go(i):
        if i == len(items):
            result.append(current.copy())
            return
        go(i + 1)                      # skip
        current.append(items[i])
        go(i + 1)                      # take
        current.pop()                  # undo
    go(0)
    return result

print(subsets("abc"))
```

```text
[[], ['c'], ['b'], ['b', 'c'], ['a'], ['a', 'c'], ['a', 'b'], ['a', 'b', 'c']]
```

## Permutations

At each step choose any element not yet used.

```python
def permutations(items):
    result, current, used = [], [], [False] * len(items)
    def go():
        if len(current) == len(items):
            result.append("".join(current))
            return
        for i, x in enumerate(items):
            if not used[i]:
                used[i] = True
                current.append(x)
                go()
                current.pop()
                used[i] = False
    go()
    return result

print(permutations("abc"))
```

```text
['abc', 'acb', 'bac', 'bca', 'cab', 'cba']
```

## Ready tools

For plain enumeration there is `itertools`; a custom search is needed when there is pruning.

```python
from itertools import combinations, permutations, product

print(len(list(permutations("abcd"))), len(list(combinations("abcd", 2))), len(list(product("01", repeat=4))))
```

```text
24 6 16
```

## A scenario: placing queens

The queens task is to place `n` queens on an `n × n` board so that they do not attack each other. The same choice tree is traversed twice: without pruning (checking at the leaves) and with pruning (checking at every step).

```python
def queens(n, prune):
    """Place n queens, one per row. Returns (solutions, visited nodes)."""
    cols, solutions, nodes = [], [], 0

    def safe(row, col):
        return all(c != col and abs(c - col) != row - r for r, c in enumerate(cols))

    def valid(placed):
        return all(placed[i] != placed[j] and abs(placed[i] - placed[j]) != j - i
                   for i in range(len(placed)) for j in range(i + 1, len(placed)))

    def go(row):
        nonlocal nodes
        nodes += 1
        if row == n:
            if prune or valid(cols):
                solutions.append(cols.copy())
            return
        for col in range(n):
            if prune and not safe(row, col):
                continue                  # cut the whole branch
            cols.append(col)
            go(row + 1)
            cols.pop()                    # undo the choice

    go(0)
    return solutions, nodes

for prune in (False, True):
    sols, nodes = queens(6, prune)
    print("prune" if prune else "plain", "solutions:", len(sols), "nodes:", nodes)
print("first solution on 6x6:", queens(6, True)[0][0])
print("8x8 with pruning: solutions", len(queens(8, True)[0]), "nodes", queens(8, True)[1])
```

```text
plain solutions: 4 nodes: 55987
prune solutions: 4 nodes: 153
first solution on 6x6: [1, 3, 5, 0, 2, 4]
8x8 with pruning: solutions 92 nodes 2057
```

### Walkthrough

- Both variants find the same number of solutions (4 on the 6×6 board) but without pruning `1 + 6 + 6² + … + 6⁶` nodes are visited and with pruning 153. A branch where two queens already attack each other cannot give a solution and it is skipped entirely.
- `cols[r]` is the column of the queen in row `r`. The `safe` check compares the column and the diagonal (`abs(c - col) == row - r`) with the queens already placed.
- `cols.pop()` after the recursive call undoes the choice: the list is shared by all branches and without undoing the next branch would see others' moves.
- For 8×8 with pruning about 2 thousand nodes are visited instead of almost 19 million without it: the earlier the check the smaller the tree.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| all subsets, permutations, combinations | backtracking or `itertools` | DP |
| puzzles with constraints (sudoku, queens, colouring) | backtracking with pruning | full brute force |
| a count or optimum over choices with repeating subproblems | DP ([module 11](../11-dynamic-programming/basics.en.md)) | backtracking (exponential) |
| a locally correct choice | greedy ([module 10](../10-greedy/basics.en.md)) | backtracking |
| path search in a graph | DFS ([module 08](../08-graphs/basics.en.md)) | — |

Comparison with analogues: Backtracking is DFS over an implicit tree of decisions ([graphs](../08-graphs/basics.en.md)). It is exponential in the worst case but yields the solutions themselves; DP is faster when only a count or optimum is needed and subproblems repeat; SAT and CSP solvers use the same ideas with clever heuristics. See the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `subsets` return if `current` is appended instead of `current.copy()`?
2. How many tree nodes do permutations of 4 elements have (counting the root and leaves)?
3. What changes in the number of queen solutions if `cols.pop()` is not called?

<details>
<summary>Answers</summary>

1. The result is a list of identical (finally empty) lists: one and the same object lies everywhere and by the end it is cleared.
2. `1 + 4 + 4·3 + 4·3·2 + 4·3·2·1 = 65` nodes.
3. The following branches see others' queens and find fewer solutions (in this scenario a wrong result).

</details>

## Beginner mistakes

- ❌ Appending the `current` list itself to the result → ✅ its copy.
- ❌ Forgetting to undo a choice → ✅ symmetric actions before and after recursion.
- ❌ Checking constraints only at the leaves → ✅ at every step.

## Summary

- Backtracking is a recursive traversal of choices: choose, solve the rest, undo the choice.
- The choice list is shared by branches so undoing is mandatory and a copy goes into the result.
- Pruning by a check at every step shrinks the tree by orders of magnitude (queens 8×8: ~2 thousand nodes instead of ~19 million).
- `itertools` exists for plain enumeration; custom backtracking is needed for pruning.
- In the worst case backtracking is exponential.

**Next:** how to search substrings faster than by brute force — in [module 13](../13-string-algorithms/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Graphs and DFS](../08-graphs/overview.en.md)

## Sources

- [Python: itertools](https://docs.python.org/3/library/itertools.html)
