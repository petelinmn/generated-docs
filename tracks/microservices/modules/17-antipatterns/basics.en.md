---
title: "Microservices anti-patterns: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Microservices anti-patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Every anti-pattern in this module is someone's real failure. It is useful to know them in advance: most repeat. By the end the reader can:

- recognise a distributed monolith by concrete signs;
- assess the price of splitting services;
- explain why chattiness and call chains lower availability;
- tell a symptom from a cause.

The module relies on the definition of microservices ([01 · What microservices are](../01-what-are-microservices/overview.en.md)), boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), data ([04 · Data in microservices](../04-data-management/overview.en.md)) and organisation ([16 · Organization and ownership](../16-organization/overview.en.md)).

## The distributed monolith

The main antipattern: the system is split into networked services, but the services **cannot be deployed independently**: they have a shared database, cyclic dependencies or a shared release. You get a monolith with network costs.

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


### Walkthrough

- The cycle `orders → payment → customers → orders`: none of these services can be released without the others, since each depends on them.
- `orders` and `payment` use one database (`db1`): a schema change touches both and needs a coordinated release.
- Signs of a distributed monolith: coordinated releases, a shared data schema, dependency cycles. They are cured by revisiting boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)) and data ([04 · Data in microservices](../04-data-management/overview.en.md)), not by adding infrastructure.


## Chattiness

If one scenario needs many small calls, latency and the chance of failure add up.

Assumptions: one call takes 15 ms, each service is 99.9% available.

```mermaid
flowchart LR
    U[screen] --> A[12 small calls]
    U2[screen] --> B[3 larger calls]
```

| Variant | Calls | Latency | Availability |
|---|---|---|---|
| nano services, sequential | 12 | 180 ms | about 98.81% |
| nano services, four parallel groups | 12 | 45 ms | about 98.81% |
| coarser services, sequential | 3 | 45 ms | about 99.70% |


### Walkthrough

- Twelve sequential calls give 180 ms of latency and 98.81% availability (each dependency 99.9%), as in the chain calculation of [01 · What are microservices](../01-what-are-microservices/overview.en.md).
- Parallel calls (4 groups) bring latency back to 45 ms, but availability stays the same: all 12 dependencies are still needed.
- Coarsening the services to 3 calls improves both latency (45 ms) and availability (99.70%). The latency per call is an assumption: measure it in a real system ([09 · Observability](../09-observability/overview.en.md)).
- The cure: merge services that are always called together, use aggregation ([04 · Data in microservices](../04-data-management/overview.en.md)) or asynchronous data replication.


## Services that are too small

The other extreme: a service per entity or function (nano services). Each service means deployment, observability, on-call, security and fixed resources.

A rough calculation: 2 instances per service, 150 MB of fixed overhead per instance (runtime, sidecar, agents), the business logic itself needs 2 GB per replica of the whole system.

```mermaid
flowchart LR
    W[useful memory: 4 GB<br/>independent of the split] --- O[overhead:<br/>services × 2 × 150 MB]
```

| Services | Total memory | Share of overhead |
|---|---|---|
| 5 | 5.4 GB | 27% |
| 20 | 9.8 GB | 60% |
| 100 | 33.2 GB | 88% |


### Walkthrough

- The useful work (2 GB per replica) is the same. Five services spend 27% of resources on fixed overhead, twenty 60%, a hundred 88%.
- The overhead figure (150 MB per instance) is arbitrary, but the pattern is general: the more services, the larger the share that goes to overhead.
- Besides resources, organizational costs grow: more interfaces, approvals and on-call duty ([16 · Organization and ownership](../16-organization/overview.en.md)).


## A catalogue of typical mistakes

| Anti-pattern | Sign | Treatment |
|---|---|---|
| distributed monolith | coordinated releases, shared schema, cycles | revise boundaries and data |
| nanoservices | many services, little logic, chattiness | merge by capability ([02 · Decomposition](../02-decomposition/overview.en.md)) |
| a shared database | a schema change needs several teams | database per service, events ([04 · Data in microservices](../04-data-management/overview.en.md)) |
| chains of synchronous calls | low availability, high latency tail | asynchrony, cache, merging ([03 · Service communication](../03-communication/overview.en.md)) |
| services without an owner | nobody is on call or updates | an owner and a catalogue ([16 · Organization and ownership](../16-organization/overview.en.md)) |
| a shared library with business logic | updating it needs a release of all | libraries only for technical tasks |
| moving "by fashion" | the problem being solved is not named | state a goal and metrics ([01 · What microservices are](../01-what-are-microservices/overview.en.md)) |
| no observability | the cause of a failure cannot be found | logs, metrics, tracing ([09 · Observability](../09-observability/overview.en.md)) |

## A scenario: auditing a system for anti-patterns

A manager asks to assess whether the shop's system has turned into a distributed monolith. Let us run the audit step by step.

### Step 1. Asking the teams

We ask each team short questions:

- Can you release your service today without warning others?
- How many services did your last feature touch?
- Which services read or write your database?
- Who is on call for your service at night?

Answers "no", "four", "three services" and "we do not know" are warning signs.

### Step 2. Data from repositories and releases

From the release history we count the share of releases touching several services. From the change history we look for services that change together ([02 · Decomposition](../02-decomposition/overview.en.md)). If orders and payment change together in most cases, the boundary is probably drawn wrongly.

### Step 3. Data from traces

