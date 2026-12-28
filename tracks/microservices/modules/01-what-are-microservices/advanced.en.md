---
title: "What microservices are: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 01-what-are-microservices
part: 1
tags: [microservices, conway-law, distributed-monolith, fallacies, decision]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# What microservices are: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics level](basics.en.md): three ways to organize, the price of the network, when to choose what.

## The yes-or-no decision: questions before the cut

Microservices are chosen not by taste but by answers to several questions. Every "no" is an argument for a modular monolith.

| Question | If "no" |
|---|---|
| Are there several teams cramped in one release cycle? | the gain of independent releases is not needed |
| Are the domain boundaries stable and clear? | the cut will have to be redone |
| Is deployment fully automated (CI/CD)? | each service multiplies manual work |
| Are there centralized logs, metrics and tracing? | a failure in a chain cannot be found |
| Can the team work with eventual consistency? | data will "break" in non-obvious ways |
| Are there on-call rotations and incident processes? | outages will be long |

A practical rule often called **monolith first**: start with a monolith (preferably modular) and extract services when the pain is concrete and measurable: releases block each other, one part needs a different scale, the team has grown.

## The distributed monolith

A **distributed monolith** is the worst outcome: the system is cut into services, but they stay tightly coupled. One cannot be deployed without the others and a change in one breaks the rest, yet the price of the network is paid in full. Signs:

- releases are coordinated between teams ("we all ship on Friday");
- several services read one database or the same tables;
- long chains of synchronous calls and cycles between services;
- a shared library with business logic that has to be updated everywhere at once;
- changing a field in one API requires edits in ten places.

Some signs are visible on the graph of synchronous calls: cycles and the length of the longest chain.

```mermaid
flowchart LR
    G[gateway] --> O[orders]
    O --> S[stock]
    O --> P[payment]
    O --> C[customers]
    P --> C
    C -->|closes the cycle| O
    S --> K[catalog]
```

| Graph | What is visible | Longest chain |
|---|---|---|
| the gateway calls orders and catalog, no further calls | no cycles | 2 services |
| the diagram | cycle `orders → payment → customers → orders` | undefined: a cycle |
| the diagram without the `customers → orders` call | no cycles | 4 services: gateway → orders → stock → catalog |


### Walk-through

- With no cycles and a two-link chain, any service can be restarted without bringing up the others in a circle.
- The cycle `orders → payment → customers → orders` means that none of the three services can be started, tested or deployed without the other two: it is one component cut by the network.
- After removing the reverse dependency there is no cycle, but the chain still has four links: delays add up and availabilities multiply. The next step is to remove synchronous calls where acceptable and replace them with events ([communication](../03-communication/overview.en.md)).

In a real system the graph is built from tracing data or configuration and searched for cycles, depth and "stars" — services that almost everything depends on.


## Conway's law

**Conway's law:** an organization that designs a system produces a design that copies its communication structure. If three teams write a compiler, the result is a three-pass compiler. Consequences for microservices:

- a service should match the team that owns it, not the other way around: a service without an owner degrades;
- if teams are organized by technology (frontend, backend, database), business-aligned microservices will not emerge: every change will pass through three teams;
- the **inverse Conway maneuver**: first change the team structure to match the desired architecture, then write the code.

More in the module on organization.

## Distributed-systems fallacies applied to services

The classic list of "eight fallacies" ([Deutsch](https://en.wikipedia.org/wiki/Fallacies_of_distributed_computing)) maps well onto microservices:

| Fallacy | How it shows up |
|---|---|
| the network is reliable | a call without a timeout and retry hangs or fails |
| latency is zero | a chain of 10 calls slows down the page |
| bandwidth is infinite | passing large objects between services clogs the channel |
| the network is secure | traffic between services without encryption or authentication |
| topology does not change | service addresses are hard-coded |
| there is one administrator | dozens of teams update services on their own schedule |
| transport cost is zero | serialization and network cost CPU and money |
| the network is homogeneous | different protocol and library versions in different services |

For each fallacy the track has a pattern: resilience, service discovery, security, versioning.

## Cost in money and people

Microservices do not pay off immediately. Direct costs include:

- **infrastructure:** each service needs at least several instances, a balancer, a database, monitoring; in total more than a monolith with the same load;
- **platform:** CI/CD, an image registry, an orchestrator, a gateway, a service mesh — often a whole platform team;
- **cognitive load:** a developer must understand not only their service but also contracts, dependencies and ways of debugging in production;
- **coordination time:** every contract change is a negotiation between teams.

If these costs exceed the gain from independent releases and scaling, the system as a whole loses to a monolith. Simple metrics can measure it: release frequency and duration, share of failures at release, lead time for a change before and after the cut.

## A modular monolith as a goal, not an intermediate step

For many products a modular monolith is the end point, not a stage. It gives most of the discipline (boundaries, data ownership, interfaces) at zero price of the network. Boundary checks can be automated: architecture tests (for example, banning direct imports between modules) in CI keep modules from growing together. If a service has to be extracted later, the boundary has already been proven in production.

## When to use

| Situation | Approach |
|---|---|
| a large organization, dozens of teams | microservices along team boundaries, with a platform |
| a small organization, one product | a modular monolith |
| one "hot" component with separate load requirements | a monolith plus a dedicated service for it |
| regular mass coordinated releases across services | not suitable: a sign of a distributed monolith, restore boundaries or merge services |
| data needs strict consistency within one operation | do not cut this operation between services |

## Try it yourself

1. A "catalog → gateway" call is added to the graph from the distributed monolith section. What changes?
2. What limit on synchronous chain length would you set and why that one?
3. Three teams: "UI", "logic", "data". Which architecture does Conway's law predict?

<details><summary>Answers</summary>

1. A second cycle appears: `gateway → orders → stock → catalog → gateway`. A check usually reports one cycle at a time, so after a fix it is repeated until no cycles remain.
2. For example 3–4: longer means availability and latency degrade noticeably. The limit is chosen from the budget: 5 links at 99.9% give 99.5%.
3. Horizontal layers: a UI service, a logic service, a data service. Any business change touches all three teams, which is a distributed monolith.

</details>


## Common mistakes

- ❌ Deciding on microservices by fashion, without assessing teams and infrastructure.
- ❌ Leaving cycles between services "for later".
- ❌ Measuring success by the number of services rather than by the frequency of safe releases.
- ❌ Extracting a shared library with business logic: versions diverge and services end up coupled.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/advanced.en.md)
- [Reliability](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- Organization and ownership
- Anti-patterns

## Sources

- [Conway. How Do Committees Invent?](https://www.melconway.com/Home/Committees_Paper.html)
- [Fowler. MonolithFirst](https://martinfowler.com/bliki/MonolithFirst.html)
- [Fallacies of distributed computing](https://en.wikipedia.org/wiki/Fallacies_of_distributed_computing)
