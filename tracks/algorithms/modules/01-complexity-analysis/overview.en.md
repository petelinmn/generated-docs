---
title: "Complexity analysis"
lang: en
track: algorithms
kind: module
doc: overview
slug: 01-complexity-analysis
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, algorithms, complexity, big-o, amortized-analysis]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Complexity analysis

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Complexity analysis answers how an algorithm's time and memory grow as the input grows. Instead of seconds, which depend on the machine, you count elementary steps and describe their order of growth: `O(1)`, `O(log n)`, `O(n)`, `O(n log n)`, `O(n²)`. This lets you compare solutions before running them.

## Key ideas

- The order of growth matters, not the exact step count: constants and lower-order terms are dropped.
- `O` is an upper bound, `Ω` a lower bound, `Θ` the exact order.
- Best, average and worst case are different functions; any of the three bounds can be given for each.
- Nested loops usually multiply and consecutive ones add, but check how many times the body really runs.
- An amortized bound is the average cost of an operation over a long series: `append` to a dynamic array costs `O(1)`.
- Memory is counted the same way, including the call stack.
- The hidden cost of library operations (`in` on a list, slicing, concatenation) is part of the complexity.

## Minimal example

```python
def has_duplicate(items):
    seen = set()
    for x in items:          # n iterations
        if x in seen:        # O(1) on average for a set
            return True
        seen.add(x)
    return False

print(has_duplicate([3, 1, 4, 1]))
```

```text
True
```

Time is `O(n)` on average, extra memory `O(n)`. A solution with two nested loops would need no memory but spend `O(n²)` time.

## When to use and when not

- ✅ Choosing a data structure and an algorithm, investigating slow code, interviews.
- ✅ Estimating whether a solution survives 100 times more data.
- ❌ Comparing two solutions of the same order: you need measurements.
- ❌ Small data, where constants matter more than the order of growth.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | counting steps, big O, main classes, rules for loops |
| [2. Advanced](advanced.en.md) | O, Ω, Θ, cases, amortized analysis, memory, hidden costs |
| [3. Expert](expert.en.md) | definitions, recurrences, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 01-complexity-analysis level 5` |
| 6. Tests | not generated yet — `/learn algorithms 01-complexity-analysis level 6` |

## Related materials

- Prerequisites: [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [02 · Arrays and linked lists](../02-arrays-and-linked-lists/overview.en.md)
- Measuring in practice: [Python performance](../../../python/modules/18-performance/overview.en.md), [C# performance](../../../csharp/modules/19-performance/overview.en.md)
- Collections in C#: [06 · Collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- Complexity classes and NP-completeness: [theory of computation · 09](../../../theory-of-computation/modules/09-complexity-classes/overview.en.md)
