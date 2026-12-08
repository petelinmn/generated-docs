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
updated: 2026-12-08
---

# Flows and matching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [graphs](../08-graphs/basics.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Assigning greedily with no reassignment → ✅ augmenting paths.
- ❌ One shared `seen` for all vertices → ✅ a fresh one per attempt.
- ❌ Applying it to a non-bipartite graph → ✅ another algorithm is needed.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Greedy algorithms](../10-greedy/overview.en.md)

## Sources

- [cp-algorithms: Kuhn's Algorithm for Maximum Bipartite Matching](https://cp-algorithms.com/graph/kuhn_maximum_bipartite_matching.html)
