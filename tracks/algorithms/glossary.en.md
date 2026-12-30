---
title: "Glossary: Algorithms and data structures"
lang: en
track: algorithms
kind: track
doc: glossary
slug: algorithms
tags: [algorithms, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Algorithms and data structures

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Algorithm

<!-- match: ~algorithm, ~algorithms -->

A finite sequence of steps that solves a problem for any input of an allowed class. [More](modules/01-complexity-analysis/basics.en.md)

## Asymptotic complexity

<!-- match: big-o, big o, asymptotic complexity -->

How an algorithm's time or memory grows as input n grows; constants and lower-order terms are dropped. [More](modules/01-complexity-analysis/basics.en.md)

## Amortized cost

<!-- match: amortized -->

The average cost of an operation over a long sequence: rare expensive operations are spread over cheap ones. [More](modules/01-complexity-analysis/basics.en.md)

## Invariant

<!-- match: invariant, invariants -->

A condition that holds at every step of an algorithm; correctness proofs are built on it. [More](modules/01-complexity-analysis/basics.en.md)

## Linked list

<!-- match: linked list, linked lists -->

A chain of nodes linked to the next (and previous): insertion is fast, indexed access is slow. [More](modules/02-arrays-and-linked-lists/basics.en.md)

## Stack

<!-- match: ~stack, ~stacks -->

A last-in, first-out (LIFO) structure. [More](modules/03-stacks-queues-hash-tables/basics.en.md)

## Queue

<!-- match: ~queue, ~queues -->

A first-in, first-out (FIFO) structure. [More](modules/03-stacks-queues-hash-tables/basics.en.md)

## Hash table

<!-- match: hash table, hash tables, hash map -->

A key → value structure where a hash function gives the position; operations take O(1) on average. [More](modules/03-stacks-queues-hash-tables/basics.en.md)

## Collision

<!-- match: collision, collisions -->

Two different keys with the same hash; resolved by chaining or open addressing. [More](modules/03-stacks-queues-hash-tables/basics.en.md)

## Recursion

<!-- match: recursion, recursive -->

A function calls itself on a smaller problem; a base case is required. [More](modules/04-recursion-and-binary-search/basics.en.md)

## Binary search

<!-- match: binary search -->

Searching sorted data by halving the range: O(log n). [More](modules/04-recursion-and-binary-search/basics.en.md)

## Stable sort

<!-- match: stable sort, stable sorting, stability -->

Equal elements keep their original order. [More](modules/05-sorting/basics.en.md)

## Quicksort

<!-- match: quicksort, quick sort -->

Partition around a pivot and recursively sort the parts; O(n log n) on average. [More](modules/05-sorting/basics.en.md)

## Merge sort

<!-- match: merge sort -->

Splits the array, sorts and merges; always O(n log n), stable, needs O(n) memory. [More](modules/05-sorting/basics.en.md)

## Binary search tree

<!-- match: binary search tree, bst -->

A tree where the left subtree is smaller than the node and the right larger; search is O(h), h being the height. [More](modules/06-trees/basics.en.md)

## Balanced tree

<!-- match: balanced tree, avl, red-black tree -->

A tree that keeps its height O(log n) with rotations (AVL, red-black). [More](modules/06-trees/basics.en.md)

## Tree traversal

<!-- match: tree traversal, in-order, pre-order, post-order -->

The order of visiting nodes: pre-, in-, post-order or level by level. [More](modules/06-trees/basics.en.md)

## Heap

<!-- match: ~heap, ~heaps -->

A tree where a parent is no greater (or no less) than its children; gives the minimum in O(1) and insertion in O(log n). [More](modules/07-heaps-and-priority-queues/basics.en.md)

## Priority queue

<!-- match: priority queue, priority queues -->

A structure that always yields the highest-priority element; usually built on a heap. [More](modules/07-heaps-and-priority-queues/basics.en.md)

## Graph

<!-- match: ~graph, ~graphs -->

A set of vertices and edges between them; may be directed and weighted. [More](modules/08-graphs/basics.en.md)

## BFS

<!-- match: bfs, breadth-first search -->

Graph traversal layer by layer from the start vertex; finds the shortest path by edge count. [More](modules/08-graphs/basics.en.md)

## DFS

<!-- match: dfs, depth-first search -->

Graph traversal that goes as deep as possible before backing up; the basis of cycle detection and topological sort. [More](modules/08-graphs/basics.en.md)

## Topological sort

<!-- match: topological sort, topological order -->

Ordering the vertices of a directed acyclic graph so that all edges go left to right. [More](modules/08-graphs/basics.en.md)

## Dijkstra

<!-- match: dijkstra -->

Shortest paths from one vertex with non-negative weights; with a heap it is O((V+E) log V). [More](modules/09-shortest-paths-and-mst/basics.en.md)

## Bellman-Ford

<!-- match: bellman-ford -->

Shortest paths with negative weights; detects negative cycles. [More](modules/09-shortest-paths-and-mst/basics.en.md)

## Minimum spanning tree

<!-- match: minimum spanning tree, mst, spanning tree -->

A tree connecting all vertices with the minimum total edge weight (Kruskal, Prim). [More](modules/09-shortest-paths-and-mst/basics.en.md)

## Union-Find

<!-- match: union-find, dsu, disjoint set union -->

A structure with "find" and "union" operations; nearly O(1) with path compression. [More](modules/09-shortest-paths-and-mst/basics.en.md)

## Greedy algorithm

<!-- match: greedy algorithm, greedy algorithms, greedy -->

At each step the locally best option is chosen; correct only when the greedy-choice property holds. [More](modules/10-greedy/basics.en.md)

## Dynamic programming

<!-- match: dynamic programming, =DP -->

Solving a problem through overlapping subproblems with memoised results. [More](modules/11-dynamic-programming/basics.en.md)

## Memoization

<!-- match: memoization, memoisation -->

Remembering function results so they are not computed again. [More](modules/11-dynamic-programming/basics.en.md)

## Backtracking

<!-- match: backtracking -->

Building a solution step by step and undoing a step once a branch can no longer be valid. [More](modules/12-backtracking/basics.en.md)

## Prefix function

<!-- match: prefix function, kmp -->

For each position, the length of the longest proper prefix equal to a suffix; the basis of KMP. [More](modules/13-string-algorithms/basics.en.md)

## Prefix sums

<!-- match: prefix sum, prefix sums -->

An array of running totals: a range sum is a difference of two elements, O(1). [More](modules/14-range-queries/basics.en.md)

## Segment tree

<!-- match: segment tree, segment trees -->

A tree that answers range queries and element updates in O(log n). [More](modules/14-range-queries/basics.en.md)

## Fenwick tree

<!-- match: fenwick tree, binary indexed tree -->

A compact structure for prefix sums with updates in O(log n). [More](modules/14-range-queries/basics.en.md)

## Bloom filter

<!-- match: bloom filter, bloom filters -->

A probabilistic structure: "definitely not" or "possibly yes"; no false negatives. [More](modules/15-probabilistic-structures/basics.en.md)

## Maximum flow

<!-- match: max flow, maximum flow, ford-fulkerson -->

The largest volume that can be sent through a network with edge capacity limits. [More](modules/16-flows-and-matching/basics.en.md)

## Matching

<!-- match: bipartite matching -->

A set of edges with no shared vertices; maximum matching in a bipartite graph reduces to a flow. [More](modules/16-flows-and-matching/basics.en.md)

## Sliding window

<!-- match: sliding window -->

A segment whose bounds only move forward while its state is updated on the way. [More](modules/04a-two-pointers/basics.en.md)

## Bit mask

<!-- match: bit mask, bitmask -->

A number whose bits encode a set of attributes or a subset. [More](modules/04b-bit-manipulation/basics.en.md)
