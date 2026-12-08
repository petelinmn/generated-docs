---
title: "Quiz: graphs and traversals"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: graphs and traversals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which structure does BFS need?

- A) a stack
- B) a queue
- C) a heap

<details><summary>Answer</summary>

**B.** A queue keeps the layer order. A stack gives depth-first order, a heap is for weights.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Memory of an adjacency list?

- A) `O(V²)`
- B) `O(V + E)`
- C) `O(V)`

<details><summary>Answer</summary>

**B.** Vertices and edges are stored. `O(V²)` is a matrix, `O(V)` cannot hold the edges.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
g = {1: [2, 3], 2: [4], 3: [4], 4: []}
stack, seen = [1], []
while stack:
    v = stack.pop()
    if v not in seen:
        seen.append(v)
        stack.extend(g[v])
print(seen)
```

<details><summary>Answer</summary>

```text
[1, 3, 4, 2]
```

The stack takes the last added neighbour first.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 When is there no topological order?

<details><summary>Answer</summary>

When the directed graph has a cycle.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Select what a traversal solves in `O(V + E)`

- [ ] A) connected components
- [ ] B) shortest paths with arbitrary weights
- [ ] C) bipartiteness test

<details><summary>Answer</summary>

**A, C.** Arbitrary weights need other algorithms with higher complexity.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: BFS marks a vertex visited after dequeuing it

<details><summary>Answer</summary>

One vertex is enqueued many times; on a dense graph memory and time grow quadratically. Mark when enqueuing.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What do the dictionary values mean in `TopologicalSorter`?

<details><summary>Answer</summary>

Predecessors — what must come before the key.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you know a graph is not bipartite?

<details><summary>Answer</summary>

It has an odd cycle: two-colouring hits a conflict.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is a strongly connected component?

<details><summary>Answer</summary>

A maximal set of vertices of a directed graph reachable from each other.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How do you find all packages affected by a change in one library?

<details><summary>Key points of a good answer</summary>

- Build the dependency graph and reverse the edges.
- BFS or DFS from the changed library.
- Rebuild order is topological.
- Report cycles.

→ [Expert](expert.en.md)

</details>
