---
title: "Bit manipulation"
lang: en
track: algorithms
kind: module
doc: overview
slug: 04b-bit-manipulation
part: 1
levels: [1, 2, 3, 4]
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Bit manipulation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An integer is a set of bits, and a processor can work with all of them at once. Bit operations let you store many boolean attributes in one number, enumerate subsets and solve some problems without extra memory.

## Key ideas

- `&`, `|`, `^`, `~`, `<<`, `>>` are intersection, union, difference, inversion, shifts.
- Bit number i is `1 << i`.
- `x & (x - 1)` clears the lowest set bit, `x & -x` isolates it.
- `a ^ a == 0`: paired values cancel out.
- A mask of n bits encodes a subset of n elements.
- Python integers have unlimited length, other languages have a fixed one.

## Minimal example

```python
PAID, SHIPPED = 1 << 0, 1 << 1
status = PAID | SHIPPED
print(bool(status & PAID))  # True
```

## When to use and when not

- ✅ Flags, permissions, compact sets, enumerating subsets for small n.
- ❌ When a `set` or object fields read better.
- ❌ "Optimizations" like `x << 1` instead of multiplication.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | operations, flags, single-bit techniques |
| [2. Advanced](advanced.en.md) | XOR, enumerating subsets, masks in problems |
| [3. Expert](expert.en.md) | negative numbers, precedence, DP over masks |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 04b-bit-manipulation level 5` |
| 6. Tests | not generated yet — `/learn algorithms 04b-bit-manipulation level 6` |

## Related materials

- Prerequisites: [01 · Complexity](../01-complexity-analysis/overview.en.md)
- Next: [12 · Backtracking](../12-backtracking/overview.en.md), [11 · Dynamic programming](../11-dynamic-programming/overview.en.md), [15 · Probabilistic structures](../15-probabilistic-structures/overview.en.md)
- In other tracks: [data representation](../../../computer-architecture/modules/01-data-representation/overview.en.md)
