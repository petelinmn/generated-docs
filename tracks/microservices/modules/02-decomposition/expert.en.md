---
title: "Decomposition: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 02-decomposition
part: 1
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Decomposition: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: what makes a boundary stable

A boundary is stable if three conditions hold:

1. **High internal cohesion**: what changes together lives together.
2. **Low external coupling**: the contract is narrow and changes rarely.
3. **Fit with the organization**: the boundary has an owner who can change it without anyone else's permission.

The first two are measurable: internal cohesion is the share of operations inside the service (in the basics example: 4 of 8), external coupling is the number of operations across the boundary and joint changes. The third is checked with the question "who can change this service without coordination".

## Reference

| Cutting criterion | Source | Strength | Weakness |
|---|---|---|---|
| business capability | the company's capability map | stable over time | needs understanding of the business |
| DDD subdomain | domain analysis | separates core from secondary | experts are needed |
| team | org structure | implements Conway's law | boundaries age with the org structure |
| load | metrics | solves a scale problem | does not reflect the business |
| volatility | change history | separates fast-changing from stable | after the fact |
| security and compliance | regulator requirements | isolates sensitive data | sometimes cuts business logic |

## Gotchas

### Boundaries "by data" instead of "by behavior"

Data is convenient to group by tables, but behavior (operations) matters more: tables that are always read together form one capability regardless of their names. The basics method is to look at operations, not at the schema.

### One context is not one service

A context may be implemented by several services (for example read and write separately), but not the other way around: one service with two contexts becomes a place of disputes. A context boundary is the minimum service boundary, not the maximum.

### Sampling effect

Change coupling on a small sample lies: in the example `catalog+search` shows 100 % from a single change. A threshold on the number of changes and a sufficient period are needed; otherwise the metric creates false alarms.

### A joint change that is necessary

Sometimes joint changes are legitimate: changing an event schema touches both the publisher and consumers. This is not a boundary mistake but the price of a contract; it is reduced by compatible versioning (see 15 · Versioning and contract evolution).

### Moving a boundary after launch

Data and contracts have already grown onto the boundary: moving it means migrating data and supporting two API versions in parallel. So the first boundaries are drawn larger, and division is postponed until the reasons are clear.

## Trade-offs and alternatives

| Alternative | When it fits |
|---|---|
| modular monolith | boundaries are unclear or the team is small |
| "macroservices" by contexts | teams are large, contexts are clear |
| services by teams | the org structure is already built around capabilities |
| event-triggered functions (serverless) | sporadic load, boundaries by triggers |

The basic trade-off: **an early cut is cheap to fix but probably wrong; a late one is accurate but expensive to move**. The practice is to start in a modular monolith and extract services when boundaries are confirmed by operations and history.

## Boundary review checklist

1. Every service is named after a business capability, not a technology or a table.
2. Most operations are handled entirely by one service.
3. A service's data is not read by others directly; shared fields are identifiers.
4. The same term does not mean different things inside one service.
5. Joint changes of two services are rare; frequent ones are a reason to merge or revisit the boundary.
6. A service has one owning team, and a typical change needs no coordination.
7. Boundaries are confirmed by operations and change history, not only by a schema.

## Interview questions

<details><summary>1. How is a cut by business capability better than a cut by entities?</summary>

Capabilities are stable and combine data and behavior: most operations stay inside one service. A cut by entities gives nano-services, and each operation becomes a chain of calls (in the example: no operation inside one service versus 4 of 8).

</details>

<details><summary>2. What is a bounded context and how is it related to a service boundary?</summary>

An area inside which the model and terms have one meaning. A context boundary is the minimum service boundary: one context can be implemented by several services, but one service must not contain two contexts.

</details>

<details><summary>3. How to tell a boundary is wrong?</summary>

Services often change together, constantly call each other, reference each other in a cycle, argue about the meaning of one term. It can be measured by the share of operations inside a service and by change coupling.

</details>

<details><summary>4. What is an anti-corruption layer for?</summary>

It translates a foreign or legacy model into your own so that its terms and mistakes do not penetrate the context. Especially useful when integrating with legacy systems and during migration from a monolith.

</details>

<details><summary>5. Why is a shared kernel dangerous?</summary>

Two contexts share code and model, so their releases are coupled: a change to the shared piece needs coordination and updating both. The option is acceptable for a small, rarely changing fragment within one team.

</details>

<details><summary>6. Trick: with 100 % change coupling between two services, must they be merged?</summary>

Not always. First check the sample size and period: 100 % from one change means nothing. If the regularity is stable, the options are to merge the services or to narrow and stabilize the contract.

</details>

<details><summary>7. How big should a microservice be?</summary>

Size is defined by three properties: the service fits in one team's head, a typical change stays inside it, and it can be rewritten in reasonable time. Lines of code are a poor criterion.

</details>

<details><summary>8. How do subdomains influence "build or buy"?</summary>

The core is built in-house with the best people, supporting functions are made simpler, generic ones (authentication, email, a payment gateway) are bought or taken ready.

</details>

<details><summary>9. What to do if boundaries are unclear but a decision is needed?</summary>

Start with a modular monolith and large contexts, collect data about operations and changes, extract services when boundaries are confirmed. A mistake in a monolith is cheaper to fix.

</details>

<details><summary>10. Trick: "every service should have its own entity and CRUD". True?</summary>

No, that is a cut by entities. A service is built around a capability and the operations on it; CRUD over a table without business operations is a sign of a nano-service.

</details>

## Related materials

- [Previous module: what microservices are](../01-what-are-microservices/overview.en.md)
- Next module: 03 · Service communication
- [Architecture styles: DDD and the context map](../../../system-design/modules/11-architecture-styles/expert.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Evans. Domain-Driven Design Reference](https://www.domainlanguage.com/ddd/reference/)
- [Microservices.io. Decompose by business capability](https://microservices.io/patterns/decomposition/decompose-by-business-capability.html)
- [Microservices.io. Decompose by subdomain](https://microservices.io/patterns/decomposition/decompose-by-subdomain.html)
- [Microsoft. Identify microservice boundaries](https://learn.microsoft.com/azure/architecture/microservices/model/microservice-boundaries)
