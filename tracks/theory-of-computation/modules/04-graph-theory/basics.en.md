---
title: "Graph theory: basics"
lang: en
track: theory-of-computation
kind: module
doc: basics
slug: 04-graph-theory
part: 1
tags: [graph, degree, handshake-lemma, adjacency-list, adjacency-matrix, bfs, connected-components, tree]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# Graph theory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Sets, relations, functions](../02-sets-relations-functions/overview.en.md) (a graph is a set of vertices and a relation on it) · **Time:** ~3 h

## What this module is about

[Module 02](../02-sets-relations-functions/basics.en.md) defined a relation as a set of pairs; a graph is the same relation drawn with dots and lines. [Module 03](../03-combinatorics-and-probability/basics.en.md) taught counting variants and now paths can be counted. By the end of the module the reader can:

- describe a task as a graph and choose a representation (adjacency list or matrix);
- find distances and connected components with breadth-first search;
- recognise trees and explain the handshake lemma;
- order dependencies and detect cycles.

## The model: dots and lines

A **graph** is a set of **vertices** (objects) and **edges** (links between them). The analogy is a metro map: stations are vertices, links between stations are edges; the map does not store distances on the ground, only what is connected to what. An edge can be **undirected** (friendship) or **directed** (a subscription: A reads B but not vice versa), and it can have a **weight** (the length of a road). A **path** is a chain of edges between vertices, a **cycle** is a path returning to the start, a **connected component** is a part of the graph inside which any two vertices have a path. A **tree** is a connected graph without cycles. Since a graph is a relation on a set of vertices, the properties from [module 02](../02-sets-relations-functions/basics.en.md) apply: an undirected graph is a symmetric relation, reachability is its transitive closure.

```mermaid
flowchart LR
  app --> web
  app --> db
  web --> http
  web --> log
  db --> log
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries.

## Why this matters

Any problem about "objects and links" — a road map, package dependencies, friends in a social network, transitions between states — is a graph. The same theorems work on all of these problems.

## Definitions

A **graph** `G = (V, E)` is a set of vertices `V` and a set of edges `E`. In an undirected graph an edge is an unordered pair `{u, v}`; in a directed one it is an ordered pair `(u, v)` (an "arc"). In a **weighted** graph every edge has a number (the weight).

| Term | Meaning |
|---|---|
| adjacent vertices | joined by an edge |
| degree `deg(v)` | number of edges at the vertex (a loop counts twice) |
| path | a sequence of vertices where consecutive ones are joined by edges |
| cycle | a path that returns to its start |
| connected graph | there is a path between any two vertices |
| connected component | a maximal connected part of the graph |
| simple graph | no loops and no multiple edges |

## The handshake lemma

Every edge contributes 2 to the sum of degrees (one for each end), so `Σ deg(v) = 2·|E|`. Hence **the number of odd-degree vertices is even**. You cannot draw a graph with degrees 3, 3, 3: the sum 9 is odd.

```python
from collections import defaultdict

edges = [(1, 2), (1, 3), (2, 3), (3, 4), (4, 5)]
adj = defaultdict(set)
for u, v in edges:
    adj[u].add(v)
    adj[v].add(u)
deg = {v: len(adj[v]) for v in sorted(adj)}
print(deg, sum(deg.values()), 2 * len(edges))
```

```text
{1: 2, 2: 2, 3: 3, 4: 2, 5: 1} 10 10
```

## Representations

An **adjacency list** stores a set of neighbors for each vertex. Memory is `O(V + E)` and iterating over neighbors is fast. An **adjacency matrix** is a `V × V` table where `M[u][v] = 1` if the edge exists. Memory is `O(V²)`, but an edge check is `O(1)`.

```python
n = 5
M = [[0] * n for _ in range(n)]
for u, v in edges:
    M[u - 1][v - 1] = M[v - 1][u - 1] = 1
