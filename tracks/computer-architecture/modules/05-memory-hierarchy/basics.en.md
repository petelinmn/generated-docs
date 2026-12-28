---
title: "Memory hierarchy and caches: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Memory hierarchy and caches: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 04](../04-assembly-and-calls/basics.en.md) instructions and the stack read data from memory as if it were instant. This module explains why it is not: memory is built in levels, and the speed of a program depends on the order of data accesses. By the end of the module the reader can:

- name the memory levels and the order of their latencies;
- explain how a cache stores data: lines, sets, associativity;
- choose a traversal order for which the cache works for the program;
- estimate the average access time from the miss rate.

## The model: a desk, a cabinet and a warehouse

A **cache** is a small fast memory between the processor and main memory: it keeps copies of recently used data. The analogy: the needed papers lie on the desk (registers and L1), the rest of the working ones are in the cabinet nearby (L2, L3), and everything is in a warehouse in another building (main memory). Walking to the warehouse takes two orders of magnitude longer than taking from the desk, so it matters that the needed item is on the desk. Two properties of programs make this possible. **Temporal locality**: recently used data is soon needed again. **Spatial locality**: next to used data its neighbours are needed. So memory is copied into the cache not in bytes but in **lines** (cache lines) — blocks of 64 bytes. A read without a match in the cache is a **miss**, with a match — a **hit**. The cache is divided into **sets**: the line address determines the set, and in it the line can take one of several places — **ways**; if there are no free places, the least recently used line is evicted (LRU).

```mermaid
flowchart LR
  R["registers<br/>fractions of ns"] --> L1["L1<br/>~1 ns"] --> L2["L2<br/>a few ns"] --> L3["L3<br/>tens of ns"] --> M["main memory<br/>~100 ns"] --> S["SSD<br/>tens–hundreds of µs"]
```

## Why it matters

A processor can execute hundreds of instructions in the time of one main memory access.

| Level | Latency order |
|---|---|
| register | fraction of a ns |
| L1 | ~1 ns |
| L2 | a few ns |
| L3 | tens of ns |
| main memory | ~100 ns |
| SSD | tens to hundreds of µs |

These are rough guides, not figures for a specific machine.

## A cache model

Reading 4 bytes at a time sequentially, a miss happens once per line: the other 15 reads hit.

A 1024-byte cache with 64-byte lines, sequential 4-byte reads:

| Accesses | Addresses | Line | Result |
|---|---|---|---|
| 1 | 0 | 0 | miss: the whole 64-byte line is loaded |
| 2–16 | 4–60 | 0 | 15 hits |
| 17 | 64 | 1 | miss |
| 18–32 | 68–124 | 1 | 15 hits |
| 1024 in total | 0–4092 | 64 lines | 64 misses, hit rate 93.8% |

## Traversal order

The matrix is stored row by row. Column traversal jumps a whole row each time and wastes the neighbours.

A 128 × 128 matrix of 4-byte numbers, a 4096-byte cache (64 lines of 64 bytes), 16,384 accesses in total:

| Traversal | Stride between neighbouring accesses | Misses | Why |
|---|---|---|---|
| by rows | 4 bytes | 1024 | one miss per 16 elements |
| by columns | 512 bytes, a whole row | 16,384 | every access hits a new line; it is evicted before it is needed again: a column spans 128 lines, the cache holds 64 |

## Average access time

Average memory access time (AMAT) = hit time + miss rate × miss penalty. With a 1 ns hit and a 100 ns penalty:

| Miss rate | Calculation | AMAT |
|---|---|---|
| 1% | 1 + 0.01 × 100 | 2 ns |
| 5% | 1 + 0.05 × 100 | 6 ns |
| 20% | 1 + 0.20 × 100 | 21 ns |

## Beginner mistakes

- ❌ Treating all memory accesses as equal → ✅ they differ by two orders of magnitude.
- ❌ Traversing a row-major matrix by columns → ✅ by rows.
- ❌ Benchmarking on tiny data → ✅ it fits entirely in cache.

## A scenario: an associative cache and a matrix traversal

A 4 KiB cache: 64-byte line, 4 ways per set, least-recently-used eviction (LRU). A 128 × 128 matrix of 4-byte numbers is traversed by rows and by columns; separately a conflict of eight addresses that fall into one set is tested; at the end the average access time is computed with a hit time of 1 ns and a miss penalty of 100 ns.

