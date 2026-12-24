---
title: "Graphs and traversals: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 08-graphs
part: 2
tags: [computer-science, graph, bfs, dfs, topological-sort]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Graphs and traversals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [stacks and queues](../03-stacks-queues-hash-tables/basics.en.md) · **Time:** ~1 h

## What this module is about

The structures of the previous modules stored sequences or hierarchies. Real relations are more complex: roads between cities, package dependencies, friends in a network. That is a graph. The queue from [module 03](../03-stacks-queues-hash-tables/basics.en.md) is the main traversal tool. By the end of the module the reader can:

- describe a graph with adjacency lists and choose a representation;
- find shortest paths by number of edges with breadth-first search (BFS);
- find connected components with depth-first search (DFS);
- order dependencies with a topological sort and find cycles.

## The model: cities and roads

A **graph** is a set of **vertices** (cities) and **edges** (roads between them). Edges can be undirected (a road both ways) or directed ("A depends on B"). A graph is stored as an **adjacency list** (a list of neighbours for each vertex, memory `O(V + E)`) or an adjacency matrix (a V×V table, `O(V²)`, good for dense graphs). A **traversal** visits all reachable vertices. **BFS** goes by layers (neighbours first, then neighbours of neighbours) on a queue so the first arrival at a vertex is along the shortest path by number of edges. **DFS** follows a path to a dead end and returns, using a stack or recursion.

```mermaid
flowchart LR
  A((A)) --- B((B))
  A --- C((C))
  B --- D((D))
  C --- D
  D --- E((E))
```

## Why it matters

The questions "can I get there", "what depends on what", "how many steps at least" are questions about a graph.

## Representations

| Representation | Memory | Edge test | Neighbours |
|---|---|---|---|
| adjacency list | `O(V + E)` | `O(degree)` | fast |
| adjacency matrix | `O(V²)` | `O(1)` | `O(V)` |
| edge list | `O(E)` | `O(E)` | `O(E)` |

```python
from collections import defaultdict

edges = [(0, 1), (0, 2), (1, 2), (3, 4)]
graph = defaultdict(list)
for a, b in edges:                      # undirected: store both directions
    graph[a].append(b)
    graph[b].append(a)

print(dict(graph))
```

```text
{0: [1, 2], 1: [0, 2], 2: [0, 1], 3: [4], 4: [3]}
```

## Breadth-first search

Vertices are visited in layers by distance from the start, so the first visit is via a shortest path. A queue is needed.

```python
from collections import deque

graph = {"A": ["B", "C"], "B": ["A", "D"], "C": ["A", "D"], "D": ["B", "C", "E"], "E": ["D"]}

def distances(start):
    dist = {start: 0}
    queue = deque([start])
    while queue:
        node = queue.popleft()
        for next_node in graph[node]:
            if next_node not in dist:           # mark when enqueued, not when dequeued
                dist[next_node] = dist[node] + 1
                queue.append(next_node)
    return dist

print(distances("A"))
```

```text
{'A': 0, 'B': 1, 'C': 1, 'D': 2, 'E': 3}
```

## Depth-first search and components

DFS follows a path to its end and returns. Starting a traversal from every unvisited vertex finds the connected components.

```python
graph = {0: [1, 2], 1: [0, 2], 2: [0, 1], 3: [4], 4: [3], 5: []}

def components(graph):
    seen, result = set(), []
    for start in graph:
        if start in seen:
            continue
        stack, group = [start], []
        seen.add(start)
        while stack:
            node = stack.pop()
            group.append(node)
            for next_node in graph[node]:
                if next_node not in seen:
                    seen.add(next_node)
                    stack.append(next_node)
        result.append(sorted(group))
    return result

print(components(graph))
```

```text
[[0, 1, 2], [3, 4], [5]]
```

## A scenario: a build order by dependencies

Build tasks depend on each other: the test waits for compilation and deployment for tests and packaging. This is a directed graph "task → dependencies" and the needed order is a topological sort. Kahn's algorithm puts ready tasks into a queue and catches cycles.

