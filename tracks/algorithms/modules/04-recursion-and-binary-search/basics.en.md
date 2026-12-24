---
title: "Recursion and binary search: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Recursion and binary search: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** functions and [complexity analysis](../01-complexity-analysis/basics.en.md) · **Time:** ~1.5 h

## What this module is about

Nested data (folders, comments with replies, expressions with brackets) is convenient to process with a function that calls itself. From [module 01](../01-complexity-analysis/basics.en.md) it is known that halving gives `O(log n)`; this module shows how it is implemented. By the end of the module the reader can:

- write a recursive function with a base case and a step;
- explain the call stack and the recursion limit;
- write a binary search without boundary errors and use `bisect`;
- rewrite recursion as a loop with an explicit stack.

## The model: a nesting doll and a dictionary lookup

**Recursion**: a function solves a problem by reducing it to the same but smaller one. An analogy: a nesting doll. To find out how many figures are inside, the top one is opened and the same question is asked about the nested one; if the figure is empty (the **base case**) the answer is known. Without a base case the calls never end. Each call waits for the result of the nested one and keeps its variables in a **call stack frame**, and the number of frames is limited. **Binary search** is recursion "in one direction": look at the middle of sorted data and discard the half where the answer cannot be (like looking up a word in a dictionary).

```mermaid
flowchart TD
  S["solve(problem)"] --> B{"small enough?"}
  B -->|"yes: base case"| R["answer"]
  B -->|"no"| Q["solve(smaller problem)"]
  Q --> C["combine"] --> R
```

## Why it matters

Much data is nested inside itself: folders, comments with replies, bracketed expressions. It is convenient to process it with a function that calls itself.

## Base case and step

```python
def total(node):
    if isinstance(node, int):                    # base case
        return node
    return sum(total(child) for child in node)   # recursive step

print(total([1, [2, [3, 4]], 5]))
```

```text
15
```

Without a base case the calls never end.

## Call stack

Each call waits for the result of the nested one and keeps its variables in a stack frame.

```python
def factorial(n, depth=0):
    print("  " * depth + f"factorial({n})")
    if n <= 1:
        return 1
    return n * factorial(n - 1, depth + 1)

print(factorial(3))
```

```text
factorial(3)
  factorial(2)
    factorial(1)
6
```

## Binary search

Look at the middle and discard the half where the answer cannot be.

```python
def binary_search(a, target):
    lo, hi = 0, len(a)              # search in [lo, hi)
    while lo < hi:
        mid = (lo + hi) // 2
        if a[mid] < target:
            lo = mid + 1
        else:
            hi = mid
    return lo if lo < len(a) and a[lo] == target else -1

a = [2, 5, 8, 12, 16, 23]
print(binary_search(a, 12), binary_search(a, 7))
```

```text
3 -1
```

The range halves at every step: `O(log n)` steps.

## A scenario: deep nesting and the standard binary search

A folder tree is convenient to traverse with recursion but the call depth in Python is limited. The same traversal with an explicit stack works at any depth. The second part is binary search by the ready function `bisect_left`: the position of the first element not less than the value.

```python
import sys
from bisect import bisect_left

def depth_recursive(folder):
    """Maximum nesting of a folder tree, written recursively."""
    return 1 + max((depth_recursive(sub) for sub in folder), default=0)

def depth_iterative(folder):
    """The same with an explicit stack: no limit from the call stack."""
    best, stack = 0, [(folder, 1)]
    while stack:
        node, level = stack.pop()
        best = max(best, level)
        stack.extend((sub, level + 1) for sub in node)
    return best

def nested(levels):
    root = []
    node = root
    for _ in range(levels - 1):
        child = []
        node.append(child)
        node = child
    return root

print("recursion limit:", sys.getrecursionlimit())
shallow, deep = nested(50), nested(5000)
print(depth_recursive(shallow), depth_iterative(shallow))
try:
    depth_recursive(deep)
except RecursionError as error:
    print("RecursionError:", error)
print(depth_iterative(deep))

# Binary search in practice: the standard library does the halving.
prices = [100, 250, 250, 400, 900]
print(bisect_left(prices, 250), bisect_left(prices, 300), bisect_left(prices, 5000))
```

```text
recursion limit: 1000
50 50
RecursionError: maximum recursion depth exceeded
5000
1 3 5
```

### Walkthrough

- At 50 levels both versions give 50. At 5000 the recursive version fails with `RecursionError`: each call takes a frame in the call stack and the limit (1000 by default) protects the process stack from overflow.
- The iterative version keeps "what is left to process" in an ordinary list `stack` that grows on the heap so it copes with 5000 levels. Any recursion can be rewritten with an explicit stack; the choice is by readability and depth.
- `bisect_left` returns the insertion position: 1 for `250` (the first occurrence), 3 for `300` (between `250` and `400`) and 5 for `5000` (after the end). This is a binary search in `O(log n)`; to check presence compare `prices[i] == x` after checking the bound.
- The recursion limit can be raised (`sys.setrecursionlimit`) but too large a value risks crashing the interpreter: rewriting as a loop is more reliable.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| nested structures (trees, folders, JSON) | recursion | a loop with complex manual state |
| subproblems repeat (Fibonacci numbers) | recursion with memoization ([module 11](../11-dynamic-programming/basics.en.md)) | naive recursion (exponential) |
| the depth may be thousands and more | a loop with an explicit stack | recursion (`RecursionError`) |
| search in sorted data | binary search, `bisect` | a linear scan |
| data is not sorted | sorting or a hash table ([module 03](../03-stacks-queues-hash-tables/basics.en.md)) | binary search (gives a wrong answer) |

Comparison with analogues: Recursion and a loop are equivalent in power: any recursion can be replaced by a loop with an explicit stack. Recursion is shorter for trees and for splitting problems ([module 05](../05-sorting/basics.en.md), [module 06](../06-trees/basics.en.md)) and a loop is more reliable on depth and usually faster in Python which has no tail-call optimization. Binary search needs sorted data and index access unlike a hash table. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why does `depth_recursive(nested(5000))` fail while `depth_iterative` does not?
2. What does `bisect_left([100, 250, 250, 400], 250)` return and what does `bisect_right`?
3. What happens to binary search if the data is not sorted?

<details>
<summary>Answers</summary>

1. Each recursive call takes a frame in the call stack and the default limit is 1000; the iterative version keeps state in a list on the heap.
2. `bisect_left` gives 1 (the position of the first `250`), `bisect_right` gives 3 (the position after the last `250`).
3. The decision to "discard a half" relies on order: on unordered data the needed part can be discarded and a wrong answer returned without an error.

</details>

## Beginner mistakes

- ❌ No base case, or the step does not shrink the problem → ✅ check both.
- ❌ A forgotten `return` before the recursive call → ✅ the function returns `None`.
- ❌ `lo = mid` instead of `mid + 1` → ✅ with `hi = lo + 1` the loop never ends.

## Summary

- Recursion solves a problem through the same but smaller one; a base case and movement toward it are mandatory.
- Each call takes a stack frame; the depth is limited (1000 by default in Python).
- Any recursion can be replaced by a loop with an explicit stack.
- Binary search halves sorted data: `O(log n)`; boundaries must be set carefully (`[lo, hi)`).
- `bisect_left` and `bisect_right` are a ready binary search by insertion position.

**Next:** how to order data and why sorting is the basis of binary search — in [module 05](../05-sorting/basics.en.md).

## Related materials

- [Python functions](../../../python/modules/03-control-flow-and-functions/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Defining Functions](https://docs.python.org/3/tutorial/controlflow.html#defining-functions)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