From traces ([09 · Observability](../09-observability/overview.en.md)) we look at how many calls a typical scenario has and how deep the chain is. A checkout scenario with fourteen calls and a chain of six services is a candidate for revision: the availability of a chain is the product of the availabilities of its links ([01 · What microservices are](../01-what-are-microservices/overview.en.md)).

### Step 4. Data from infrastructure

We check for shared databases, shared queues without an owner and shared libraries with business logic. We build a dependency graph and look for cycles. We count resources per service: many small services with little useful work are a sign of nanoservices.

### Step 5. Priorities

Not every problem found is worth fixing. Priority criteria:

| Criterion | Question |
|---|---|
| pain | how much the problem slows teams and harms users |
| frequency | how often it shows up |
| cost of the fix | how much revising boundaries and data costs |
| risk | whether it can be fixed gradually |

Expensive problems with little pain are postponed, cheap and painful ones are fixed at once.

### Step 6. A plan

For example: merge two nanoservices into one; replace a shared database with events and a data replica; extract the common functionality that creates a cycle; remove a shared business-logic library by turning it into a service.

### What not to do

Do not add infrastructure instead of fixing boundaries: a service mesh, extra caches and retries do not solve coupling. Do not rewrite everything at once: the revision goes in small steps with measurement of the result ([13 · Migration from a monolith](../13-migration/overview.en.md)). Do not look for the guilty: anti-patterns arise from reasonable decisions made under other conditions.

### How not to return to the problems

Fix the principles automatically: a dependency cycle check in the build, a ban on direct access to other services' databases, a limit on call chain length in architecture review, a regular review of joint release metrics. Control at the process level is more reliable than appeals to "remember the boundaries".

## A scenario: how to tell an anti-pattern from a reasonable compromise

Not every shared database and not every synchronous call is a mistake. An anti-pattern is defined not by appearance but by consequences. Let us see how to tell one from the other with examples from the shop.

### Example 1. Two services write to one table

It looks like a shared database. Let us check the consequences: can the table structure be changed without coordinating with the other team? Must the services be released together? Who is responsible for the write rules? If the answer to all questions is "no, approvals are needed", it is an anti-pattern. If the table belongs to one service and the second only reads its view fixed by a contract, it is an acceptable compromise for the duration of a migration.

### Example 2. A chain of four synchronous calls

Four alone is not a diagnosis. We look: what happens when the last link fails? Are there timeouts and fallback behaviour? What share of requests goes through this chain? A rare internal report can tolerate a chain, checkout cannot.

### Example 3. Many small services

Twenty services are not necessarily nanoservices. The sign of trouble is not the number but the ratio of useful work to overhead: every service requires a release, monitoring, on-call, a place in the documentation. If a service does almost nothing and always changes together with a neighbour, it should be merged.

### Diagnostic questions

| Question | Warning answer |
|---|---|
| can the service be released independently | no, it must be coordinated with several teams |
| who owns the data | several services write to one place |
| what happens when a dependency fails | this service fails too with no fallback behaviour |
| how many services does a typical change touch | more than two or three |
| can the service be tested separately | no, a full environment is needed |

### How to make the decision

One warning answer is a reason to look closer, several are a reason to plan a fix. The decision is recorded: what was found, how it harms, what a fix costs, when we return to the question. An acceptable compromise is recorded with a condition for review: this way it does not turn into a permanent problem unnoticed. A missing record is also a signal: if nobody remembers why it was done this way, most likely it is not a decision but an accumulated accident.

## When to use

| Situation | What to do |
|---|---|
| releases have to be coordinated | look for shared databases, cycles, shared libraries |
| a scenario needs a dozen calls | merge services or aggregate |
| more resources go to overhead than to useful work | merge small services |
| the team is small | consider a modular monolith |
| not suitable: treating boundaries with infrastructure | the problem remains |

Comparison of approaches:

| Criterion | A distributed monolith | A modular monolith | Well-made microservices |
|---|---|---|---|
| independent releases | no | no (one release) | yes |
| network costs | yes | no | yes |
| operational complexity | high | low | high |
| benefit | none | simplicity | team independence |

## Try it yourself

1. In the chattiness calculation the availability of each dependency is raised to 99.99%. What is the availability of 12 calls?
2. The dependency `customers → orders` is removed from the distributed monolith diagram. What signs of coupling remain?
3. In the cost calculation one replica is used instead of two, and the business logic then needs half the memory too. Does the overhead share change?

<details><summary>Answers</summary>

1. About 99.88%: with 12 dependencies the losses add up, though less than at 99.9%.
2. The cycle disappears, but the shared database `db1` of `orders` and `payment` remains.
3. No (27%, 60%, 88%); the total halves: both overhead and useful memory are proportional to the number of replicas.

</details>


## Common beginner mistakes

- ❌ Taking any set of services for a microservice architecture.
- ❌ Splitting by entity instead of by capability.
- ❌ Leaving a shared database "temporarily".
- ❌ Curing coupling with a service mesh and other infrastructure.
- ❌ Not measuring the cost per service.

## Summary

- A distributed monolith: services cannot be released independently.
- Chattiness and call chains lower availability and raise latency.
- Services that are too small drown in fixed costs.
- The cure is revising boundaries and data, not infrastructure.
- Every splitting step must be backed by a benefit.

**Next:** how to scale a system across several regions and count the cost is in module [18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md).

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
