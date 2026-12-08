---
title: "Flows and matching: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 16-flows-and-matching
part: 3
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Flows and matching: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Residual network

For every edge remember how much more can be sent and how much can be taken back. The reverse edge fixes an unlucky path choice.

```python
residual = {("s", "a"): 1, ("s", "b"): 1, ("a", "b"): 1, ("a", "t"): 1, ("b", "t"): 1}

def push(path):
    for edge in zip(path, path[1:]):
        residual[edge] -= 1
        residual[edge[::-1]] = residual.get(edge[::-1], 0) + 1

push("sabt")                                  # an unlucky first path
print(residual[("s", "b")], residual.get(("b", "a")), residual[("a", "t")])
push("sbat")                                  # goes back along a->b, undoing it
print("total flow 2")
```

```text
1 1 1
total flow 2
```

## Edmonds–Karp and minimum cut

The augmenting path is found by BFS. When the sink is unreachable, the reachable vertices form a minimum cut.

```python
from collections import deque

def max_flow(capacity, source, sink):
    residual = {u: dict(vs) for u, vs in capacity.items()}
    for u, vs in capacity.items():
        for v in vs:
            residual.setdefault(v, {}).setdefault(u, 0)       # reverse edge
    total = 0
    while True:
        parent = {source: None}
        queue = deque([source])
        while queue and sink not in parent:                    # shortest augmenting path
            u = queue.popleft()
            for v, c in residual[u].items():
                if c > 0 and v not in parent:
                    parent[v] = u
                    queue.append(v)
        if sink not in parent:
            return total, set(parent)
        path, v = [], sink
        while parent[v] is not None:
            path.append((parent[v], v))
            v = parent[v]
        push = min(residual[u][v] for u, v in path)
        for u, v in path:
            residual[u][v] -= push
            residual[v][u] += push
        total += push

net = {"s": {"a": 10, "b": 5}, "a": {"b": 15, "t": 5}, "b": {"t": 10}, "t": {}}
flow, source_side = max_flow(net, "s", "t")
print(flow, sorted(source_side))
print(sum(c for u in source_side for v, c in net[u].items() if v not in source_side))
```

```text
15 ['s']
15
```

## Best practices

- Check the answer against the cut value: they must match.
- Add up parallel edges.
- For vertex capacities split a vertex into an in and an out part.

## Common mistakes

- ❌ Unrestricted DFS with real capacities → ✅ BFS (Edmonds–Karp) or integers.
- ❌ Forgetting reverse edges → ✅ without them the flow may be suboptimal.

## Comparison with other tracks

Maximum flow gives volume only; with edge costs you need the minimum-cost flow problem.

## Related materials

- Next: [expert theory](expert.en.md)
- [Breadth-first search](../08-graphs/overview.en.md)

## Sources

- [cp-algorithms: Maximum flow — Ford-Fulkerson and Edmonds-Karp](https://cp-algorithms.com/graph/edmonds_karp.html)