```python
from collections import deque

def build_order(depends_on):
    """Topological sort (Kahn): a task is ready when all its dependencies are done."""
    waiting = {task: len(deps) for task, deps in depends_on.items()}
    dependents = {task: [] for task in depends_on}
    for task, deps in depends_on.items():
        for dep in deps:
            dependents[dep].append(task)
    ready = deque(sorted(t for t, n in waiting.items() if n == 0))
    order = []
    while ready:
        task = ready.popleft()
        order.append(task)
        for nxt in sorted(dependents[task]):
            waiting[nxt] -= 1
            if waiting[nxt] == 0:
                ready.append(nxt)
    if len(order) != len(depends_on):
        stuck = sorted(t for t, n in waiting.items() if n > 0)
        raise ValueError(f"cycle among: {stuck}")
    return order

pipeline = {
    "compile": ["generate", "fetch"],
    "fetch": [],
    "generate": [],
    "test": ["compile"],
    "package": ["compile", "docs"],
    "docs": [],
    "deploy": ["test", "package"],
}
print(build_order(pipeline))

pipeline["fetch"] = ["deploy"]            # fetch now waits for deploy: a cycle
try:
    build_order(pipeline)
except ValueError as error:
    print("ValueError:", error)
```

```text
['docs', 'fetch', 'generate', 'compile', 'package', 'test', 'deploy']
ValueError: cycle among: ['compile', 'deploy', 'fetch', 'package', 'test']
```

### Walkthrough

- For each task the number of unfinished dependencies (`waiting`) is counted. Tasks with zero are ready in the queue. After taking a task the algorithm decreases the counters of its dependents; those that became zero are added to the queue. The order in the output: first tasks without dependencies and then the others as they become ready.
- The time is `O(V + E)`: every task and every dependency is processed once; the graph is stored as adjacency lists ([the section "Representations"](#representations)).
- If there are fewer tasks in the result than in the input, tasks waiting for each other remain: a cycle. In the example `fetch` waits for `deploy` and `deploy` indirectly waits for `fetch` so the algorithm reports the participants of the cycle.
- The same idea works in package managers, builders (`make`, Gradle) and task schedulers (Airflow).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the shortest path by number of steps (edges without weights) | BFS | DFS (the path is not necessarily shortest) |
| the shortest path with edge weights | Dijkstra's algorithm ([module 09](../09-shortest-paths-and-mst/basics.en.md)) | BFS |
| connectivity, components, mazes | DFS or BFS | checking all pairs |
| an order with dependencies, finding cycles | a topological sort | a simple list sort |
| a very dense graph, frequent "is there an edge" checks | an adjacency matrix | an adjacency list |

Comparison with analogues: An adjacency list saves memory on sparse graphs (real networks have far fewer edges than `V²`) and a matrix gives an edge check in `O(1)` but needs `O(V²)` memory. For data where relations matter there are graph databases (Neo4j) and recursive queries in SQL; in [distributed systems](../../../distributed-systems/overview.en.md) graphs describe service dependencies. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why is a vertex marked visited in BFS when it is added to the queue and not when it is taken out?
2. What happens in `build_order` if a task has a dependency that is not among the keys?
3. How many connected components does a graph of 6 vertices with edges `0–1`, `1–2`, `3–4` have?

<details>
<summary>Answers</summary>

1. Otherwise one vertex may be added to the queue several times before its turn comes: work and memory grow; marking on adding guarantees once.
2. `KeyError` in `dependents[dep]`: the input must contain all tasks as keys even with empty lists.
3. Three: `{0, 1, 2}`, `{3, 4}` and `{5}`.

</details>

## Beginner mistakes

- ❌ Not marking visited vertices → ✅ in a graph with a cycle the traversal never ends.
- ❌ `list.pop(0)` in BFS → ✅ `deque.popleft()` in `O(1)`.
- ❌ Adding an edge one way in an undirected graph → ✅ both ways.

## Summary

- A graph is vertices and edges; it is stored as an adjacency list (`O(V + E)`) or a matrix (`O(V²)`).
- BFS on a queue goes by layers and finds shortest paths by number of edges; a vertex must be marked when added to the queue.
- DFS on a stack or recursion goes deep; started from each unvisited vertex it finds connected components.
- A topological sort (Kahn) orders dependencies in `O(V + E)` and finds cycles.
- Weighted edges need other algorithms: Dijkstra.

**Next:** how to find shortest paths when edges have weights — Dijkstra's algorithm — in [module 09](../09-shortest-paths-and-mst/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Trees are a special case of graphs](../06-trees/overview.en.md)

## Sources

- [Python: collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
- [cp-algorithms: Breadth-first search](https://cp-algorithms.com/graph/breadth-first-search.html)
- [cp-algorithms: Depth-first search](https://cp-algorithms.com/graph/depth-first-search.html)
