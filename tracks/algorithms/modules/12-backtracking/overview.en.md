---
title: "Backtracking"
lang: en
track: algorithms
kind: module
doc: overview
slug: 12-backtracking
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Backtracking

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Backtracking builds a solution step by step: make a choice, go deeper, and at a dead end undo the choice and try another. It is a systematic traversal of a tree of options. Its power lies in pruning: the earlier a hopeless branch is cut, the less work remains.

## Key ideas

- Three actions: choose, explore, undo.
- The solution space grows exponentially or factorially.
- Pruning checks constraints as early as possible.
- The order of choices changes speed many times over.
- Branch and bound discards what cannot beat the best found.
- Generators do not keep all solutions in memory.

## Minimal example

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

## When to use and when not

- ✅ All solutions, or any solution under tight constraints: puzzles, placements.
- ✅ Inputs are small or pruning is strong.
- ❌ Only the optimum or a count with repeating states is needed: [DP](../11-dynamic-programming/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | subsets, permutations, the search template |
| [2. Advanced](advanced.en.md) | pruning, queens, duplicates, branch and bound |
| [3. Expert](expert.en.md) | ordering heuristics, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 12-backtracking level 5` |
| 6. Tests | not generated yet — `/learn algorithms 12-backtracking level 6` |

## Related materials

- [Bit manipulation](../04b-bit-manipulation/overview.en.md)
- Prerequisites: [04 · Recursion](../04-recursion-and-binary-search/overview.en.md)
- Next: [13 · String algorithms](../13-string-algorithms/overview.en.md)
- Hard problems: [theory of computation](../../../theory-of-computation/overview.en.md), [09 · complexity classes](../../../theory-of-computation/modules/09-complexity-classes/overview.en.md)
