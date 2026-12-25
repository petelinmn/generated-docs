---
title: "Microservices anti-patterns: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Microservices anti-patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): the distributed monolith, chattiness, the price of splitting.

## Diagnosis

| Question | What it shows |
|---|---|
| can a service be released alone? | release independence |
| how many services does a typical change touch? | boundary coupling ([02 · Decomposition](../02-decomposition/overview.en.md)) |
| how many calls in a typical scenario? | chattiness |
| are there shared databases and schemas? | coupling through data |
| who is the owner and on-call? | organisational maturity |
| what share of developer time goes to infrastructure? | per-service costs |

## Metrics for detection

- **The frequency of joint releases**: the share of releases touching several services.
- **Change coupling**: services that change together ([02 · Decomposition](../02-decomposition/overview.en.md)).
- **The depth of the call chain** in traces ([09 · Observability](../09-observability/overview.en.md)).
- **Lead time** of one service from commit to production.

## More on typical anti-patterns

- **A shared library of business logic**: any change requires rebuilding and releasing all consumers; libraries are acceptable for technical things (clients, logging) but not for domain logic.
- **A god service**: one service knows too much (an orchestrator with the rules of all services, [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).
- **A pipeline of synchronous calls**: a chain of five services has the product of availabilities ([01 · What microservices are](../01-what-are-microservices/overview.en.md)).
- **Dependence on start-up order**: a service does not start without its neighbours; resilient services start independently ([06 · Resilience](../06-resilience/overview.en.md)).
- **A shared cache or queue as hidden coupling**: data and messages without an owner and a contract.

## Treatment

| Problem | Solution |
|---|---|
| coupling by data | database per service, events and replicas ([04 · Data in microservices](../04-data-management/overview.en.md)) |
| a dependency cycle | extract the common part into a separate service or merge; break with events |
| chattiness | aggregation, merging, data replica |
| nanoservices | merge into a service by capability |
| a shared library | move into a service or duplicate small parts |

## Finding cycles and long chains in traces

Unlike a diagram, traces know who really calls whom. A graph is built from them and checked automatically.

```python
# Find dependency cycles and long synchronous chains in a call graph from traces.
calls = {
    "gateway": ["orders"],
    "orders": ["pricing", "stock"],
    "pricing": ["customers"],
    "customers": ["orders"],            # closes a cycle
    "stock": [],
}

def cycles(graph):
    found = set()
    def walk(node, path):
        if node in path:
            loop = path[path.index(node):]
            start = loop.index(min(loop))
            found.add(tuple(loop[start:] + loop[:start]))
            return
        for child in graph[node]:
            walk(child, path + [node])
    for node in graph:
        walk(node, [])
    return sorted(found)

def longest_chain(graph, node, seen=()):
    chains = [longest_chain(graph, c, seen + (node,)) for c in graph[node] if c not in seen]
    return [node] + max(chains, key=len, default=[])

for loop in cycles(calls):
    print("cycle:", " -> ".join(loop + loop[:1]))
chain = longest_chain(calls, "gateway")
print("longest chain:", " -> ".join(chain))
print(f"availability at 99.9% per service: {0.999 ** len(chain):.2%}")
```

Output:

```text
cycle: customers -> orders -> pricing -> customers
longest chain: gateway -> orders -> pricing -> customers
availability at 99.9% per service: 99.60%
```

The cycle `customers → orders → pricing → customers` means that these three services can be neither deployed nor started separately. A chain of four synchronous calls with 99.9% availability each gives no better than 99.60% — if failures are independent and there are no retries or fallbacks.

Such a check is convenient to run on a schedule and compare with a list of allowed links: a new arrow is noticed the day it appears, not after an incident. Traces show only paths that were executed, so under sampling a rare call may miss the graph.

## When to use

| Situation | Approach |
|---|---|
| a suspected distributed monolith | measure joint releases and change coupling |
| a scenario's latency grew | tracing and counting calls |
| the goal is team independence | check that team and service boundaries match ([16 · Organization and ownership](../16-organization/overview.en.md)) |
| there are too many services | assess the costs, merge |
| not suitable: "fixing" an anti-pattern without determining the cause | moving the problem |

## Try it yourself

1. Which metric reveals a distributed monolith?
2. Why is a shared library with business logic an anti-pattern?
3. How to break a dependency cycle between services?

<details><summary>Answers</summary>

1. A high share of joint releases and change coupling between services.
2. Any change to it requires releasing all consumers: hidden coupling and coordinated releases.
3. Extract the common part into a separate service, merge the services, or replace one of the dependencies with events.

</details>

## Common mistakes

- ❌ "Treatment" without diagnosis.
- ❌ Extracting a shared library for "reuse" of domain logic.
- ❌ A cycle disguised as asynchronous exchange.

## Related materials

- [Previous module: organisation and Conway's law](../16-organization/overview.en.md)
- Next module: [18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)
- [What microservices are](../01-what-are-microservices/overview.en.md)
- [Decomposition](../02-decomposition/overview.en.md)
- [Data](../04-data-management/overview.en.md)

## Sources

- [Microsoft. Microservices antipatterns](https://learn.microsoft.com/azure/architecture/antipatterns/)
- [Martin Fowler. MonolithFirst](https://martinfowler.com/bliki/MonolithFirst.html)
- [Martin Fowler. Microservice Premium](https://martinfowler.com/bliki/MicroservicePremium.html)
- [Chris Richardson. Microservices anti-patterns](https://microservices.io/post/architecture/2023/03/28/microservice-architecture-essentials-microservices-anti-patterns.html)
