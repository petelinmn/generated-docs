---
title: "A whole-system walkthrough: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# A whole-system walkthrough: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: why the patterns are linked

Microservices replace in-process calls with network ones. A chain of consequences follows: the network is unreliable, so timeouts and retries are needed ([06 · Resilience](../06-resilience/overview.en.md)); retries duplicate messages, so idempotency is needed ([03 · Service communication](../03-communication/overview.en.md)); there is no shared transaction, so sagas and eventual consistency are needed ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)); events must be published reliably, so an outbox; state is scattered, so observability is needed ([09 · Observability](../09-observability/overview.en.md)); there are many boundaries, so contracts and compatible evolution ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md), [11 · Testing](../11-testing/overview.en.md)); the release frequency grows, so gradual strategies ([12 · Deployment and releases](../12-deployment/overview.en.md)); and teams operate all this ([16 · Organization and ownership](../16-organization/overview.en.md)). The patterns are not independent: each is introduced as an answer to a problem created by a previous decision.

## Reference: the track's patterns

| Pattern | Essence | Module |
|---|---|---|
| decomposition by capability | boundaries by business function | [02 · Decomposition](../02-decomposition/overview.en.md) |
| database per service | data belongs to one service | [04 · Data in microservices](../04-data-management/overview.en.md) |
| API gateway, BFF | a single entry, adaptation to the client | [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md) |
| circuit breaker, bulkhead, retry | call resilience | [06 · Resilience](../06-resilience/overview.en.md) |
| saga, outbox/inbox | consistency and reliable events | [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md) |
| event sourcing, CQRS | an event log, separate models | [08 · Event-driven architecture](../08-event-driven/overview.en.md) |
| correlation id, tracing, SLO | observability | [09 · Observability](../09-observability/overview.en.md) |
| zero trust, mTLS, tokens | security | [10 · Security](../10-security/overview.en.md) |
| contract tests | compatibility at seams | [11 · Testing](../11-testing/overview.en.md) |
| canary, blue-green, flags | safe release | [12 · Deployment and releases](../12-deployment/overview.en.md) |
| strangler fig, ACL | migration from a monolith | [13 · Migration from a monolith](../13-migration/overview.en.md) |
| sidecar, mesh | cross-cutting concerns in a proxy | [14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md) |
| tolerant reader, expand/contract | contract evolution | [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md) |
| Conway, Team Topologies | organisation | [16 · Organization and ownership](../16-organization/overview.en.md) |

## Gotchas

### A pattern as a goal

Patterns solve problems; they do not decorate an architecture. Sagas without multi-service operations, an outbox without events, a mesh with three services are costs without benefit ([17 · Anti-patterns](../17-antipatterns/overview.en.md)).

### Complexity accumulates

Each pattern is simple, their sum is not. A system's complexity budget is bounded by the team's capabilities ([16 · Organization and ownership](../16-organization/overview.en.md)).

### Consistency "later"

Postponing the question "what happens on failure" leads to duplicates and data loss, which are the costliest to fix late. Sagas, idempotency and outbox are built in before release ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).

### Operation as part of design

If the questions "where did it fail", "who is on call", "how to roll back" cannot be answered, the architecture is not ready, however beautiful the diagrams look.

### Knowledge goes stale

Versions of platforms and tools change. The behaviour of real systems (cloud gateways, a mesh, brokers) must be checked against the documentation of the version you use.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| a modular monolith | simplicity, transactions, cheap operation | single deployment, shared load |
| microservices | independence of teams and scale | the complexity of a distributed system |
| services + events | loose coupling, read scale | eventual consistency |
| serverless functions | zero administration | limits, platform lock-in |

The trade-off: **independence and scale versus complexity**. The right answer almost always begins with the question "which problem are we solving" ([01 · What microservices are](../01-what-are-microservices/overview.en.md)).

## Interview questions

## Final architecture checklist

1. Service boundaries follow business capabilities and match teams.
2. Every operation across several services is a saga with compensations and idempotent steps.
3. Events are published through an outbox, consumers are idempotent.
4. There is a gateway and call resilience (timeouts, retries with backoff, a circuit breaker).
5. There are logs with an end-to-end id, metrics with percentiles and tracing.
6. There is security at the entry, authorisation in services, secrets in a vault.
7. Releases are gradual, contracts are verified, deprecation follows a procedure.

## Interview questions

<details><summary>1. What step should the move to microservices start with?</summary>

With a modular monolith with clear boundaries and a platform (release, logs, metrics, on-call), then gradual extraction of services starting with the most suitable part.

</details>

<details><summary>2. Which patterns are needed for an operation across several services?</summary>

A saga with compensations, idempotent steps and consumers, a transactional outbox for events, an end-to-end identifier for observability.

</details>

<details><summary>3. Why an idempotency key in a request?</summary>

A repeat with the same key returns the first result and creates no duplicate; without it a network retry creates a second order.

</details>

<details><summary>4. How to choose between orchestration and choreography?</summary>

By the number of steps and participants: choreography suits simple 2–4 steps, orchestration suits long processes with branching and timeouts.

</details>

<details><summary>5. When are microservices not needed?</summary>

When there is one team, no need for independent releases or scaling, the boundaries are unclear or there is no platform; a modular monolith fits.

</details>

<details><summary>6. Which metrics show the health of an architecture?</summary>

The share of releases and changes touching several services or teams, lead time from commit to production, the number of calls in a scenario, cost per service.

</details>

<details><summary>7. Why are the microservice patterns linked to each other?</summary>

Each answers a problem created by the previous decision: the network is unreliable → retries → duplicates → idempotency; no shared transaction → sagas → outbox.

</details>

<details><summary>8. How to carry out a migration from a monolith?</summary>

Gradually: a facade (strangler fig), an anti-corruption layer, branch by abstraction with shadow mode, data last.

</details>

<details><summary>9. Gotcha: is it enough to introduce all the track's patterns for the system to be good?</summary>

No: patterns solve specific problems; extra ones add costs. Boundaries by capability, teams, observability and operation are needed.

</details>

<details><summary>10. Gotcha: can the consistency question be postponed "for later"?</summary>

It is the costliest debt: duplicates and data loss are hard to fix after release; sagas, idempotency and an outbox are built in beforehand.

</details>

## Related materials

- [Previous module: multiple regions and cost](../18-multi-region-and-cost/overview.en.md)
- [Track overview](../../../microservices/overview.en.md)
- [System design: architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Microsoft. Microservices architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/microservices)
- [Martin Fowler. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microservices.io. Pattern language](https://microservices.io/patterns/index.html)
- [Sam Newman. Building Microservices (2nd ed.), O'Reilly 2021](https://www.oreilly.com/library/view/building-microservices-2nd/9781492034018/)
