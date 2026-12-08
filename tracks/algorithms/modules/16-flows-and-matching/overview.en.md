---
title: "Flows and matching"
lang: en
track: algorithms
kind: module
doc: overview
slug: 16-flows-and-matching
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Flows and matching

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The flow problem asks how much can be pushed from a source to a sink through a network of limited capacities. Assigning workers to tasks, scheduling, finding disjoint paths and bottlenecks all reduce to it. The max-flow min-cut theorem ties the volume to the narrowest place.

## Key ideas

- Flow does not exceed capacity and is conserved at intermediate vertices.
- The residual network allows undoing earlier decisions.
- While an augmenting path exists, the flow is not maximal.
- Maximum flow equals minimum cut.
- Matching is a flow with unit capacities.
- The main skill is reducing a problem to a network.

## Minimal example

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

## When to use and when not

- ✅ Resource allocation with limits, assignments, network reliability.
- ✅ Finding a bottleneck.
- ❌ A single shortest path is needed: [Dijkstra](../09-shortest-paths-and-mst/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | networks, matching, augmenting paths |
| [2. Advanced](advanced.en.md) | Edmonds–Karp, minimum cut, reductions |
| [3. Expert](expert.en.md) | algorithms, assignment with costs, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 16-flows-and-matching level 5` |
| 6. Tests | not generated yet — `/learn algorithms 16-flows-and-matching level 6` |

## Related materials

- Prerequisites: [08 · Graphs](../08-graphs/overview.en.md)
- Next: [the track roadmap](../../overview.en.md)
- Graph theory: [discrete mathematics](../../../theory-of-computation/overview.en.md)