| Workload | Hits | Misses | AMAT with a 1 ns hit and a 100 ns penalty |
|---|---|---|---|
| traversal by rows | 15,360 | 1024 | 7.2 ns |
| traversal by columns | 0 | 16,384 | 101 ns |
| 8 addresses of one set in a cycle, 100 times, 4-way cache | 0 | 800 | — |
| the same, 8-way cache of 8192 bytes | 792 | 8 | — |

The conflicting addresses are 16 × 64 = 1024 bytes apart, so they all fall into one set.

### Walkthrough

- Row traversal: 1024 misses per 16384 reads. A line holds 16 four-byte numbers, so a miss happens once per 16 reads (1024 × 16 = 16384) and the other 15 are served from the already loaded line: this is spatial locality at work.
- Column traversal: 0 hits. Neighbouring elements of a column are 512 bytes apart, each read needs a new line, and by the time the traversal would return to the row neighbour, its line has been evicted: the 128 lines of a column do not fit into 16 sets of 4 lines.
- Eight addresses with the stride “number of sets × line size” fall into one set. In a 4-way cache they evict each other in a circle: 0 hits out of 800, although there are only 8 lines (512 bytes) — a small part of a 4 KiB cache. These are conflict misses. In an 8-way cache the same addresses fit: 792 hits and 8 misses.
- The average memory access time `AMAT = hit time + miss rate × penalty` is 7.2 ns for the row traversal and 101.0 ns for the column one: a 14-fold difference with the same data and the same number of operations.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| processing big arrays | sequential traversal, dense structures | jumping around memory, pointers to scattered objects |
| matrices and tables | traversal in storage order | traversal against storage order |
| speeding up computation | fit the working set into the cache, blocked processing | optimising tiny data that fits into the cache anyway |
| finding a bottleneck | cache-miss counters (perf) | guessing from source code |
| multithreaded code | separate data for threads | a shared line for independent variables |

Comparison with analogues: The cache effect is visible in any language: an array in [Python](../../../python/overview.en.md) holds references to objects, so traversing a list is less cache-friendly than an array of numbers in [Rust](../../../rust/overview.en.md) or [Go](../../../golang/overview.en.md). The same principle of “keep the needed close” is applied in the operating system (page cache, [virtual memory](../../../operating-systems/modules/07-virtual-memory/basics.en.md)), in databases (buffer pool) and in [system-level caching](../../../system-design/overview.en.md). The only difference is that the processor cache is managed by hardware and the others by programs. The asymptotic analysis in the [complexity module](../../../algorithms/modules/01-complexity-analysis/overview.en.md) counts operations but ignores the cache: two algorithms of equal complexity can differ in time by an order of magnitude.

## Try it yourself

1. Grow the cache of the scenario to 16 KiB. What changes in the column traversal of the matrix?
2. Reduce `N` to 16. Do both traversals now work the same?
3. Set the miss penalty to 200 ns instead of 100. How does the AMAT of the row traversal change?

<details>
<summary>Answers</summary>

1. The column traversal still gives 0 hits (16384 misses) and the row one 1024 misses. In the 16 KiB cache there are 64 sets, but the 512-byte stride lands in only 8 of them: 8 sets × 4 ways = 32 places for the 128 lines of a column. A bigger cache does not help while the addresses compete for the same sets.
2. A 16 × 16 matrix of 4-byte numbers takes 1 KiB and fits entirely into the 4 KiB cache: after the first load every access hits and the traversal order does not matter. That is why measuring locality on tiny data is meaningless.
3. The miss rate of the row traversal stays 1024 / 16384 = 6.25 %. AMAT = 1 + 0.0625 × 200 = 13.5 ns against 7.2 ns: the growth is linear in the penalty, which is why misses are especially expensive at slow levels (SSD).

</details>

## Summary

- Memory is built in levels: the faster the level, the smaller it is; the gap between the cache and main memory is about two orders of magnitude.
- The cache works in 64-byte lines: reading one byte loads its neighbours.
- Locality is a property of the program: temporal (reuse) and spatial (neighbouring data).
- The cache is divided into sets and ways; addresses with the same set can evict each other (conflict misses).
- The traversal order changes the time several-fold on the same data: a matrix is traversed in storage order.
- The average access time is `AMAT = hit time + miss rate × penalty`.

**Next:** how the processor executes instructions as a pipeline without waiting for the previous one to finish is in [module 06](../06-pipelining/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../../../algorithms/modules/01-complexity-analysis/overview.en.md)

## Sources

- [Python: collections.OrderedDict](https://docs.python.org/3/library/collections.html#collections.OrderedDict)
- [Linux kernel: CPU cache and TLB flushing](https://docs.kernel.org/core-api/cachetlb.html)
