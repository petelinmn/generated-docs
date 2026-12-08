---
title: "SIMD and GPU"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 09-simd-and-gpu
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# SIMD and GPU

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

SIMD applies one instruction to several elements at once, and a GPU takes the idea to thousands of threads. The gain is large where the same thing is done to an array without complex dependencies. The price is demands on data layout, branching and transfers between CPU and GPU.

## Key ideas

- Data parallelism: one operation, many elements.
- Register width determines the number of lanes.
- Branches become masks.
- A GPU runs threads in groups on one instruction.
- Data transfer can eat the entire gain.
- Dependencies between elements prevent vectorization.

## Minimal example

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

## When to use and when not

- ✅ Image and audio processing, linear algebra, ML.
- ✅ Simple operations over large arrays.
- ❌ Small tasks, branchy logic, pointer chasing.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | lanes, width, loop tail |
| [2. Advanced](advanced.en.md) | masks, the GPU model, transfer cost |
| [3. Expert](expert.en.md) | instruction sets, reductions, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 09-simd-and-gpu level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 09-simd-and-gpu level 6` |

## Related materials

- Prerequisites: [05 · Caches](../05-memory-hierarchy/overview.en.md), [06 · Pipelining](../06-pipelining/overview.en.md)
- Next: [10 · Performance measurement and hardware vulnerabilities](../10-performance-and-security/overview.en.md)
- Application: [LLM](../../../llm/overview.en.md)
