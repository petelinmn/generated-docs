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
updated: 2026-12-08
---

# Backtracking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Appending the `current` list itself to the result → ✅ its copy.
- ❌ Forgetting to undo a choice → ✅ symmetric actions before and after recursion.
- ❌ Checking constraints only at the leaves → ✅ at every step.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Graphs and DFS](../08-graphs/overview.en.md)

## Sources

- [Python: itertools](https://docs.python.org/3/library/itertools.html)
