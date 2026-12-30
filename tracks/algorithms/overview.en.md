---
title: "Algorithms and data structures"
lang: en
track: algorithms
kind: track
doc: overview
slug: algorithms
tags: [computer-science, algorithms, data-structures, complexity]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-29
---

# Algorithms and data structures

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An algorithm is a precise sequence of steps that solves a problem, and a data structure is a way to store data so that the operations you need are fast. This track teaches you to estimate the cost of a solution before writing it and to choose a structure for the task. Examples are written in Python: it is close to pseudocode and does not distract from the idea.

**Prerequisites:** the basics of any language; the examples read easily after [Python basics](../python/overview.en.md).

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Language of the examples | Python 3.12+ |
| Project manager | [uv](https://docs.astral.sh/uv/) |
| Module code | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Run all module tests | `uv run pytest` inside `code/` |
| Run one example | `uv run python examples/ex01_name.py` |

## Roadmap

Default module detail level: **4** (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Complexity analysis](modules/01-complexity-analysis/overview.en.md) — O, Ω, Θ, worst and average case, amortized analysis, space
- [02 · Arrays and linked lists](modules/02-arrays-and-linked-lists/overview.en.md) — dynamic array, singly and doubly linked lists, memory locality, two pointers
- [03 · Stacks, queues and hash tables](modules/03-stacks-queues-hash-tables/overview.en.md) — LIFO and FIFO, deque, monotonic stack, hash functions, collisions, resizing
- [04 · Recursion and binary search](modules/04-recursion-and-binary-search/overview.en.md) — call stack, divide and conquer, master theorem, binary search on the answer
- [04a · Two pointers and sliding window](modules/04a-two-pointers/overview.en.md) — converging pointers, windows, prefix sums, monotonic deque
- [04b · Bit manipulation](modules/04b-bit-manipulation/overview.en.md) — flags, XOR, enumerating subsets, DP over masks
- [05 · Sorting](modules/05-sorting/overview.en.md) — insertion, merge, quick, heap, counting, radix, stability, Timsort

### Part 2. Advanced topics

- [06 · Search trees](modules/06-trees/overview.en.md) — traversals, BST, balancing, AVL, red-black trees, B-trees
- [07 · Heaps and priority queues](modules/07-heaps-and-priority-queues/overview.en.md) — binary heap, heapify, top-k, running median
- [08 · Graphs and traversals](modules/08-graphs/overview.en.md) — representations, BFS, DFS, connected components, topological sort
- [09 · Shortest paths and spanning trees](modules/09-shortest-paths-and-mst/overview.en.md) — Dijkstra, Bellman-Ford, Floyd-Warshall, A*, Kruskal, Prim, union-find
- [10 · Greedy algorithms](modules/10-greedy/overview.en.md) — interval scheduling, Huffman codes, when greed fails
- [11 · Dynamic programming](modules/11-dynamic-programming/overview.en.md) — memoization and tabulation, knapsack, LCS, edit distance
- [12 · Backtracking](modules/12-backtracking/overview.en.md) — permutations, subsets, pruning, branch and bound

### Part 3. Expert topics

- [13 · String algorithms](modules/13-string-algorithms/overview.en.md) — prefix function, KMP, Rabin-Karp, Z-function, suffix array
- [14 · Range queries and tries](modules/14-range-queries/overview.en.md) — segment tree, Fenwick tree, sparse table, trie
- [15 · Probabilistic structures and randomization](modules/15-probabilistic-structures/overview.en.md) — Bloom filter, Count-Min, HyperLogLog, skip list, reservoir sampling
- [16 · Flows and matching](modules/16-flows-and-matching/overview.en.md) — max flow, min cut, bipartite matching

## Related tracks

- [Python](../python/overview.en.md) — the language of the examples and built-in data structures
- [Theory of computation](../theory-of-computation/overview.en.md) — proofs, graphs and the limits of efficient algorithms
- [C# / .NET](../csharp/overview.en.md) — .NET collections are built on the same structures
- [Database internals](../databases-internals/overview.en.md) — pages, WAL, MVCC, replication and sharding from the inside
- [Testing](../testing/overview.en.md)
- [Unity](../unity/overview.en.md)

## Sources

- [Python: Time Complexity](https://docs.python.org/3/builtins/time-complexity.html)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [MIT 6.006 Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
