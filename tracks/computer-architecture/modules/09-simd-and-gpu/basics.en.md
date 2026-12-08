---
title: "SIMD and GPU: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# SIMD and GPU: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## Why it matters

Most computation on images, signals and matrices is one operation over many numbers.

## Lanes

A 128-bit register holds four 32-bit numbers; one instruction adds all four pairs. Below is a model counting instructions.

```python
def simd_add(a, b, width=4):
    result, instructions = [], 0
    for i in range(0, len(a), width):
        result += [x + y for x, y in zip(a[i:i + width], b[i:i + width])]   # one instruction, many lanes
        instructions += 1
    return result, instructions

a, b = list(range(8)), [10] * 8
print(simd_add(a, b, 1)[1], simd_add(a, b, 4)[1], simd_add(a, b, 4)[0])
```

```text
8 2 [10, 11, 12, 13, 14, 15, 16, 17]
```

## The loop tail

The remainder not divisible by the width is handled separately.

```python
def plan(n, width):
    return {"vector_iterations": n // width, "scalar_tail": n % width}

print(plan(1003, 8))
```

```text
{'vector_iterations': 125, 'scalar_tail': 3}
```

## SIMD in an ordinary register

Several bytes in one integer can also be added in parallel if carries are kept inside borders.

```python
def add_bytes(x, y):
    low = 0x7F7F7F7F
    high = 0x80808080
    return ((x & low) + (y & low)) ^ ((x ^ y) & high)       # carries do not cross byte borders

print(hex(add_bytes(0x01FF1020, 0x01010101)))
```

```text
0x2001121
```

## Beginner mistakes

- ❌ Expecting a speedup equal to the width → ✅ memory, the tail and other code intervene.
- ❌ Forgetting the array remainder → ✅ a scalar loop or a mask.
- ❌ Thinking a plain Python loop gets vectorized → ✅ libraries such as NumPy are needed.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Bit operations](../01-data-representation/overview.en.md)

## Sources

- [NumPy: CPU/SIMD Optimizations](https://numpy.org/doc/stable/reference/simd/index.html)
- [.NET: Use SIMD-accelerated types](https://learn.microsoft.com/en-us/dotnet/standard/simd)
