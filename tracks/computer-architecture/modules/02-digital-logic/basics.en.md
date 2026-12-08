---
title: "Digital logic: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Digital logic: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [binary numbers](../01-data-representation/basics.en.md) · **Time:** ~1 h

## Why it matters

This is the lowest abstraction level a programmer can still comfortably follow: transistors form gates, gates form everything else.

## Gates

All basic operations can be expressed through NAND (not-AND).

```python
def NAND(a, b): return 1 - (a & b)
def NOT(a):     return NAND(a, a)
def AND(a, b):  return NOT(NAND(a, b))
def OR(a, b):   return NAND(NOT(a), NOT(b))
def XOR(a, b):  return AND(OR(a, b), NAND(a, b))

print("a b AND OR XOR")
for a in (0, 1):
    for b in (0, 1):
        print(a, b, AND(a, b), " ", OR(a, b), "", XOR(a, b))
```

```text
a b AND OR XOR
0 0 0   0  0
0 1 0   1  1
1 0 0   1  1
1 1 1   1  0
```

## The adder

A full adder sums two bits and a carry. A chain of eight adds bytes; the carry out of the top bit is the carry flag.

```python
def full_adder(a, b, carry):
    s = a ^ b ^ carry
    carry_out = (a & b) | (carry & (a ^ b))
    return s, carry_out

def ripple_add(x, y, width=8):
    carry, result = 0, 0
    for i in range(width):                     # carry ripples from bit to bit
        s, carry = full_adder(x >> i & 1, y >> i & 1, carry)
        result |= s << i
    return result, carry

print(ripple_add(100, 55))
print(ripple_add(200, 100))
```

```text
(155, 0)
(44, 1)
```

## Beginner mistakes

- ❌ Confusing XOR with OR → ✅ XOR is false when both inputs are true.
- ❌ Forgetting the carry input → ✅ without it only the lowest bit adds up.
- ❌ Assuming circuits act instantly → ✅ each gate has a delay.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [CPU and instructions](../../overview.en.md)

## Sources

- [Nand2Tetris: Course](https://www.nand2tetris.org/course)
- [Python: Binary bitwise operations](https://docs.python.org/3/reference/expressions.html#binary-bitwise-operations)
