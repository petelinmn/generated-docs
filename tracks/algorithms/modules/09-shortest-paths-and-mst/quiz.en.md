---
title: "Quiz: shortest paths and spanning trees"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 09-shortest-paths-and-mst
part: 2
tags: [computer-science, graph, dijkstra, shortest-path, minimum-spanning-tree, union-find]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: shortest paths and spanning trees

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does Dijkstra require?

- A) an acyclic graph
- B) non-negative weights
- C) an undirected graph

<details><summary>Answer</summary>

**B.** Cycles and direction are fine, negative weights are not.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the heap hold in Dijkstra?

- A) edges by weight
- B) (distance, vertex) pairs
- C) visited vertices

<details><summary>Answer</summary>

**B.** The closest vertex is extracted. Edges by weight are for Kruskal and Prim.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a minimum spanning tree?

<details><summary>Answer</summary>

A tree connecting all vertices with minimum total weight.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
import heapq

h = [(5, "b"), (2, "c"), (2, "a")]
heapq.heapify(h)
print(heapq.heappop(h))
```

<details><summary>Answer</summary>

```text
(2, 'a')
```

With equal distances the names are compared.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select what Bellman-Ford can do

- [ ] A) handle negative weights
- [ ] B) detect negative cycles
- [ ] C) be faster than Dijkstra on any graph

<details><summary>Answer</summary>

**A, B.** It is slower: `O(V·E)`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens to A* if the heuristic overestimates?

<details><summary>Answer</summary>

It may return a path that is not shortest.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does Kruskal need a disjoint set union?

<details><summary>Answer</summary>

To check quickly whether the edge ends are already in the same component.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which algorithm for all pairs on 200 vertices?

<details><summary>Answer</summary>

Floyd-Warshall: simple code and 8 million operations.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why can you not add a constant to all weights to remove negatives?

<details><summary>Answer</summary>

Paths with more edges receive a bigger surcharge, so the shortest path changes.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you build route search for delivery with traffic?

<details><summary>Key points of a good answer</summary>

- Weights are predicted travel times depending on the hour.
- A* with a straight-line, maximum-speed estimate.
- Map preprocessing.
- Caching frequent queries and recomputing on changes.

→ [Expert](expert.en.md)

</details>
