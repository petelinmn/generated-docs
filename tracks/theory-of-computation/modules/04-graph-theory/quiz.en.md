---
title: "Quiz: graph theory"
lang: en
track: theory-of-computation
kind: module
doc: quiz
slug: 04-graph-theory
part: 1
tags: [graph-theory, euler-path, tree, graph-coloring, planar-graph]
status: draft
updated: 2026-12-09
---

# Quiz: graph theory

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. The marks: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the sum of vertex degrees of a graph with 7 edges?

- A) 7
- B) 14
- C) 49
- D) Depends on the number of vertices

<details><summary>Answer</summary>

**B.** Each edge contributes 2 (one per end): `2·7 = 14`.
→ [Basic theory](basics.en.md#the-handshake-lemma)

</details>

## 2. 🟢 Can a graph with vertex degrees 3, 3, 3 exist?

- A) Yes, a triangle
- B) Yes, a star
- C) No: the sum of degrees is odd
- D) No: there are too few vertices

<details><summary>Answer</summary>

**C.** The sum 9 is odd, but it must equal `2·|E|`. A triangle gives degrees 2, 2, 2.
→ [Basic theory](basics.en.md#the-handshake-lemma)

</details>

## 3. 🟢 How many edges does a tree on 10 vertices have?

- A) 9
- B) 10
- C) 45
- D) Depends on the tree

<details><summary>Answer</summary>

**A.** `n − 1 = 9` for every tree.
→ [Basic theory](basics.en.md#trees)

</details>

## 4. 🟢 When is an adjacency matrix better than a list?

- A) Always
- B) For dense graphs and an edge check in `O(1)`
- C) For graphs with a million vertices and few edges
- D) Never

<details><summary>Answer</summary>

**B.** `O(V²)` memory is justified when the edges number about `V²`. Option C is a case for an adjacency list.
→ [Basic theory](basics.en.md#representations)

</details>

## 5. 🟢 What does breadth-first search from vertex `s` find in an unweighted graph?

- A) Shortest paths by weight
- B) Distances in number of edges to reachable vertices
- C) An Euler circuit
- D) A minimum spanning tree

<details><summary>Answer</summary>

**B.** BFS goes in waves, so the first path length found is minimal in number of edges.
→ [Basic theory](basics.en.md#breadth-first-search-and-connectivity)

</details>

## 6. 🟡 When does an Euler circuit exist?

- A) The graph is connected and all degrees are even
- B) The graph is connected and has two odd vertices
- C) The graph has no cycles
- D) All vertices have degree 3

<details><summary>Answer</summary>

**A.** Option B gives an Euler path, but not a circuit.
→ [Advanced theory](advanced.en.md#euler-paths)

</details>

## 7. 🟡 Which statement about Hamiltonian cycles is true?

- A) They are checked by vertex degrees
- B) The problem is NP-complete: there is no simple criterion
- C) They coincide with Euler circuits
- D) They exist in every connected graph

<details><summary>Answer</summary>

**B.** An Euler circuit is about edges and is checked by degrees; a Hamiltonian one is about vertices and is hard. A path on three vertices has no Hamiltonian cycle.
→ [Advanced theory](advanced.en.md#hamiltonian-cycles)

</details>

## 8. 🟡 Which graph is not bipartite?

- A) A cycle on 4 vertices
- B) A cycle on 5 vertices
- C) A tree
- D) A cube

<details><summary>Answer</summary>

**B.** Bipartite ⇔ no odd cycles; a pentagon is an odd cycle.
→ [Advanced theory](advanced.en.md#bipartite-graphs)

</details>

## 9. 🟡 How many colors does the complete graph `K₅` need?

- A) 2
- B) 3
- C) 4
- D) 5

<details><summary>Answer</summary>

**D.** All vertices are pairwise adjacent, so all colors are distinct: `χ(Kₙ) = n`.
→ [Advanced theory](advanced.en.md#vertex-coloring)

</details>

## 10. 🟡 How many labeled trees are there on 4 vertices?

- A) 4
- B) 8
- C) 16
- D) 24

<details><summary>Answer</summary>

**C.** Cayley's formula: `4^(4−2) = 16`; brute force gives the same number.
→ [Advanced theory](advanced.en.md#spanning-trees-and-cayleys-formula)

</details>

## 11. 🔴 What does greedy vertex coloring guarantee?

- A) The minimum number of colors
- B) At most `Δ + 1` colors, but not necessarily the minimum
- C) At most 4 colors
- D) Exactly `χ(G)` colors when sorted alphabetically

<details><summary>Answer</summary>

**B.** A vertex sees at most `Δ` neighbors, so a color among `Δ + 1` is free. The vertex order can make the result worse: a bipartite graph got 3 colors.
→ [Expert theory](expert.en.md#reference)

</details>

## 12. 🔴 Why does recursive DFS on a path of 2000 vertices fail in Python?

- A) Python has no recursion
- B) The recursion depth limit is exceeded (1000 by default)
- C) The graph is disconnected
- D) The path forms a cycle

<details><summary>Answer</summary>

**B.** A `RecursionError` is raised. The fix is an iterative traversal with a stack.
→ [Expert theory](expert.en.md#3-recursive-dfs-on-a-long-chain)

</details>
