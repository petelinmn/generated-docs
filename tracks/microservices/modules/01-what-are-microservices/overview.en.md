---
title: "What microservices are"
lang: en
track: microservices
kind: module
doc: overview
slug: 01-what-are-microservices
part: 1
levels: [1, 2, 3, 4]
tags: [microservices, monolith, modular-monolith, independent-deployment, distributed-monolith, conway-law]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# What microservices are

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Microservices are small services built around business capabilities that own their data, are deployed independently and talk over the network. The gain is independent releases and scaling with several teams; the price is losing the shared transaction, multiplied unavailability and latency, and operational complexity. A modular monolith often gives most of the discipline without this price.

## Key ideas

- Three ways to organize: monolith, modular monolith, microservices; they differ in the unit of deployment, data ownership and the way parts communicate.
- A monolith gives one transaction; between services sagas and compensations replace it.
- Chain availability is the product of availabilities: five services at 99.9 % give ≈99.5 %.
- The gain is organizational: independent releases, scaling, fault isolation.
- A distributed monolith is the worst outcome: the network price is paid, independence is absent.
- Conway's law: service boundaries copy team boundaries.
- Tail latency accumulates: 100 calls with a 1 % p99 each give a slow request 63 % of the time.

## Minimal example

An order passes through five services in a chain, each 99.9% available:

```mermaid
flowchart LR
    A[gateway] --> B[orders] --> C[stock] --> D[payment] --> E[delivery]
```

The request succeeds only when all five are available: `0.999^5 ≈ 99.50%`, which is about five times the downtime of a single service.


## When to use and when not

- ✅ Several teams get in each other's way in one release cycle, domain boundaries are stable, automation and observability exist.
- ✅ Parts of the system are loaded by orders of magnitude differently or need different availability.
- ❌ A small team, the product is looking for a market, boundaries are unclear: a monolith or a modular monolith.
- ❌ No CI/CD, monitoring or on-call: infrastructure first.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | three ways to organize, the price of the network step by step, the gain, when to choose |
| [2. Advanced](advanced.en.md) | questions before deciding, the distributed monolith, Conway's law, cost |
| [3. Expert](expert.en.md) | kinds of coupling, reference, tail latency, review checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- Next module: decomposition
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Distributed systems fundamentals](../../../distributed-systems/modules/01-fundamentals/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
