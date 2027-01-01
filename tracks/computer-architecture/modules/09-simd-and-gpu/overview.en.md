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
updated: 2026-12-28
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

Adding two arrays of 8 elements: `a` = 0…7, `b` is eight tens.

| Lanes | Add instructions | What one instruction adds |
|---|---|---|
| 1 | 8 | one pair |
| 4 | 2 | four pairs: (0, 10), (1, 10), (2, 10), (3, 10) |

The result is the same in both cases: 10, 11, …, 17.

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
- [10 · SIMD and performance (Rust systems)](../../../rust-systems/modules/10-simd-and-performance/overview.en.md)
