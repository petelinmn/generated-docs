---
title: "A whole-system walkthrough: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# A whole-system walkthrough: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The previous modules examined the patterns one by one. In a real system they work together: a saga without idempotency creates duplicates, events without an outbox get lost, services without observability are unmanageable. The module assembles them in one order model and shows the order of introduction. By the end the reader can:

- trace a request through the system and name the pattern that closes each risk;
- introduce the patterns in a sensible order;
- decide whether microservices are needed in a specific situation.

The module relies on the whole track: boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), communication ([03 · Service communication](../03-communication/overview.en.md)), data ([04 · Data in microservices](../04-data-management/overview.en.md)), the gateway ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)), resilience ([06 · Resilience](../06-resilience/overview.en.md)), sagas ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)), events ([08 · Event-driven architecture](../08-event-driven/overview.en.md)), observability ([09 · Observability](../09-observability/overview.en.md)), security ([10 · Security](../10-security/overview.en.md)), testing ([11 · Testing](../11-testing/overview.en.md)), deployment ([12 · Deployment and releases](../12-deployment/overview.en.md)), migration ([13 · Migration from a monolith](../13-migration/overview.en.md)), the mesh ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)), contracts ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)), organisation ([16 · Organization and ownership](../16-organization/overview.en.md)), anti-patterns ([17 · Anti-patterns](../17-antipatterns/overview.en.md)) and regions ([18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)).

## The online shop system

The track's running example is an online shop: orders, stock, payment, delivery ([01 · What are microservices](../01-what-are-microservices/overview.en.md)). Boundaries follow capabilities ([02 · Decomposition](../02-decomposition/overview.en.md)): checkout, stock, payment. A request goes like this:

```mermaid
flowchart LR
    C[Client] --> GW[Gateway: authentication, idempotency key]
    GW --> O[Orders: saga]
    O --> S[Stock: reserve]
    O --> P[Payment: charge]
    O -->|outbox| B[(Event broker)]
    B --> R[Projection: order reads]
```

Below is a trace of the same path with all the patterns at work.

```mermaid
sequenceDiagram
    participant C as Client
    participant O as Orders: saga
    participant S as Stock
    participant P as Payment
    participant B as Broker
    participant R as Order projection
    C->>O: order a book, key k2
    Note over O: the key is new, correlation id req-2
    O->>S: reserve (req-2)
    S-->>O: done
    O->>P: charge (req-2)
    P-->>O: card declined
    O->>S: compensation: release (req-2)
    O-->>C: order 2 rejected
    C->>O: order a book, key k3
    O->>S: reserve (req-3)
    O->>P: charge (req-3)
    P-->>O: paid
    O->>O: order and event into the outbox
    O-->>C: order 3 confirmed
    O-)B: OrderConfirmed
    B-)R: update the read model
```

Six requests in a row, with 3 books in stock at the start:

| Request | Key | What happened | Response | Stock |
|---|---|---|---|---|
| 1 | `k1` | reserve, charge | order 1 confirmed | 2 |
| 2 | `k1` (retry) | the key is already known | the same response: order 1 | 2 |
| 3 | `k2` | card declined, compensation | order 2 rejected | 2 |
| 4 | `k3` | reserve, charge | order 3 confirmed | 1 |
| 5 | `k4` | reserve, charge | order 4 confirmed | 0 |
| 6 | `k5` | out of stock, payment not called | order 5 rejected | 0 |

The result: three events in the outbox (orders 1, 3, 4) and the same three confirmed orders in the read model.


### Walkthrough

- **Order 1** went through: reserve, charge, confirm. **A repeated request with the same key** returned the earlier result and did not create a second order: that is idempotency ([03 · Communication](../03-communication/overview.en.md)).
- **Order 2**: the card was declined. Stock was reserved and payment failed, so the compensation releases the reservation ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)); the order is rejected and the stock returned.
- **Orders 3 and 4** were confirmed and the stock ran out. **Order 5** was rejected: no goods. Stock is reserved before payment, so no money is taken for goods that do not exist.
- Confirmed orders write events to the `outbox` in the same transaction as the state (3 events). The projection builds a read model from the events: reads lag behind writes but can be rebuilt ([08 · Event-driven architecture](../08-event-driven/overview.en.md)).
- The end-to-end identifier (`req-2` and so on) is passed with every call and lands in every log line, so the whole story of one request is gathered with one filter ([09 · Observability](../09-observability/overview.en.md)). Brokers and services carry the same value in headers.