print(M)
print(sum(map(sum, M)) // 2)
```

```text
[[0, 1, 1, 0, 0], [1, 0, 1, 0, 0], [1, 1, 0, 1, 0], [0, 0, 1, 0, 1], [0, 0, 0, 1, 0]]
5
```

For an undirected graph the matrix is symmetric, and the number of edges is half of the sum of all entries.

| | Adjacency list | Adjacency matrix |
|---|---|---|
| memory | `O(V + E)` | `O(V²)` |
| is there an edge `u–v` | `O(deg)`, or `O(1)` with a set | `O(1)` |
| iterate neighbors | `O(deg)` | `O(V)` |
| when to use | sparse graphs | dense graphs |

## Breadth-first search and connectivity

BFS (breadth-first search) goes outward from a vertex in waves: first the neighbors, then the neighbors of neighbors. It finds distances (in number of edges) and connected components.

```python
from collections import deque

def bfs(adj, s):
    dist = {s: 0}
    q = deque([s])
    while q:
        u = q.popleft()
        for w in sorted(adj[u]):
            if w not in dist:
                dist[w] = dist[u] + 1
                q.append(w)
    return dist

print(bfs(adj, 1))

def components(adj):
    seen, comps = set(), []
    for s in sorted(adj):
        if s not in seen:
            c = set(bfs(adj, s))
            seen |= c
            comps.append(sorted(c))
    return comps

adj2 = {1: {2}, 2: {1}, 3: {4}, 4: {3}, 5: set()}
print(components(adj2))
```

```text
{1: 0, 2: 1, 3: 1, 4: 2, 5: 3}
[[1, 2], [3, 4], [5]]
```

A graph is connected if BFS from any vertex reaches all of them.

## Trees

A **tree** is a connected graph without cycles. Equivalent definitions for a graph on `n` vertices: connected with `n − 1` edges; acyclic with `n − 1` edges; exactly one simple path between any two vertices. A tree with `n ≥ 2` vertices has at least two leaves (vertices of degree 1).

```python
def is_tree(vs, es):
    if len(es) != len(vs) - 1:
        return False
    a = defaultdict(set)
    for u, v in es:
        a[u].add(v)
        a[v].add(u)
    return len(bfs(a, next(iter(vs)))) == len(vs)

print(is_tree({1, 2, 3, 4}, [(1, 2), (2, 3), (3, 4)]), is_tree({1, 2, 3, 4}, [(1, 2), (2, 3), (1, 3)]))
```

```text
True False
```

The second graph has the right number of edges (3 for 4 vertices) but is not a tree: vertex 4 is unreachable and `1–2–3` form a cycle.

## Common beginner mistakes

- ❌ Assuming a graph is "connected" because it has `n − 1` edges → ✅ this is the tree condition only together with connectivity or acyclicity.
- ❌ Forgetting that a directed graph distinguishes in-degree and out-degree.
- ❌ Using an adjacency matrix for a sparse graph with a million vertices → ✅ an adjacency list.
- ❌ Treating the BFS distance as the path length in a weighted graph → ✅ use Dijkstra's algorithm (see [shortest paths](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md)).

## A scenario: package dependencies, degrees of separation and a bridge walk

Three graph tasks. Package dependencies form a directed graph: the installation order is a topological sort by depth-first search, and a cycle in dependencies is detected and printed with its path. A friendship graph is undirected: the number of handshakes between people is the length of the shortest path found by breadth-first search. For a graph of bridges the handshake lemma is used to check whether every edge can be walked exactly once.

`app.py`:

```python
from collections import deque

# Dependencies between packages: an edge a -> b means "a needs b"
needs = {
    "app": ["web", "db"],
    "web": ["http", "log"],
    "db": ["log"],
    "http": [],
    "log": [],
}

def install_order(needs):
    """Topological order by DFS; raises on a cycle."""
    state, order = {}, []          # state: 1 = in progress, 2 = done
    def visit(node, path):
        if state.get(node) == 2:
            return
        if state.get(node) == 1:
            raise ValueError("cycle: " + " -> ".join(path + [node]))
        state[node] = 1
        for dep in needs[node]:
            visit(dep, path + [node])
        state[node] = 2
        order.append(node)
    for node in needs:
        visit(node, [])
    return order

print(install_order(needs))
needs["log"] = ["app"]             # an accidental dependency back to the root
try:
    install_order(needs)
except ValueError as error:
    print(error)

# Degrees of separation in a friendship graph: BFS gives shortest paths in edges
friends = {
    "ann": {"bob", "cat"}, "bob": {"ann", "dan"}, "cat": {"ann", "dan"},
    "dan": {"bob", "cat", "eve"}, "eve": {"dan"}, "zoe": {"max"}, "max": {"zoe"},
}

def distance(graph, start, goal):
    dist, queue = {start: 0}, deque([start])
    while queue:
        node = queue.popleft()
        if node == goal:
            return dist[node]
        for other in sorted(graph[node]):
            if other not in dist:
                dist[other] = dist[node] + 1
                queue.append(other)
    return None

print("ann -> eve:", distance(friends, "ann", "eve"), "| ann -> zoe:", distance(friends, "ann", "zoe"))

# Handshake lemma and Euler: a walk using every edge once needs 0 or 2 odd-degree vertices
bridges = [("A", "B"), ("A", "B"), ("A", "C"), ("A", "C"), ("A", "D"), ("B", "D"), ("C", "D")]
degree = {}
for u, v in bridges:
    degree[u] = degree.get(u, 0) + 1
    degree[v] = degree.get(v, 0) + 1
odd = sorted(v for v, d in degree.items() if d % 2)
print(degree, "odd:", odd, "sum =", sum(degree.values()), "= 2 *", len(bridges))
```

```text
['http', 'log', 'web', 'db', 'app']
cycle: app -> web -> log -> app
ann -> eve: 3 | ann -> zoe: None
{'A': 5, 'B': 3, 'C': 3, 'D': 3} odd: ['A', 'B', 'C', 'D'] sum = 14 = 2 * 7
```

### Walkthrough

- The installation order `['http', 'log', 'web', 'db', 'app']`: each package comes after all of its dependencies. Depth-first search adds a vertex to the order only after processing all of its dependencies (the “done” state).
- When `log` by mistake got a dependency on `app`, the traversal returned to a vertex in the “in progress” state and reported `cycle: app -> web -> log -> app`: a cycle in dependencies makes an installation order impossible. The message contains the path, so the mistake can be fixed.
- The distance `ann → eve` is 3 (`ann → bob → dan → eve`): BFS goes in waves and the first time it reaches the goal it has found the shortest path by number of edges. `ann → zoe` returns `None`: `zoe` and `max` lie in another connected component, there is no path.
- In the bridge graph the degrees are `A:5, B:3, C:3, D:3`, their sum is 14 = 2 × 7 edges (the handshake lemma). There are four vertices of odd degree: a walk over every bridge exactly once is impossible, at most two such vertices are allowed. This is the Königsberg bridges problem that started graph theory.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| dependencies, builds, task order | a directed graph, topological sort | a list “in the right order” maintained by hand |
| shortest path in number of steps | breadth-first search | depth-first search: the path is not necessarily the shortest |
| shortest path by weights | Dijkstra's algorithm | breadth-first search |
| social network, recommendations | a graph of links, components | a “user–user” table without traversal |
| a hierarchy (directories, an organisation) | a tree | an arbitrary graph with cycles |
| a million vertices, few edges | an adjacency list | a `V × V` matrix |

Comparison with analogues: A graph can be stored as an edge table in a relational database ([SQL](../../../sql/overview.en.md), recursive queries) or in a dedicated graph database; the choice depends on the depth of traversals. Traversals and shortest paths as algorithms are covered in [algorithms](../../../algorithms/modules/08-graphs/overview.en.md) and [shortest paths](../../../algorithms/modules/09-shortest-paths-and-mst/overview.en.md); here the definitions and properties they stand on are given. Dependency graphs occur in [CI/CD](../../../cicd/overview.en.md), building [Docker](../../../docker/overview.en.md) images and [Kubernetes](../../../kubernetes/overview.en.md) (the order of applying resources), and networks and routing in [networks](../../../networks/overview.en.md). Finite automata from [module 06](../06-finite-automata/overview.en.md) are also directed graphs.

## Try it yourself

1. Remove the friendship `cat–dan` from `friends` (in both directions). Does the distance `ann → eve` change?
2. Add the bridge `("A", "D")` once more. Will a walk over all bridges exactly once appear?
3. Set `needs["http"] = ["log"]` with the other dependencies as they were. What installation order results?

<details>
<summary>Answers</summary>

1. No: the distance stays 3 because the path `ann → bob → dan → eve` does not use this friendship. To check, remove `dan` from `friends['cat']` and `cat` from `friends['dan']`: the graph is symmetric, an edge is stored twice.
2. The degrees become `A:6, B:3, C:3, D:4`: two odd vertices (`B` and `C`), and by Euler's condition a walk over each edge once exists with two odd vertices and connectivity; it starts in one of them and ends in the other.
3. The result is `['log', 'http', 'web', 'db', 'app']`: now `http` depends on `log` and `log` is installed first. A topological order is not unique: any arrangement where dependencies come before dependents is valid.

</details>

## Summary

- A graph is a set of vertices and edges: any task about objects and links can be described as a graph.
- An adjacency list takes `O(V + E)` and suits sparse graphs, an adjacency matrix `O(V²)` suits dense ones.
- Breadth-first search finds shortest paths by number of edges and connected components.
- A tree is a connected graph without cycles; it has `n − 1` edges and exactly one path between any two vertices.
- The handshake lemma: the sum of degrees is `2·|E|`; a dependency graph without cycles can be ordered topologically.

**Next:** how the numbers behind hashes and ciphers work is in [module 05](../05-number-theory/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md). Back: [03 · Combinatorics and probability](../03-combinatorics-and-probability/overview.en.md).
- [Algorithms: graphs](../../../algorithms/modules/08-graphs/overview.en.md) — BFS, DFS and their uses; [trees](../../../algorithms/modules/06-trees/overview.en.md).

## Sources

- [MIT 6.042J: Mathematics for Computer Science, chapters on graphs](https://ocw.mit.edu/courses/6-042j-mathematics-for-computer-science-spring-2015/)
- [Python: `collections.deque`, `defaultdict`](https://docs.python.org/3/library/collections.html)
- [Wikipedia: Handshaking lemma](https://en.wikipedia.org/wiki/Handshaking_lemma), [Tree (graph theory)](https://en.wikipedia.org/wiki/Tree_(graph_theory))
