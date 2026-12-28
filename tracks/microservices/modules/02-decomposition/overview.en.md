---
title: "Decomposition"
lang: en
track: microservices
kind: module
doc: overview
slug: 02-decomposition
part: 1
levels: [1, 2, 3, 4]
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Decomposition

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Decomposition is the choice of boundaries between services. A good boundary follows a business capability or a bounded context: most operations stay inside one service, and shared data shrinks to identifiers. A bad boundary (by entities or technical layers) turns every operation into a chain of calls. A boundary can be checked against data: how many operations cross it and which services change together.

## Key ideas

- Boundaries follow business capabilities and subdomains, not entities and not layers.
- A bounded context is an area where words and the data model have one meaning; the same "product" in the catalog, in the warehouse and in billing are different models.
- A good service has most operations entirely inside it.
- Between contexts, identifiers and events stay shared, not tables.
- Size is defined by the team and the speed of change, not by lines of code.
- Services changing together (change coupling) signals a wrong boundary.
- A boundary mistake is cheap to fix in a monolith and expensive between services.

## Minimal example

Twelve changes in a quarter; for each pair of services count how often they changed together:

| Pair | Changes together | Share of the changes of the smaller one |
|---|---|---|
| orders + payment | 5 | 100% |
| orders + stock | 1 | 50% |
| payment + stock | 1 | 50% |
| catalog + search | 1 | 100% |

`orders` and `payment` only change together: the boundary between them is in question. The last row rests on a single change and proves nothing.


## When to use and when not

- ✅ Before extracting the first service and when revisiting boundaries if releases block each other.
- ✅ To explain to a team why "a service per table" does not work.
- ❌ As a formula: not every domain fits, and the last word belongs to the analysis of real operations and changes.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | boundary analysis by operations, bounded contexts, change coupling |
| [2. Advanced](advanced.en.md) | strategic DDD, context map, subdomains, relationship patterns between contexts |
| [3. Expert](expert.en.md) | size criteria, reversibility of decisions, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: what microservices are](../01-what-are-microservices/overview.en.md)
- Next module: 03 · Service communication
- [Architecture styles: DDD and the context map](../../../system-design/modules/11-architecture-styles/expert.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
