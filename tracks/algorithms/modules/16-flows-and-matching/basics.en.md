---
title: "Flows and matching: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Flows and matching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [graphs](../08-graphs/basics.en.md) · **Time:** ~1 h

## What this module is about

Distribution tasks — workers to jobs, traffic to channels — look like separate puzzles but reduce to graphs from [module 08](../08-graphs/basics.en.md): a [greedy](../10-greedy/basics.en.md) assignment gets stuck and a flow with the ability to undo decisions finds the optimum. By the end of the module the reader can:

- find the largest matching in a bipartite graph with reassignment;
- compute the maximum flow with the Edmonds–Karp algorithm;
- reduce an assignment task to a flow.

## The model: plumbing

Water flows from a source to a sink along pipes of limited capacity. A **flow** is how much water goes through each pipe (at most its **capacity** and in every intermediate vertex incoming equals outgoing). A **maximum flow** is the largest volume the network can carry. A **residual network** shows how much capacity is left and how much can be "returned" back. An augmenting path is a path from source to sink with positive free capacity. A **matching** is a set of "worker — job" pairs where nobody repeats; it is found as a flow with capacities of 1.

```mermaid
flowchart LR
  S((source)) --> A[ann]
  S --> B[bob]
  A --> DB[db]
  A --> UI[ui]
  B --> DB
  DB --> T((sink))
  UI --> T
```

## Why it matters

Tasks must be given to three people so that as many as possible are busy. A greedy assignment can get stuck.

```python
graph = {"ann": ["db", "ui"], "bob": ["db"]}
taken = {}
for worker, jobs in graph.items():
    for job in jobs:
        if job not in taken:
            taken[job] = worker
            break
print(len(taken), "but 2 is possible")
```

```text
1 but 2 is possible
```

## Matching with reassignment

If a task is taken, try moving its owner to another one — this is an augmenting path.

```python
def matching(graph):
    owner = {}                                  # job -> worker
    def assign(worker, seen):
        for job in graph[worker]:
            if job in seen:
                continue
            seen.add(job)
            if job not in owner or assign(owner[job], seen):    # move the current owner
                owner[job] = worker
                return True
        return False
    for worker in graph:
        assign(worker, set())
    return owner

print(matching({"ann": ["db", "ui"], "bob": ["db"], "eve": ["ui", "ops"]}))
```

```text
{'db': 'bob', 'ui': 'ann', 'ops': 'eve'}
```

## The network

The same task as a flow: source → people → tasks → sink, all capacities 1.

```python
def bipartite_to_network(graph):
    net = {"source": {w: 1 for w in graph}}
    for w, jobs in graph.items():
        net[w] = {j: 1 for j in jobs}
        for j in jobs:
            net[j] = {"sink": 1}
    net["sink"] = {}
    return net

net = bipartite_to_network({"ann": ["db"], "bob": ["db"]})
print(sorted(net), sum(net["source"].values()))
```

```text
['ann', 'bob', 'db', 'sink', 'source'] 2
```

## A scenario: network capacity and job assignment

The Edmonds–Karp algorithm looks for a path with free capacity in the residual network with BFS and pushes flow along it while such paths exist. One function solves both the maximum bandwidth task and the assignment task.

```python
from collections import deque

def max_flow(capacity, source, sink):
    """Edmonds-Karp: repeat BFS for a path with free capacity and push flow along it."""
    residual = {u: dict(edges) for u, edges in capacity.items()}
    for u, edges in capacity.items():
        for v in edges:
            residual.setdefault(v, {}).setdefault(u, 0)       # reverse edges start empty
    total = 0
    while True:
        parent, queue = {source: None}, deque([source])
        while queue and sink not in parent:
            u = queue.popleft()
            for v, free in residual[u].items():
                if free > 0 and v not in parent:
                    parent[v] = u
                    queue.append(v)
        if sink not in parent:
            return total, residual
        path, v = [], sink
        while parent[v] is not None:
            path.append((parent[v], v))
            v = parent[v]
        push = min(residual[u][v] for u, v in path)           # the bottleneck of the path
        for u, v in path:
            residual[u][v] -= push
            residual[v][u] += push                            # allows undoing the decision later
        total += push

# 1. Bandwidth network (Mbit/s) from a data centre to users
links = {
    "dc": {"a": 10, "b": 8},
    "a": {"b": 5, "users": 7},
    "b": {"users": 10},
    "users": {},
}
print("max bandwidth:", max_flow(links, "dc", "users")[0])

# 2. Assigning jobs to workers as a flow with all capacities 1
workers = {"ann": ["db", "ui"], "bob": ["db"], "eve": ["ui", "ops"]}
net = {"source": {w: 1 for w in workers}, "sink": {}}
for w, jobs in workers.items():
    net[w] = {j: 1 for j in jobs}
    for j in jobs:
        net[j] = {"sink": 1}
value, residual = max_flow(net, "source", "sink")
pairs = sorted((w, j) for w, jobs in workers.items() for j in jobs if residual[w][j] == 0)
print("jobs assigned:", value, pairs)
```

