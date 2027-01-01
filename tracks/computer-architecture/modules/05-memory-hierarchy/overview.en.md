---
title: "Memory hierarchy and caches"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 05-memory-hierarchy
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Memory hierarchy and caches

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Memory forms a ladder: registers, L1–L3 caches, main memory, storage. The lower, the larger and slower. Caching works because programs tend to touch recently used and neighbouring data. So traversal order can change speed several times over with the same number of operations.

## Key ideas

- Temporal and spatial locality.
- Memory moves in whole cache lines, usually 64 bytes.
- Associativity limits where a line may live.
- Misses are compulsory, capacity or conflict.
- Average latency depends on the miss rate.
- False sharing slows multithreaded code.

## Minimal example

A 1024-byte cache with 64-byte lines, sequential 4-byte reads:

| Accesses | Addresses | Line | Result |
|---|---|---|---|
| 1 | 0 | 0 | miss: the whole 64-byte line is loaded |
| 2–16 | 4–60 | 0 | 15 hits |
| 17 | 64 | 1 | miss |
| 18–32 | 68–124 | 1 | 15 hits |
| 1024 in total | 0–4092 | 64 lines | 64 misses, hit rate 93.8% |

## When to use and when not

- ✅ Hot loops over large data: matrices, analytics, games.
- ✅ Explaining why equal O(n) code performs differently.
- ❌ Do not tune data layout without a profile.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the hierarchy, locality, a cache model |
| [2. Advanced](advanced.en.md) | associativity, misses, blocking |
| [3. Expert](expert.en.md) | false sharing, data layout, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 05-memory-hierarchy level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 05-memory-hierarchy level 6` |

## Related materials

- Prerequisites: [03 · CPU](../03-cpu-and-instructions/overview.en.md)
- Next: [06 · Pipelining and branch prediction](../06-pipelining/overview.en.md)
- Data structures: [arrays and lists](../../../algorithms/modules/02-arrays-and-linked-lists/overview.en.md)
- [10 · How an array is built (NumPy)](../../../numpy/modules/10-memory-model/overview.en.md)
- [10 · SIMD and performance (Rust systems)](../../../rust-systems/modules/10-simd-and-performance/overview.en.md)
