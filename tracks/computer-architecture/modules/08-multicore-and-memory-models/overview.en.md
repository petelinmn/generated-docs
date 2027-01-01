---
title: "Multicore and memory models"
lang: en
track: computer-architecture
kind: module
doc: overview
slug: 08-multicore-and-memory-models
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Multicore and memory models

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Cores run threads simultaneously and have private caches. A coherence protocol reconciles copies of a line, and the memory model defines the order in which one core's writes become visible to others. Compilers and processors reorder operations, so unsynchronized multithreaded code behaves surprisingly.

## Key ideas

- `x += 1` is three actions, not one.
- Coherence reconciles one line, not the order across addresses.
- Operations may be reordered.
- Atomic instructions and barriers underpin synchronization.
- Locks and events provide visibility guarantees.
- x86 is stricter than ARM: code may work by accident.

## Minimal example

Thread A and thread B take two steps each: read the counter (initially 0), then write what was read plus one.

| Order of steps | Final value |
|---|---|
| `AABB` | 2 |
| `ABAB` | 1 |
| `ABBA` | 1 |
| `BAAB` | 1 |
| `BABA` | 1 |
| `BBAA` | 2 |

## When to use and when not

- ✅ Any code with shared mutable data between threads.
- ✅ Porting from x86 to ARM.
- ❌ Do not write lock-free structures unless truly needed.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | races and locks |
| [2. Advanced](advanced.en.md) | coherence, reordering, CAS |
| [3. Expert](expert.en.md) | memory models, ABA, scaling, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn computer-architecture 08-multicore-and-memory-models level 5` |
| 6. Tests | not generated yet — `/learn computer-architecture 08-multicore-and-memory-models level 6` |

## Related materials

- Prerequisites: [05 · Caches](../05-memory-hierarchy/overview.en.md), [06 · Pipelining](../06-pipelining/overview.en.md)
- Next: [09 · SIMD and GPU](../09-simd-and-gpu/overview.en.md)
- In languages: [Python concurrency](../../../python/modules/15-concurrency/overview.en.md), [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [06 · Atomics (Rust systems)](../../../rust-systems/modules/06-atomics/overview.en.md)
