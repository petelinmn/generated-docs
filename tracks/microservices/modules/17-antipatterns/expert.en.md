---
title: "Microservices anti-patterns: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Microservices anti-patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

The anti-patterns of microservices share one cause: **coupling remained while transparency was lost**. In a monolith the link between modules is visible to the compiler and checked by one test run; in a distributed system it moves to the level of the network, data and schedules, where it is harder to see and check. So a "boundary mistake" in microservices costs more: fixing it means changing contracts, data and teams ([02 · Decomposition](../02-decomposition/overview.en.md), [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md), [16 · Organization and ownership](../16-organization/overview.en.md)).

The **microservice premium** (Fowler): independence is paid for with complexity, and this pays off only for a sufficiently complex system. For a simple system the net gain is negative.

## Reference

| Concept | Meaning |
|---|---|
| distributed monolith | services without deployment independence |
| nanoservice | a service of too small a size |
| chatty interface | many small calls |
| shared database | a database shared by several services |
| change coupling | changing together |
| microservice premium | the price of microservice complexity |
| monolith first | start with a monolith, split when necessary |
| god service | a service with excessive responsibility |

## Gotchas

### Asynchrony does not cure coupling

Replacing a call with a message removes waiting but not the logical dependency: changing the event still breaks consumers ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)). A cycle through events is still a cycle.

### A shared "read-only" database

Reading another's schema directly ties you to it: any schema change breaks the reader. Use APIs, events and replicas instead ([04 · Data in microservices](../04-data-management/overview.en.md)).

### Fighting the symptom

Adding caches, retries and a service mesh eases the pain of chattiness but not its cause. If a scenario needs twenty calls, the boundary is drawn wrongly.

### A service that is too large

The anti-pattern also exists in reverse: a "mini-monolith" with a dozen responsibilities and teams that get in each other's way. Boundaries are defined by capabilities and teams ([02 · Decomposition](../02-decomposition/overview.en.md), [16 · Organization and ownership](../16-organization/overview.en.md)).

### "Monolith or microservices" as a religion

Neither is better in itself. A modular monolith is often optimal; microservices are needed when independent teams and scaling are required ([01 · What microservices are](../01-what-are-microservices/overview.en.md)).

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| a modular monolith | simplicity, transactions | single deployment |
| larger services | lower costs | less independent teams |
| small services | maximum independence | costs and chattiness |
| start with a monolith, split as needed | lowers the risk of a boundary mistake | redistribution later |

The trade-off: **independence versus costs**. A service's size is determined by capability and team boundaries, not by the wish to make it "as small as possible".

## Interview questions

## Anti-pattern checklist

1. Any service can be deployed independently of the others.
2. There are no shared databases between services.
3. There are no dependency cycles between services.
4. A typical scenario needs a bounded number of cross-service calls.
5. Every service has an owner, observability and automation.
6. The per-service costs (resources, on-call) are counted when splitting.
7. The reason for moving to microservices is stated and measured.

## Interview questions

<details><summary>1. What is a distributed monolith and how to recognise it?</summary>

A system of services that cannot be deployed independently: a shared database, dependency cycles, coordinated releases. It is recognised by joint releases and change coupling.

</details>

<details><summary>2. Why are nanoservices bad?</summary>

Each service carries fixed costs (deployment, observability, on-call, resources), and smallness breeds chattiness and many interfaces.

</details>

<details><summary>3. Why does chattiness lower availability?</summary>

The availability of a chain is the product of its dependencies' availabilities; a dozen calls lower it noticeably and lengthen the latency tail.

</details>

<details><summary>4. Why is a shared database an anti-pattern?</summary>

The schema becomes a shared contract: a change needs agreement between teams and a coordinated release, and independence is lost.

</details>

<details><summary>5. Why is a shared library with business logic harmful?</summary>

Any change to it requires releasing all consumers: hidden coupling and coordinated releases.

</details>

<details><summary>6. How to cure a dependency cycle?</summary>

Extract the common part into a separate service, merge the services or replace one of the dependencies with events.

</details>

<details><summary>7. What is the microservice premium?</summary>

The price of complexity paid for independence; it pays off only for a sufficiently complex system and several teams.

</details>

<details><summary>8. Why is moving to microservices "because it is fashionable" dangerous?</summary>

The problem being solved is not named, so the price of complexity is paid without benefit; there is no success criterion.

</details>

<details><summary>9. Gotcha: does coupling vanish if calls are replaced with messages?</summary>

No: waiting goes away but the logical dependency remains; changing an event breaks consumers, and a cycle through events stays a cycle.

</details>

<details><summary>10. Gotcha: can services be too large?</summary>

Yes: a "mini-monolith" with many responsibilities hinders teams; boundaries are defined by capabilities and teams.

</details>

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
