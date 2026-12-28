---
title: "A whole-system walkthrough"
lang: en
track: microservices
kind: module
doc: overview
slug: 19-case-study
part: 3
levels: [1, 2, 3, 4]
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# A whole-system walkthrough

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The final module assembles the track's patterns into one online shop system: boundaries by capability, a gateway, a saga with compensations, idempotency, an outbox, a read projection, an end-to-end request id. Then it shows the order of introducing the patterns and a decision heuristic: when a modular monolith is enough, when a platform is needed, and when microservices are justified.

## Key ideas

- Patterns work together: each closes a risk created by another.
- Start with boundaries by business capability, not with technology.
- An operation across several services is a saga with compensations and idempotent steps.
- Events are published through an outbox; reads are built by projections.
- An end-to-end request id and metrics make the system understandable.
- Patterns are introduced as needed, not all at once.
- A selection heuristic: first a monolith with modules, a platform, then extracting services.

## Minimal example

The path of an order showing idempotency, a saga with compensation, the outbox and a projection.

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


## When to use and when not

- ✅ Assess a whole system by risks and the patterns that close them.
- ✅ Introduce patterns in order of team and platform maturity.
- ❌ Do not copy the architecture of a large company: its problems are not yours.
- ❌ Do not introduce patterns without the risk they close.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | an end-to-end order model, the order of introducing patterns, a selection heuristic |
| [2. Advanced](advanced.en.md) | a "risk → pattern → module" map, maturity stages |
| [3. Expert](expert.en.md) | whole-system decisions and trade-offs, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: multiple regions and cost](../18-multi-region-and-cost/overview.en.md)
- [Track overview](../../../microservices/overview.en.md)
- [System design: architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
