---
title: "Microservices anti-patterns"
lang: en
track: microservices
kind: module
doc: overview
slug: 17-antipatterns
part: 3
levels: [1, 2, 3, 4]
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Microservices anti-patterns

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Most microservices failures repeat: a distributed monolith, "nano" services, chatty calls, a shared database, chains of synchronous calls, no owner. They arise when boundaries are drawn wrongly or a distributed system is built without infrastructure and discipline. Knowing the typical mistakes helps to notice them before they become expensive.

## Key ideas

- A distributed monolith: services can be deployed only together, yet pay for the network.
- Services that are too small (nano) give chattiness and fixed costs for each.
- A shared database ties services by schema and prevents independent changes.
- Dependency cycles and long chains of synchronous calls lower availability.
- Microservices without automation, observability and owners become unmanageable.
- Moving "because it is fashionable" without a problem to solve is the costliest anti-pattern.
- Anti-patterns are cured by revising boundaries, not by adding infrastructure.

## Minimal example

```python
# Distributed monolith detector: a dependency cycle or a shared database means services deploy together.
deps = {"orders": {"payment", "stock"}, "payment": {"customers"}, "customers": {"orders"}, "stock": set()}
shared_db = {"orders": "db1", "payment": "db1", "stock": "db2", "customers": "db3"}

def cycles(deps):
    found = set()
    def dfs(node, path):
        for nxt in deps.get(node, ()):
            if nxt in path:
                cyc = path[path.index(nxt):] + [nxt]
                found.add(tuple(cyc))
            else:
                dfs(nxt, path + [nxt])
    for n in deps:
        dfs(n, [n])
    return {tuple(sorted(set(c))) for c in found}

print("cycles:", [" ".join(c) for c in cycles(deps)])
by_db = {}
for svc, db in shared_db.items():
    by_db.setdefault(db, []).append(svc)
print("shared databases:", {db: s for db, s in by_db.items() if len(s) > 1})
```

Output:

```text
cycles: ['customers orders payment']
shared databases: {'db1': ['orders', 'payment']}
```

## When to use and when not

- ✅ Check the system for anti-pattern signs regularly, not after an outage.
- ✅ Before splitting a service, assess the costs and benefits.
- ❌ Do not treat a distributed monolith with a service mesh: the problem is in the boundaries.
- ❌ Do not introduce microservices without a problem they solve.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a distributed monolith, chattiness, the cost of splitting on models |
| [2. Advanced](advanced.en.md) | a catalogue of anti-patterns, signs, treatment |
| [3. Expert](expert.en.md) | diagnosis, metrics, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: organisation and Conway's law](../16-organization/overview.en.md)
- Next module: [18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)
- [What microservices are](../01-what-are-microservices/overview.en.md)
- [Decomposition](../02-decomposition/overview.en.md)
- [Data](../04-data-management/overview.en.md)
- [Track glossary](../../glossary.en.md)