## Which pattern closes which risk

| Risk | Pattern | Module |
|---|---|---|
| services are coupled, cannot change independently | boundaries by capability, database per service | [02 · Decomposition](../02-decomposition/overview.en.md), [04 · Data in microservices](../04-data-management/overview.en.md) |
| a service is slow or unavailable | timeouts, retries with backoff, circuit breaker | [06 · Resilience](../06-resilience/overview.en.md) |
| an operation across several services | a saga with compensations | [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md) |
| an event lost between the write and publication | outbox | [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md) |
| duplicate messages and retries | idempotent consumers and keys | [03 · Service communication](../03-communication/overview.en.md) |
| cannot tell where it failed | logs, metrics, tracing | [09 · Observability](../09-observability/overview.en.md) |
| an untrusted network | authentication at the entry, authorisation in services, mTLS | [10 · Security](../10-security/overview.en.md) |
| breakage at seams | contract tests | [11 · Testing](../11-testing/overview.en.md) |
| a risky release | canary, feature flags | [12 · Deployment and releases](../12-deployment/overview.en.md) |
| interfaces change | compatible contract evolution | [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md) |
| teams wait for each other | team boundaries = service boundaries | [16 · Organization and ownership](../16-organization/overview.en.md) |

## The order of introduction

Everything need not be introduced at once. A realistic path:

1. A **modular monolith** with clear module boundaries.
2. A **platform**: automated release, logs, metrics, on-call ([09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)).
3. **Extracting the first services** gradually (strangler fig, [13 · Migration from a monolith](../13-migration/overview.en.md)).
4. As it grows: sagas and outbox, contract tests, a gateway, resilience.
5. At large scale: a mesh, regions, FinOps ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md), [18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)).

Each next step is justified only by a problem that has appeared and that it solves.

## Are microservices needed

The questions of the whole track form an order of decisions. It is a heuristic, not a law.

```mermaid
flowchart TD
    A{more than one team and<br/>independent releases needed?} -->|no| M[modular monolith]
    A -->|yes| B{boundaries clear?}
    B -->|no| F[modular monolith first:<br/>find boundaries, then extract]
    B -->|yes| C{platform and operations in place?}
    C -->|no| P[platform first: CI/CD,<br/>observability, on-call]
    C -->|yes| S[microservices,<br/>extracted gradually]
```

| Situation | Recommendation |
|---|---|
| a startup, one team | modular monolith |
| five teams, unclear domain | modular monolith, look for boundaries |
| five teams, clear domain, no platform | platform first |
| twelve teams, clear domain, a platform | microservices gradually (strangler fig) |


### Walkthrough

- A startup with one team stays on a modular monolith.
- Five teams with an unclear domain: first find boundaries inside the monolith, then extract.
- Five teams with a clear domain but no platform: the platform first (delivery, observability, on-call), only then services.
- Twelve teams with a clear domain and a platform: microservices, extracted gradually.
- This is a heuristic: it encodes the questions of the whole track ([01 · What are microservices](../01-what-are-microservices/overview.en.md), [13 · Migration from a monolith](../13-migration/overview.en.md), [16 · Organization and ownership](../16-organization/overview.en.md), [17 · Antipatterns](../17-antipatterns/overview.en.md)) and does not replace analysing the particular situation.


## A scenario: the first twelve months

To see how patterns are introduced over time, let us follow a fictional but typical path of a shop. This illustrates the order of decisions, not a report on a real company.

### Months 1–3: a monolith with modules

One team releases a modular monolith: orders, stock, payment are separate modules with clear interfaces inside. Transactions are ordinary, observability is logs and a few metrics. There are no distributed-system patterns and they are not needed: operations are atomic, there is one release. The team learns to identify boundaries by capability ([02 · Decomposition](../02-decomposition/overview.en.md)).

### Months 4–6: growth and a platform

There are three teams now and releases get in each other's way. The decision is not microservices at once but a platform: automated release, structured logs, metrics with percentiles, on-call ([09 · Observability](../09-observability/overview.en.md), [12 · Deployment and releases](../12-deployment/overview.en.md)). They measure the share of releases with several teams and the time from commit to production. The monolith's modules confirm the boundaries: changes mostly touch one module.