```text
max bandwidth: 17
jobs assigned: 3 [('ann', 'ui'), ('bob', 'db'), ('eve', 'ops')]
```

### Walkthrough

- The data centre emits 10 + 8 = 18 Mbit/s and the channels into users carry 7 + 10 = 17: this is a cut so the maximum flow is 17. The extra 1 Mbit/s has nowhere to go: `a` gives 7 to users and 2 to `b`, `b` receives 8 + 2 = 10 and passes all 10 on. The edge `a → b` of capacity 5 is needed to redirect part of the flow from `a` to `b`.
- The **residual network** stores how much capacity is left on each edge. The reverse edge gets as much as was pushed forward: it allows undoing an earlier decision. This is exactly how the owner of a job is "moved" in matching ([the section above](#matching-with-reassignment)).
- Assignment is the same flow where all capacities are 1: the source gives each worker 1, a worker gives each suitable job 1 and a job gives the sink 1. The flow value equals the size of the largest matching: three jobs are assigned to three workers and the pairs are the worker → job edges whose residual capacity became 0.
- Each path increases the flow by at least 1 and BFS gives shortest paths: Edmonds–Karp makes at most `O(V · E)` augmentations.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| assign workers to jobs at maximum | matching (Kuhn) | greedy assignment |
| network capacity, load routing | maximum flow | a shortest path search |
| the minimum number of edges separating a network | minimum cut = maximum flow | brute force over cuts |
| assignment with costs | minimum-cost flow, the Hungarian algorithm | matching without costs |
| a non-bipartite graph | matching in a general graph (Edmonds' algorithm) | Kuhn's algorithm |

Comparison with analogues: Kuhn is simpler and enough for bipartite graphs (`O(V · E)`); flow generalises it to arbitrary capacities; Dinic and Hopcroft–Karp are faster on large graphs ([advanced theory](advanced.en.md)). Linear programming solves the same tasks in general form but is heavier. A related idea is scheduling in [Kubernetes](../../../kubernetes/overview.en.md): assigning pods to nodes with constraints.

## Try it yourself

1. Why does `matching` need a fresh `seen` for each attempt?
2. What is the maximum flow if the edge `b → users` is removed from the scenario network?
3. What happens to the flow in a network with all capacities equal to 1 if a third worker is added who suits only `db`?

<details>
<summary>Answers</summary>

1. `seen` protects against re-entering the same job within one path search; a set shared by all attempts would forbid legitimate reassignments in later attempts.
2. The path `dc → a → users` remains and `dc → b` has no exit: the flow is 7.
3. The third worker gets no job (`db` is taken by a more "profitable" distribution): the matching size does not change.

</details>

## Beginner mistakes

- ❌ Assigning greedily with no reassignment → ✅ augmenting paths.
- ❌ One shared `seen` for all vertices → ✅ a fresh one per attempt.
- ❌ Applying it to a non-bipartite graph → ✅ another algorithm is needed.

## Summary

- A greedy assignment gets stuck; matching with reassignment (an augmenting path) finds the largest.
- A flow is volumes on edges under capacity limits; a maximum flow is found with augmenting paths.
- A residual network with reverse edges allows undoing earlier decisions.
- Assignment is a flow with unit capacities (source → workers → jobs → sink).
- Edmonds–Karp (BFS) makes at most `O(V · E)` augmentations.

**Next:** the next level is the [advanced theory](advanced.en.md): fast flow algorithms, minimum cuts and minimum-cost flow.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Greedy algorithms](../10-greedy/overview.en.md)

## Sources

- [cp-algorithms: Kuhn's Algorithm for Maximum Bipartite Matching](https://cp-algorithms.com/graph/kuhn_maximum_bipartite_matching.html)
