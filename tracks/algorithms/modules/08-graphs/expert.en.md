---
title: "Graphs and traversals: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Graphs and traversals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A **strongly connected component** of a directed graph is a set of vertices reachable from one another. Tarjan's algorithm finds them in one DFS: for each vertex it stores the entry number and the lowest number reachable from its subtree.

```python
def strongly_connected(graph):
    index, low, stack, on_stack, result = {}, {}, [], set(), []
    def visit(v):
        index[v] = low[v] = len(index)
        stack.append(v)
        on_stack.add(v)
        for w in graph[v]:
            if w not in index:
                visit(w)
                low[v] = min(low[v], low[w])
            elif w in on_stack:
                low[v] = min(low[v], index[w])
        if low[v] == index[v]:                  # v is the root of a component
            group = []
            while True:
                w = stack.pop()
                on_stack.discard(w)
                group.append(w)
                if w == v:
                    break
            result.append(sorted(group))
    for v in graph:
        if v not in index:
            visit(v)
    return result

print(strongly_connected({1: [2], 2: [3], 3: [1, 4], 4: [5], 5: [4]}))
```

```text
[[4, 5], [1, 2, 3]]
```

Tarjan emits components in reverse topological order of the component graph.

## Reference

| Task | Algorithm | Complexity |
|---|---|---|
| unweighted shortest path | BFS | `O(V + E)` |
| weights 0 and 1 | BFS with a deque | `O(V + E)` |
| connected components | BFS or DFS | `O(V + E)` |
| topological order | Kahn or DFS | `O(V + E)` |
| strong components | Tarjan, Kosaraju | `O(V + E)` |
| bridges and articulation points | DFS with `low` | `O(V + E)` |
| Eulerian path | Hierholzer | `O(E)` |

A **bridge** is an edge whose removal splits a component: the child's subtree has no other way up.

```python
def bridges(graph):
    enter, low, found = {}, {}, []
    def visit(v, parent):
        enter[v] = low[v] = len(enter)
        for w in graph[v]:
            if w == parent:
                continue
            if w in enter:
                low[v] = min(low[v], enter[w])
            else:
                visit(w, v)
                low[v] = min(low[v], low[w])
                if low[w] > enter[v]:
                    found.append(tuple(sorted((v, w))))
    for v in graph:
        if v not in enter:
            visit(v, None)
    return found

print(bridges({0: [1, 2], 1: [0, 2], 2: [0, 1, 3], 3: [2, 4], 4: [3]}))
```

```text
[(3, 4), (2, 3)]
```

## Gotchas

### Recursive DFS on a long chain

```python
chain = {i: [i + 1] for i in range(100_000)}
chain[100_000] = []

def depth(node):
    return 1 + max((depth(t) for t in chain[node]), default=0)

try:
    depth(0)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

### When to mark a vertex

```python
from collections import deque

n = 200
graph = {i: [j for j in range(n) if j != i] for i in range(n)}      # complete graph

def enqueued(mark_early):
    seen, queue, total = {0} if mark_early else set(), deque([0]), 1
    while queue:
        node = queue.popleft()
        if not mark_early:
            if node in seen:
                continue
            seen.add(node)
        for t in graph[node]:
            if t not in seen:
                if mark_early:
                    seen.add(t)
                queue.append(t)
                total += 1
    return total

print(enqueued(True), enqueued(False))
```

```text
200 19901
```

Marking at dequeue time lets one vertex enter the queue many times.

### `defaultdict` creates vertices on read

```python
from collections import defaultdict

graph = defaultdict(list)
graph["a"].append("b")
if graph["b"]:                           # merely reading creates a node
    pass
print(sorted(graph))
```

```text
['a', 'b']
```

### Changing the graph during traversal

```python
graph = {1: [2], 2: [], 3: [1]}
try:
    for node in graph:
        graph.setdefault(node * 10, [])
except RuntimeError as error:
    print(error)
```

```text
dictionary changed size during iteration
```

## Trade-offs and alternatives

- **BFS or DFS:** BFS gives shortest paths but holds a whole layer; DFS holds only the path.
- **List or matrix:** a matrix pays off for dense graphs and frequent edge tests.
- **Own code or a library:** for complex analysis there is `networkx`.

## Interview questions

**1. Why does BFS find the shortest path?**

<details><summary>Answer</summary>

Vertices are dequeued in non-decreasing distance order.

</details>

**2. How do you detect a cycle in an undirected graph?**

<details><summary>Answer</summary>

DFS: an edge to a visited vertex that is not the parent; or a disjoint set union.

</details>

**3. What is a DAG?**

<details><summary>Answer</summary>

A directed acyclic graph.

</details>

**4. Can there be several topological orders?**

<details><summary>Answer</summary>

Yes, if there are independent vertices.

</details>

**5. How many edges has a tree of n vertices?**

<details><summary>Answer</summary>

`n − 1`.

</details>

**6. How do you reconstruct the path after BFS?**

<details><summary>Answer</summary>

Store a parent for each vertex and walk back.

</details>

**7. What is DFS complexity on an adjacency matrix?**

<details><summary>Answer</summary>

`O(V²)`.

</details>

**8. What is bidirectional BFS?**

<details><summary>Answer</summary>

Searching from the start and the goal at once; the frontiers are smaller.

</details>

**9. How do you answer reachability for many pairs?**

<details><summary>Answer</summary>

Contract strong components and compute reachability over the DAG, for example with bitsets.

</details>

**10. When need the graph not be built explicitly?**

<details><summary>Answer</summary>

When neighbours can be computed: a grid, puzzle states.

</details>

## Cheat sheet

| The problem says | Use |
|---|---|
| minimum steps | BFS |
| "islands", groups | DFS or BFS over components |
| dependency order | topological sort |
| "is there a cycle" | three colours or Kahn |
| two teams without conflicts | bipartite colouring |

## Related materials

- [Shortest paths and spanning trees](../09-shortest-paths-and-mst/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [cp-algorithms: Strongly connected components](https://cp-algorithms.com/graph/strongly-connected-components.html)
- [cp-algorithms: Bridge searching](https://cp-algorithms.com/graph/bridge-searching.html)
- [Python: graphlib](https://docs.python.org/3/library/graphlib.html)