### Months 7–9: the first services

Reviews and mailings are extracted from the monolith: weakly coupled parts ([13 · Migration from a monolith](../13-migration/overview.en.md)). A gateway, a database per service, timeouts and retries and contract tests at the first seams appear ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md), [06 · Resilience](../06-resilience/overview.en.md), [11 · Testing](../11-testing/overview.en.md)). The team meets eventual consistency and idempotency for the first time ([03 · Service communication](../03-communication/overview.en.md)).

### Months 10–12: consistency and releases

Checkout touches several services, so a saga with compensations and an outbox are introduced ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)). Releases become canary, risky features are hidden behind flags ([12 · Deployment and releases](../12-deployment/overview.en.md)). Event contracts pass compatibility checks ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)). Team boundaries are fitted to services ([16 · Organization and ownership](../16-organization/overview.en.md)).

### What was not introduced and why

| What | Why it is not needed at this stage |
|---|---|
| a service mesh | few services and languages, libraries cope ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)) |
| several regions | customers are near, the availability requirement is moderate ([18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)) |
| event sourcing | no domain where history is valuable in itself ([08 · Event-driven architecture](../08-event-driven/overview.en.md)) |
| extracting the core (orders and payment) | boundaries are still being refined, the risk is maximal |

### Which questions were asked at each step

1. Which problem are we solving now?
2. What is the simplest technique that solves it?
3. What must be in place beforehand (a platform, monitoring)?
4. How will we know it got better?
5. How to roll back if not?

### Why this path is sustainable

Each step solves a problem already felt, is released in small portions and is accompanied by measurement. The team accumulates experience along with complexity. No patterns appear "for growth" that cost money and give no benefit. And there is no "migration moment": the system evolves continuously ([13 · Migration from a monolith](../13-migration/overview.en.md), [17 · Anti-patterns](../17-antipatterns/overview.en.md)).

### What this path teaches

Microservices are not a goal but a means to remove specific limitations. The path from a monolith to services consists of decisions that can be justified, measured and, if necessary, undone. If at some point the monolith has stopped hindering, further splitting is not required.

## When to use

| Situation | What to do |
|---|---|
| one team, no need for independent releases | a modular monolith |
| several teams hinder each other | look for boundaries, build a platform, extract |
| an operation across several services must be arranged | a saga, outbox, idempotency |
| you need to know where it failed | logs with a shared id, metrics, tracing |
| not suitable: copying the architecture of a large company | its problems and resources are not yours |

Comparison of architecture approaches:

| Criterion | Modular monolith | Microservices | Distributed monolith |
|---|---|---|---|
| independent teams | limited | yes | no |
| operational complexity | low | high | high |
| consistency | transactions | sagas, eventual | mixed |
| when appropriate | small and medium teams | many teams, clear boundaries | almost never |

## Try it yourself

1. In the order trace the client repeats the first request but with a new key (`k1-retry`). What happens to the stock and the events?
2. In the architecture decision diagram: 8 teams, a clear domain, a platform, but independent releases are not needed. What is the recommendation?
3. What changes in the trace of order 2 if the payment succeeds?

<details><summary>Answers</summary>

1. A second order is created, the stock drops by one more, a second event appears: without the same key the system cannot tell a retry from a new order. So the client must create the key and resend it unchanged.
2. A modular monolith: independent releases are not needed, so there is no reason to pay for distribution.
3. There is no compensation: after the charge come the event in the outbox and the order confirmation.

</details>


## Common beginner mistakes

- ❌ Introducing all the patterns at once.
- ❌ Copying the architecture of a large company.
- ❌ Starting with technology instead of boundaries by capability.
- ❌ Building services without a platform and observability.
- ❌ Not checking that teams and boundaries match.

## Summary

- Patterns work together: each closes a risk arising from another.
- An operation across several services: a saga, idempotency, outbox.
- Observability and security are part of the system, not an add-on.
- Patterns are introduced as needed: monolith, platform, extraction, scale.
- Microservices are justified by many teams, clear boundaries and a mature platform.

**Next:** consolidation — the quiz and exercises of this module; then it is worth returning to the [track overview](../../overview.en.md) and going through the material where there are gaps.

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
