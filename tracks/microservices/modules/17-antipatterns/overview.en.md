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
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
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

A diagram of dependencies and databases showing two signs of a distributed monolith.

```mermaid
flowchart LR
    O[orders] --> P[payment]
    O --> S[stock]
    P --> C[customers]
    C --> O
    O --- DB1[(db1)]
    P --- DB1
    S --- DB2[(db2)]
    C --- DB3[(db3)]
```

| Sign in the diagram | Where | What it threatens |
|---|---|---|
| dependency cycle | `orders → payment → customers → orders` | none of the three can be released alone |
| shared database | `db1` for `orders` and `payment` | a schema change needs a coordinated release |


## When to use and when not

- ✅ Check the system for anti-pattern signs regularly, not after an outage.
- ✅ Before splitting a service, assess the costs and benefits.
- ❌ Do not treat a distributed monolith with a service mesh: the problem is in the boundaries.
- ❌ Do not introduce microservices without a problem they solve.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a distributed monolith, chattiness, the cost of splitting in calculations |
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
